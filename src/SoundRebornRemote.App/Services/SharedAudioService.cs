using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundReborn.Core.Sharing;
using SoundRebornRemote.App.ViewModels;

namespace SoundRebornRemote.App.Services;

/// <summary>
/// « Partager → SoundReborn Remote » depuis une autre application : des fichiers
/// audio du téléphone, ou l'adresse d'un flux, joués sur l'enceinte en Wi-Fi.
///
/// Les fichiers sont servis par le téléphone tant que l'application vit ; la
/// notification de lecture la garde en vie pendant l'écoute, écran éteint.
/// </summary>
public sealed class SharedAudioService : IDisposable
{
    private readonly SpeakerManager _speakers;
    private readonly SharedAudioPlayer _player = new();

    public SharedAudioService(SpeakerManager speakers)
        => _speakers = speakers ?? throw new ArgumentNullException(nameof(speakers));

    /// <summary>Le lecteur, pour les essais.</summary>
    public SharedAudioPlayer Player => _player;

    /// <summary>
    /// Plusieurs enceintes avec l'agent STR : on demande laquelle doit jouer (celle
    /// pilotée en tête), et elle devient l'enceinte pilotée. Faux quand
    /// l'utilisateur renonce.
    /// </summary>
    public async Task<bool> ChooseSpeakerAsync()
    {
        var current = _speakers.Current?.Endpoint;
        var candidates = _speakers.KnownSpeakers
            .Where(s => s.HasStr)
            .OrderByDescending(s => current is not null && string.Equals(s.Host, current.Host, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (candidates.Count <= 1)
        {
            return true;
        }

        var names = candidates.Select(s => s.DisplayName).ToArray();
        var choice = await Shell.Current.DisplayActionSheetAsync(
            Localization.Get("L_SharePlayOn"),
            Localization.Get("L_Cancel"),
            null,
            names).ConfigureAwait(true);

        var chosen = candidates.FirstOrDefault(s => s.DisplayName == choice);

        if (chosen is null)
        {
            return false;
        }

        if (current is null || !string.Equals(chosen.Host, current.Host, StringComparison.OrdinalIgnoreCase))
        {
            await _speakers.SelectAsync(chosen).ConfigureAwait(true);
        }

        return true;
    }

    /// <summary>
    /// Fait jouer les fichiers sur l'enceinte pilotée. Le compte rendu est une
    /// phrase prête à afficher, et dit si c'est une erreur.
    /// </summary>
    public async Task<(string Message, bool IsError)> PlayFilesAsync(
        IReadOnlyList<SharedAudioFile> files,
        CancellationToken ct = default)
    {
        if (_speakers.Current is not { } device)
        {
            return (Localization.Get("S_ShareNoSpeaker"), true);
        }

        SharedPlayResult result;

        try
        {
            result = await _player.PlayAsync(device, files, ct).ConfigureAwait(true);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            result = new SharedPlayResult(SharedPlayRefusal.Failed);
        }

        var name = device.Endpoint.DisplayName;

        return result.Refusal switch
        {
            SharedPlayRefusal.None when result.Count == 1 =>
                (Localization.Get("S_ShareFilePlaying", files.FirstOrDefault()?.DisplayTitle ?? "", name), false),
            SharedPlayRefusal.None =>
                (Localization.Get("S_ShareFilesPlaying", result.Count, name), false),
            SharedPlayRefusal.NoFiles => (Localization.Get("S_ShareNothingReadable"), true),
            SharedPlayRefusal.NoAgent => (Localization.Get("S_ShareNeedsAgent"), true),
            SharedPlayRefusal.NoRoute => (Localization.Get("S_ShareNoRoute"), true),
            _ => (Localization.Get("S_ShareFailed", name), true),
        };
    }

    /// <summary>
    /// L'adresse d'un flux (radio, podcast) partagée en texte : jouée comme une
    /// station. Null quand le texte n'est pas une adresse http(s) : il reste
    /// alors à la page Spotify &amp; Deezer.
    /// </summary>
    public static Uri? StreamUrlIn(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        // Une application qui partage un lien y ajoute souvent une phrase : on garde
        // le premier mot qui ressemble à une adresse.
        foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (Uri.TryCreate(word.Trim('<', '>', '"', '\''), UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return IsStreamingService(uri) ? null : uri;
            }
        }

        return null;
    }

    /// <summary>
    /// Les liens de Deezer et Spotify ne sont pas des flux : ils vont à la page
    /// Spotify &amp; Deezer, qui sait les mettre sur une touche.
    /// </summary>
    private static bool IsStreamingService(Uri uri)
    {
        var host = uri.Host.ToLowerInvariant();
        return host.EndsWith("deezer.com", StringComparison.Ordinal) ||
               host.EndsWith("deezer.page.link", StringComparison.Ordinal) ||
               host.EndsWith("dzr.page.link", StringComparison.Ordinal) ||
               host.EndsWith("spotify.com", StringComparison.Ordinal) ||
               host.EndsWith("spotify.link", StringComparison.Ordinal) ||
               host.EndsWith("spotify.app.link", StringComparison.Ordinal) ||
               host == "spoti.fi";
    }

    /// <summary>Joue l'adresse d'un flux sur l'enceinte pilotée.</summary>
    public async Task<(string Message, bool IsError)> PlayStreamAsync(Uri url, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(url);

        if (_speakers.Current is not { } device)
        {
            return (Localization.Get("S_ShareNoSpeaker"), true);
        }

        if (device.Str is not { } str)
        {
            return (Localization.Get("S_ShareNeedsAgent"), true);
        }

        var name = device.Endpoint.DisplayName;

        try
        {
            await str.PlayUrlAsync(url.ToString(), url.Host, ct: ct).ConfigureAwait(true);
            return (Localization.Get("S_ShareStreamPlaying", url.Host, name), false);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return (Localization.Get("S_ShareFailed", name), true);
        }
    }

    /// <summary>Délai pour suivre un lien court de Spotify (spotify.link…).</summary>
    public static TimeSpan ShortLinkBudget { get; set; } = TimeSpan.FromSeconds(8);

    /// <summary>
    /// Un lien Spotify partagé depuis l'application Spotify : la playlist, l'album
    /// ou l'artiste démarre sur l'enceinte pilotée, avec le compte Spotify qui y
    /// est déjà (agent 1.15.0). Un morceau seul ne se lance pas ainsi.
    /// </summary>
    public async Task<(string Message, bool IsError)> PlaySpotifyLinkAsync(string link, CancellationToken ct = default)
    {
        if (_speakers.Current is not { } device)
        {
            return (Localization.Get("S_ShareNoSpeaker"), true);
        }

        if (device.Str is not { } str)
        {
            return (Localization.Get("S_ShareNeedsAgent"), true);
        }

        if (!device.SupportsSpotifyContextPlay)
        {
            return (Localization.Get("S_SpotifyLinkNeedsAgent"), true);
        }

        var parsed = SpotifyLink.IsShortLink(link)
            ? await SpotifyLink.ResolveShortAsync(_speakers.Http, link, ShortLinkBudget, ct).ConfigureAwait(true)
            : SpotifyLink.Parse(link);

        if (parsed is not { } spotify)
        {
            return (Localization.Get("S_SpotifyLinkUnknown"), true);
        }

        if (!SpotifyLink.IsPlayableKind(spotify.Kind))
        {
            return (Localization.Get("S_SpotifyLinkTrack"), true);
        }

        var name = device.Endpoint.DisplayName;

        try
        {
            await str.PlaySpotifyAsync(spotify.Uri, ct: ct).ConfigureAwait(true);
            return (Localization.Get("S_SpotifyLinkPlaying", name), false);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            return (BaseViewModel.ErrorTextOf(ex), true);
        }
    }

    public void Dispose() => _player.Dispose();
}
