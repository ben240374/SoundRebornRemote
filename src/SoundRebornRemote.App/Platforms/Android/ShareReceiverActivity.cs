using Android.App;
using Android.Content;
using Android.OS;

namespace SoundRebornRemote.App;

/// <summary>
/// Reçoit ce qu'une autre application partage vers SoundReborn Remote et le passe
/// à MainActivity :
///
///   – un texte (« Partager » dans Deezer, ou l'adresse d'un flux) ;
///   – un ou plusieurs fichiers audio (une application de fichiers ou de musique),
///     qui joueront sur l'enceinte en Wi-Fi.
///
/// Pourquoi une activité à part, sans écran : une application qui partage lance
/// la cible dans SA propre tâche. MainActivity lancée là deviendrait une seconde
/// fenêtre MAUI, avec des pages déjà affichées dans la première — ce qui plante.
/// Cette activité-ci ne fait que relayer : elle rouvre MainActivity dans la tâche
/// de l'application (NewTask + ClearTop + SingleTop : l'instance existante reçoit
/// le partage par OnNewIntent, sinon une nouvelle démarre normalement) et se ferme.
///
/// Pour les fichiers, l'autorisation de les lire passe avec le relais (ClipData et
/// GrantReadUriPermission) : MainActivity les copie aussitôt.
/// </summary>
[Activity(
    Exported = true,
    NoHistory = true,
    ExcludeFromRecents = true,
    TaskAffinity = "",
    Theme = "@android:style/Theme.NoDisplay")]
[IntentFilter(new[] { global::Android.Content.Intent.ActionSend },
    Categories = new[] { global::Android.Content.Intent.CategoryDefault },
    DataMimeType = "text/plain")]
[IntentFilter(new[] { global::Android.Content.Intent.ActionSend },
    Categories = new[] { global::Android.Content.Intent.CategoryDefault },
    DataMimeType = "audio/*")]
[IntentFilter(new[] { global::Android.Content.Intent.ActionSendMultiple },
    Categories = new[] { global::Android.Content.Intent.CategoryDefault },
    DataMimeType = "audio/*")]
public class ShareReceiverActivity : Activity
{
    /// <summary>L'action, propre à l'application, de l'intention envoyée à MainActivity.</summary>
    public const string SharedTextAction = "soundreborn.intent.action.SHARED_TEXT";

    public const string SharedTextExtra = "soundreborn.shared_text";

    /// <summary>Des fichiers audio partagés : leurs adresses « content:// ».</summary>
    public const string SharedAudioAction = "soundreborn.intent.action.SHARED_AUDIO";

    public const string SharedAudioExtra = "soundreborn.shared_audio";

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        try
        {
            var received = Intent;
            var type = received?.Type ?? "";

            if (type.StartsWith("audio/", StringComparison.OrdinalIgnoreCase))
            {
                ForwardAudio(received!);
            }
            else if (received?.Action == global::Android.Content.Intent.ActionSend &&
                     received.GetStringExtra(global::Android.Content.Intent.ExtraText) is { } text &&
                     !string.IsNullOrWhiteSpace(text))
            {
                var forward = new global::Android.Content.Intent(this, typeof(MainActivity));
                forward.SetAction(SharedTextAction);
                forward.PutExtra(SharedTextExtra, text);
                forward.AddFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop | ActivityFlags.SingleTop);
                StartActivity(forward);
            }
        }
        catch (Exception)
        {
            // Un partage raté ne doit rien casser : l'activité se ferme simplement.
        }

        Finish();
    }

    private void ForwardAudio(global::Android.Content.Intent received)
    {
        var uris = new List<global::Android.Net.Uri>();

        if (received.Action == global::Android.Content.Intent.ActionSendMultiple)
        {
#pragma warning disable CA1422 // La forme typée n'existe qu'à partir d'Android 13.
            var list = received.GetParcelableArrayListExtra(global::Android.Content.Intent.ExtraStream);
#pragma warning restore CA1422

            if (list is not null)
            {
                foreach (var item in list)
                {
                    if (item is global::Android.Net.Uri uri)
                    {
                        uris.Add(uri);
                    }
                }
            }
        }
        else
        {
#pragma warning disable CA1422 // La forme typée n'existe qu'à partir d'Android 13.
            if (received.GetParcelableExtra(global::Android.Content.Intent.ExtraStream) is global::Android.Net.Uri uri)
#pragma warning restore CA1422
            {
                uris.Add(uri);
            }
        }

        if (uris.Count == 0)
        {
            return;
        }

        var forward = new global::Android.Content.Intent(this, typeof(MainActivity));
        forward.SetAction(SharedAudioAction);
        forward.PutExtra(SharedAudioExtra, uris.Select(u => u.ToString() ?? "").Where(u => u.Length > 0).ToArray());

        // L'autorisation de lecture suit les adresses jusqu'à MainActivity.
        var clip = ClipData.NewRawUri("audio", uris[0])!;

        foreach (var uri in uris.Skip(1))
        {
            clip.AddItem(new ClipData.Item(uri));
        }

        forward.ClipData = clip;
        forward.AddFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop | ActivityFlags.SingleTop | ActivityFlags.GrantReadUriPermission);
        StartActivity(forward);
    }
}
