using SoundReborn.Core;
using SoundReborn.Core.Models;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>La carte « Ambiances » de l'onglet Lecture, et le relevé de ce qui joue pour en garder une.</summary>
public sealed partial class PlayerViewModel
{
    private ScenesViewModel? _scenes;

    /// <summary>Les ambiances (fournies par l'injection, comme le message vocal).</summary>
    public ScenesViewModel? Scenes
    {
        get => _scenes;
        set
        {
            if (ReferenceEquals(_scenes, value))
            {
                return;
            }

            if (_scenes is not null)
            {
                _scenes.Ran -= OnSceneRan;
                _scenes.CaptureAsync = null;
            }

            _scenes = value;

            if (_scenes is not null)
            {
                _scenes.Ran += OnSceneRan;
                _scenes.CaptureAsync = CaptureSceneAsync;
            }

            OnPropertyChanged();
        }
    }

    /// <summary>Une ambiance a démarré : l'onglet se relit (enceinte, groupe, volumes).</summary>
    private void OnSceneRan(object? sender, EventArgs e) => _ = RefreshAsync();

    /// <summary>
    /// « Ce qui joue maintenant » : les enceintes du groupe (le maître d'abord) et
    /// leurs volumes, ou l'enceinte seule ; une paire stéréo compte pour une
    /// enceinte. Ce qui joue : la touche allumée, sinon ce que l'agent sait
    /// relancer (Spotify, radio, bibliothèque), sinon « reprendre ce qui jouait ».
    /// Null sans enceinte.
    /// </summary>
    public async Task<Scene?> CaptureSceneAsync()
    {
        if (Device is not { } device)
        {
            return null;
        }

        var known = Speakers.KnownSpeakers.ToList();
        var scene = new Scene { Id = Guid.NewGuid().ToString("N") };
        var members = GroupMembers.ToList();

        if (IsGroupActive && !IsStereoPair && members.Count > 1)
        {
            foreach (var member in members.OrderByDescending(m => m.IsMaster))
            {
                var endpoint = known.FirstOrDefault(e => string.Equals(e.Host, member.Ip, StringComparison.OrdinalIgnoreCase));
                scene.Speakers.Add(new SceneSpeaker
                {
                    DeviceId = endpoint?.DeviceId is { Length: > 0 } id ? id : member.DeviceId,
                    Host = member.Ip,
                    Name = endpoint?.DisplayName ?? member.Name,
                    Volume = VolumeOf(member.Volume),
                });
            }
        }
        else
        {
            var endpoint = device.Endpoint;
            scene.Speakers.Add(new SceneSpeaker
            {
                DeviceId = endpoint.DeviceId,
                Host = endpoint.Host,
                Name = endpoint.DisplayName,
                Volume = VolumeOf(Volume),
            });
        }

        // Ce qui joue se lit sur l'enceinte principale (celle que suit le groupe).
        var main = scene.Speakers[0];
        var source = string.Equals(main.Host, device.Host, StringComparison.OrdinalIgnoreCase)
            ? device
            : known.FirstOrDefault(e => string.Equals(e.Host, main.Host, StringComparison.OrdinalIgnoreCase)) is { } master
                ? SpeakerDevice.CreateLight(master, Speakers.Http)
                : device;

        scene.Play = await CapturePlayAsync(source).ConfigureAwait(true);
        scene.Name = scene.Play.Name is { Length: > 0 } name ? name : "";
        return scene;
    }

    private async Task<ScenePlay> CapturePlayAsync(SpeakerDevice source)
    {
        // Une touche allumée (sur l'enceinte pilotée seulement : les touches lues sont les siennes).
        if (ReferenceEquals(source, Device) &&
            Presets.FirstOrDefault(t => t.IsActive && !t.IsEmpty) is { } tile)
        {
            return new ScenePlay { Kind = ScenePlay.Key, Slot = tile.Slot, Name = tile.Name };
        }

        try
        {
            var plan = await PlaybackTransfer.PlanAsync(source, allowGrouped: true).ConfigureAwait(true);

            if (plan.Plan is { } what)
            {
                var entry = what.Entry;

                if (entry.IsSpotifyContext)
                {
                    return new ScenePlay
                    {
                        Kind = ScenePlay.Spotify,
                        Uri = entry.CardUrl,
                        Name = string.IsNullOrWhiteSpace(entry.CardName) ? null : entry.CardName,
                        Art = entry.CardArt,
                    };
                }

                if (entry.CanReplay)
                {
                    return new ScenePlay { Kind = ScenePlay.Recent, Entry = entry, Name = what.Name };
                }
            }
        }
        catch (Exception)
        {
            // Rien de relançable : l'ambiance reprendra ce que l'enceinte jouait.
        }

        return new ScenePlay();
    }

    private static int VolumeOf(double volume) => Math.Clamp((int)Math.Round(volume), 0, SceneList.MaxVolume);
}
