using Android.Content;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App;

/// <summary>Ouvre Shazam quand il est installé (déclaré dans &lt;queries&gt; du manifeste).</summary>
public sealed class AndroidExternalApps : IExternalApps
{
    public Task<bool> OpenShazamAsync()
    {
        try
        {
            var context = Android.App.Application.Context;
            var launch = context.PackageManager?.GetLaunchIntentForPackage(SongLinks.ShazamPackage);

            if (launch is null)
            {
                return Task.FromResult(false);
            }

            launch.AddFlags(ActivityFlags.NewTask);
            context.StartActivity(launch);
            return Task.FromResult(true);
        }
        catch (Exception)
        {
            return Task.FromResult(false);
        }
    }
}
