using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.AdventCalendar;

public sealed class PluginServiceRegistrator : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
    {
        serviceCollection.AddSingleton<AdventCalendarService>();
        serviceCollection.AddSingleton<AdventPlaylistService>();
        serviceCollection.AddSingleton<IScheduledTask, AdventPlaylistSyncTask>();
    }
}
