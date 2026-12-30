using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;
using ArchipelaGalaxy.Helpers;
using ArchipelaGalaxy.Views;

class PatchDownloader
{
    public const string PatchDownloadURL = "https://github.com/bavario-lginc/SMG2-Archipelago-Patch/releases/latest/download";
    public const string PatchPath = "Patch/";
    public static async Task<bool> GetPatch (string gameidWithRegion)
    {
        try
        {
            string url = Path.Combine(PatchDownloadURL, gameidWithRegion + ".zip");
            using var client = new HttpClient();
            using var stream = await client.GetStreamAsync(url);
            string dest = Path.Combine(PatchPath, gameidWithRegion);
            if (Directory.Exists(dest))
            {
                Directory.Delete(dest, true);
            }
            ZipFile.ExtractToDirectory(stream, PatchPath);
            return true;
        }
        catch (Exception e)
        {
            await ErrorWindowHelper.ShowError("Error while downloading Patch data", e.ToString(), true);
            return false;
        }
    }
}