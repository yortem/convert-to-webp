using ImageMagick;
using System.IO;
using System.Windows;

namespace ConvertToWebP;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        string tempDir = Path.Combine(Path.GetTempPath(), "ConvertToWebP");
        try
        {
            Directory.CreateDirectory(tempDir);
            ImageMagick.MagickNET.SetTempDirectory(tempDir);
        }
        catch
        {
            // If the dedicated temp folder cannot be used, keep ImageMagick's default
            // (the system temp folder) instead of crashing on startup.
        }
    }
}
