using Velopack;
using Velopack.Sources;

namespace KikitanTranslator.Photino.Handlers;

public class UpdateApp : IHandler
{
    // This fork's own releases. An update from upstream's would remove the fork's changes
    public static readonly GithubSource Source = new("https://github.com/ronaldburns/kikitan-translator", null, true);

    public async Task<string?> OnDataReceived(string data)
    {
        Task.Run(async () =>
        {
            var mgr = new UpdateManager(Source);

            var newVersion = await mgr.CheckForUpdatesAsync();
            Console.WriteLine(newVersion);
            if (newVersion != null)
            {
                await mgr.DownloadUpdatesAsync(newVersion);

                mgr.ApplyUpdatesAndRestart(newVersion);
            }
        });

        return null;
    }
}