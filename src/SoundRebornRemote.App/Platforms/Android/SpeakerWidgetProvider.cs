using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Graphics;
using Android.Text;
using Android.Text.Style;
using Android.Views;
using Android.Widget;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App;

/// <summary>
/// Le widget de l'écran d'accueil : l'enceinte pilotée et ce qu'elle joue, volume
/// moins, lecture/pause, volume plus, et ses touches 1 à 6.
///
/// Il montre le dernier état connu (enregistré par l'application ou par la
/// notification de lecture) et ne relit l'enceinte qu'après un appui : rien ne
/// tourne en fond pour lui. Un appui part en tâche de fond (GoAsync), avec les
/// mêmes règles que l'application, puis le widget se redessine avec l'état relu.
/// </summary>
[BroadcastReceiver(Label = "@string/widget_label", Exported = true)]
[IntentFilter(new[] { "android.appwidget.action.APPWIDGET_UPDATE" })]
[MetaData("android.appwidget.provider", Resource = "@xml/widget_remote_info")]
public sealed class SpeakerWidgetProvider : AppWidgetProvider
{
    private const string ActionCommand = "be.barbaix.soundrebornremote.WIDGET_COMMAND";
    private const string ExtraCommand = "command";
    private const string ExtraSlot = "slot";

    /// <summary>Budget d'un appui : Android laisse une dizaine de secondes à GoAsync.</summary>
    private static readonly TimeSpan CommandBudget = TimeSpan.FromSeconds(9);

    /// <summary>Numéro du dernier dessin : une pochette arrivée en retard n'écrase pas un état plus récent.</summary>
    private static int _drawing;

    private static readonly int[] KeyIds =
    {
        Resource.Id.widget_key1, Resource.Id.widget_key2, Resource.Id.widget_key3,
        Resource.Id.widget_key4, Resource.Id.widget_key5, Resource.Id.widget_key6,
    };

    public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
    {
        if (context is null)
        {
            return;
        }

        // Le dernier état connu, sans question au réseau : le lanceur demande souvent.
        Update(context, PhoneControl.LoadSnapshot());
    }

    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null || intent?.Action != ActionCommand)
        {
            base.OnReceive(context, intent);
            return;
        }

        var snapshot = PhoneControl.LoadSnapshot();

        // Aucune enceinte encore choisie : l'application s'ouvre pour en choisir une.
        if (!snapshot.HasSpeaker)
        {
            OpenApp(context);
            return;
        }

        if (!Enum.TryParse<RemoteCommand>(intent.GetStringExtra(ExtraCommand), out var command))
        {
            return;
        }

        var slot = intent.GetIntExtra(ExtraSlot, 0);
        var pending = GoAsync();
        var appContext = context.ApplicationContext ?? context;

        _ = Task.Run(async () =>
        {
            try
            {
                using var budget = new CancellationTokenSource(CommandBudget);
                var result = await new QuickRemote(RemoteHttp.Client)
                    .RunAsync(snapshot, command, slot, budget.Token)
                    .ConfigureAwait(false);

                PhoneControl.SaveSnapshot(result.Snapshot);
                Update(appContext, result.Snapshot);
            }
            catch (Exception)
            {
                // Enceinte injoignable dans le délai : le widget garde son état.
            }
            finally
            {
                pending?.Finish();
            }
        });
    }

    /// <summary>Redessine tous les widgets posés avec cet état. Jamais d'exception.</summary>
    public static void Update(Context context, RemoteSnapshot snapshot)
    {
        try
        {
            var manager = AppWidgetManager.GetInstance(context);
            var ids = manager?.GetAppWidgetIds(new ComponentName(context, Java.Lang.Class.FromType(typeof(SpeakerWidgetProvider))));

            if (manager is null || ids is null || ids.Length == 0)
            {
                return;
            }

            // D'abord sans la pochette (tout de suite), puis avec, quand elle arrive.
            var drawing = Interlocked.Increment(ref _drawing);
            manager.UpdateAppWidget(ids, Build(context, snapshot, art: null));

            if (!string.IsNullOrWhiteSpace(snapshot.Art) && !snapshot.IsStandby)
            {
                _ = Task.Run(async () =>
                {
                    var art = await RemoteArt.LoadAsync(snapshot.Art).ConfigureAwait(false);

                    if (art is not null && drawing == Volatile.Read(ref _drawing))
                    {
                        manager.UpdateAppWidget(ids, Build(context, snapshot, art));
                    }
                });
            }
        }
        catch (Exception)
        {
            // Lanceur sans widgets, ou refus du système : rien à dessiner.
        }
    }

    private static RemoteViews Build(Context context, RemoteSnapshot snapshot, Bitmap? art)
    {
        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_remote);

        if (!snapshot.HasSpeaker)
        {
            views.SetTextViewText(Resource.Id.widget_title, "SoundReborn Remote");
            views.SetTextViewText(Resource.Id.widget_subtitle, Localization.Get("L_WidgetNoSpeaker"));
        }
        else
        {
            var title = string.IsNullOrWhiteSpace(snapshot.Title) ? snapshot.SpeakerName : snapshot.Title;
            var subtitle = string.Join(" · ", new[] { snapshot.SpeakerName, snapshot.Subtitle }
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.Ordinal));

            views.SetTextViewText(Resource.Id.widget_title, title);
            views.SetTextViewText(Resource.Id.widget_subtitle, subtitle);
        }

        views.SetImageViewResource(
            Resource.Id.widget_play,
            snapshot.IsPlaying ? Resource.Drawable.ic_media_pause : Resource.Drawable.ic_media_play);
        views.SetContentDescription(
            Resource.Id.widget_play,
            Localization.Get(snapshot.IsPlaying ? "L_PlaybackPause" : "L_PlaybackPlay"));
        views.SetContentDescription(Resource.Id.widget_vol_down, Localization.Get("L_WidgetVolumeDown"));
        views.SetContentDescription(Resource.Id.widget_vol_up, Localization.Get("L_WidgetVolumeUp"));

        views.SetOnClickPendingIntent(Resource.Id.widget_play, Command(context, RemoteCommand.PlayPause, 0, 1));
        views.SetOnClickPendingIntent(Resource.Id.widget_vol_down, Command(context, RemoteCommand.VolumeDown, 0, 2));
        views.SetOnClickPendingIntent(Resource.Id.widget_vol_up, Command(context, RemoteCommand.VolumeUp, 0, 3));
        views.SetOnClickPendingIntent(Resource.Id.widget_header, OpenAppIntent(context));
        views.SetOnClickPendingIntent(Resource.Id.widget_header_art, OpenAppIntent(context));

        for (var slot = 1; slot <= RemoteSnapshot.KeyCount; slot++)
        {
            var id = KeyIds[slot - 1];
            views.SetTextViewText(id, KeyText(slot, snapshot.KeyName(slot)));
            views.SetContentDescription(id, Localization.Get("L_KeyNumber", slot));
            views.SetOnClickPendingIntent(id, Command(context, RemoteCommand.Preset, slot, 10 + slot));
        }

        if (art is not null)
        {
            views.SetImageViewBitmap(Resource.Id.widget_art, art);
            views.SetViewVisibility(Resource.Id.widget_art, ViewStates.Visible);
            views.SetViewVisibility(Resource.Id.widget_art_placeholder, ViewStates.Gone);
        }
        else
        {
            views.SetViewVisibility(Resource.Id.widget_art, ViewStates.Gone);
            views.SetViewVisibility(Resource.Id.widget_art_placeholder, ViewStates.Visible);
        }

        return views;
    }

    /// <summary>« 1 » en gras et plus grand, le nom de la station en dessous.</summary>
    private static SpannableString KeyText(int slot, string name)
    {
        var number = slot.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var text = string.IsNullOrWhiteSpace(name) ? number : $"{number}\n{name.Trim()}";
        var spannable = new SpannableString(text);
        spannable.SetSpan(new StyleSpan(TypefaceStyle.Bold), 0, number.Length, SpanTypes.ExclusiveExclusive);
        spannable.SetSpan(new RelativeSizeSpan(1.3f), 0, number.Length, SpanTypes.ExclusiveExclusive);
        return spannable;
    }

    private static PendingIntent Command(Context context, RemoteCommand command, int slot, int requestCode)
    {
        var intent = new Intent(context, typeof(SpeakerWidgetProvider));
        intent.SetAction(ActionCommand);
        intent.PutExtra(ExtraCommand, command.ToString());
        intent.PutExtra(ExtraSlot, slot);
        return PendingIntent.GetBroadcast(context, requestCode, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }

    private static PendingIntent OpenAppIntent(Context context)
    {
        var open = new Intent(context, typeof(MainActivity));
        open.SetFlags(ActivityFlags.SingleTop | ActivityFlags.NewTask);
        return PendingIntent.GetActivity(context, 0, open, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }

    private static void OpenApp(Context context)
    {
        try
        {
            var open = new Intent(context, typeof(MainActivity));
            open.SetFlags(ActivityFlags.SingleTop | ActivityFlags.NewTask);
            context.StartActivity(open);
        }
        catch (Exception)
        {
            // Lancement refusé depuis l'arrière-plan : l'appui sur le titre le fera.
        }
    }
}
