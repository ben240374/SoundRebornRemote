using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>Une ligne de l'historique : le morceau, et l'en-tête du jour quand il commence une journée.</summary>
public sealed class HeardSongRow
{
    public required HeardSong Song { get; init; }

    public string Title => Song.Title;

    public string Artist => Song.Artist;

    /// <summary>« 14:32 · Bel RTL ».</summary>
    public required string Detail { get; init; }

    /// <summary>« Aujourd'hui », « Hier » ou la date ; vide sauf sur la première ligne du jour.</summary>
    public required string DayLabel { get; init; }

    public bool ShowDay => DayLabel.Length > 0;
}

/// <summary>
/// « C'était quoi cette chanson ? » : les morceaux que les radios ont annoncés
/// pendant que l'application les suivait, et de quoi les retrouver dans Spotify,
/// Deezer ou YouTube. Quand rien n'est annoncé (radio muette, AUX, Bluetooth),
/// Shazam peut écouter l'enceinte par le micro.
///
/// Rien n'est envoyé à aucun service par l'application elle-même : les titres
/// viennent du flux de la radio, et les recherches s'ouvrent dans l'application
/// ou le navigateur du téléphone.
/// </summary>
public sealed partial class SongHistoryViewModel : ObservableObject
{
    /// <summary>Lignes montrées d'abord, puis par paquets de cette taille.</summary>
    public const int PageSize = 25;

    private List<HeardSong> _songs;
    private readonly Func<DateTimeOffset> _now;
    private int _shown = PageSize;

    public SongHistoryViewModel(Func<DateTimeOffset>? now = null)
    {
        _now = now ?? (() => DateTimeOffset.Now);
        _songs = SongHistoryStore.Load();
        Localization.LanguageChanged += (_, _) => Rebuild();
        Rebuild();
    }

    /// <summary>Ouvre Shazam ; remplacé sur Android.</summary>
    public IExternalApps ExternalApps { get; set; } = NoExternalApps.Instance;

    public ObservableCollection<HeardSongRow> Rows { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSongs))]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    private int _count;

    [ObservableProperty]
    private bool _hasMore;

    [ObservableProperty]
    private string _countText = "";

    [ObservableProperty]
    private string? _statusMessage;

    public bool HasSongs => Count > 0;

    public bool IsEmpty => Count == 0;

    /// <summary>Les morceaux, le plus récent en tête (essais).</summary>
    public IReadOnlyList<HeardSong> Songs => _songs;

    /// <summary>
    /// Note un morceau annoncé par une radio. Ignoré sans artiste, ou s'il vient
    /// d'être noté. Vrai quand il a été ajouté.
    /// </summary>
    public bool Record(RadioSong? song, string? station, string? art)
    {
        // La notification de lecture a pu noter des morceaux, application fermée :
        // la liste enregistrée fait foi.
        if (SongHistoryStore.Add(song, station, art, _now()) is not { } songs)
        {
            return false;
        }

        _songs = songs;
        Rebuild();
        return true;
    }

    /// <summary>Relit la liste enregistrée (retour au premier plan).</summary>
    public void Reload()
    {
        _songs = SongHistoryStore.Load();
        Rebuild();
    }

    [RelayCommand]
    private void ShowMore()
    {
        _shown += PageSize;
        Rebuild();
    }

    /// <summary>Le morceau touché : où le chercher, ou le retirer de la liste.</summary>
    [RelayCommand]
    private async Task OpenAsync(HeardSongRow? row)
    {
        if (row is null)
        {
            return;
        }

        var spotify = Localization.Get("L_SongInSpotify");
        var deezer = Localization.Get("L_SongInDeezer");
        var youtube = Localization.Get("L_SongInYouTube");
        var copy = Localization.Get("L_SongCopy");
        var remove = Localization.Get("L_SongRemove");

        var choice = await Shell.Current.DisplayActionSheetAsync(
            $"{row.Artist} – {row.Title}",
            Localization.Get("L_Cancel"),
            remove,
            spotify, deezer, youtube, copy).ConfigureAwait(true);

        var song = row.Song;

        if (choice == spotify)
        {
            // L'application Spotify d'abord ; sans elle, le site.
            if (!await TryOpenAsync(SongLinks.SpotifyApp(song)).ConfigureAwait(true))
            {
                await TryOpenAsync(SongLinks.SpotifyWeb(song)).ConfigureAwait(true);
            }
        }
        else if (choice == deezer)
        {
            await TryOpenAsync(SongLinks.Deezer(song)).ConfigureAwait(true);
        }
        else if (choice == youtube)
        {
            await TryOpenAsync(SongLinks.YouTube(song)).ConfigureAwait(true);
        }
        else if (choice == copy)
        {
            try
            {
                await Clipboard.Default.SetTextAsync($"{song.Artist} – {song.Title}").ConfigureAwait(true);
                StatusMessage = Localization.Get("S_SongCopied");
            }
            catch (Exception)
            {
                // Presse-papiers refusé : rien de grave.
            }
        }
        else if (choice == remove)
        {
            _songs.Remove(song);
            Save();
            Rebuild();
        }
    }

    /// <summary>Shazam écoute l'enceinte ; sans l'application, sa page sur le Play Store.</summary>
    [RelayCommand]
    private async Task ShazamAsync()
    {
        StatusMessage = null;

        try
        {
            if (await ExternalApps.OpenShazamAsync().ConfigureAwait(true))
            {
                return;
            }
        }
        catch (Exception)
        {
            // Pas de Shazam : le Play Store.
        }

        if (!await TryOpenAsync(SongLinks.ShazamStorePage).ConfigureAwait(true))
        {
            StatusMessage = Localization.Get("S_ShazamUnavailable");
        }
    }

    [RelayCommand]
    private async Task ClearAsync()
    {
        if (_songs.Count == 0)
        {
            return;
        }

        var clear = Localization.Get("L_SongHistoryClear");
        var choice = await Shell.Current.DisplayActionSheetAsync(
            Localization.Get("L_SongHistoryClearQuestion"),
            Localization.Get("L_Cancel"),
            clear).ConfigureAwait(true);

        if (choice != clear)
        {
            return;
        }

        _songs.Clear();
        _shown = PageSize;
        Save();
        Rebuild();
    }

    private static async Task<bool> TryOpenAsync(string uri)
    {
        try
        {
            return await Launcher.Default.TryOpenAsync(new Uri(uri)).ConfigureAwait(true);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private void Save() => SongHistoryStore.Save(_songs);

    /// <summary>Refait les lignes montrées, avec les en-têtes de jour, dans la langue de l'application.</summary>
    private void Rebuild()
    {
        var culture = Localization.CultureOf(Localization.Current);
        var today = _now().LocalDateTime.Date;
        var shown = Math.Min(_shown, _songs.Count);
        DateTime? lastDay = null;

        Rows.Clear();

        foreach (var song in _songs.Take(shown))
        {
            var local = song.HeardAt.ToLocalTime().DateTime;
            var day = local.Date;
            var dayLabel = "";

            if (lastDay != day)
            {
                dayLabel = day == today ? Localization.Get("L_Today")
                    : day == today.AddDays(-1) ? Localization.Get("L_Yesterday")
                    : day.ToString("dddd d MMMM", culture);
                lastDay = day;
            }

            var time = local.ToString("t", culture);
            Rows.Add(new HeardSongRow
            {
                Song = song,
                Detail = string.IsNullOrWhiteSpace(song.Station) ? time : $"{time} · {song.Station}",
                DayLabel = Capitalize(dayLabel, culture),
            });
        }

        Count = _songs.Count;
        HasMore = shown < _songs.Count;
        CountText = Count == 0 ? "" : Localization.Get(Count == 1 ? "L_SongCountOne" : "L_SongCount", Count);
    }

    private static string Capitalize(string text, CultureInfo culture)
        => text.Length == 0 ? text : char.ToUpper(text[0], culture) + text[1..];
}
