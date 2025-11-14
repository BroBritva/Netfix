using System.Diagnostics;
using System.Net.Sockets;

namespace Netfix.Core.Services;

public class TorManager
{
    private static TorManager? _instance;
    public static TorManager Instance => _instance ??= new TorManager();

    private Process? torProcess;

    public bool IsRunning => CheckTorStatus();

    private TorManager()
    {
        AppDomain.CurrentDomain.ProcessExit += (_, __) => StopTor();
    }

    public void StartTor()
    {
        if (IsRunning || torProcess != null && !torProcess.HasExited)
            return;

        var torPath = Path.Combine(AppContext.BaseDirectory, "tor", "tor", "tor.exe");
        if (!File.Exists(torPath)) return;

        var startInfo = new ProcessStartInfo
        {
            FileName = torPath,
            Arguments = "--defaults-torrc torrc",
            WorkingDirectory = Path.GetDirectoryName(torPath),
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden
        };

        torProcess = Process.Start(startInfo);
    }

    public static bool CheckTorStatus()
    {
        try
        {
            using var client = new TcpClient();
            client.Connect("127.0.0.1", 9050);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void StopTor()
    {
        if (torProcess != null && !torProcess.HasExited)
        {
            try
            {
                torProcess.Kill(true);
                torProcess.WaitForExit(2000);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to stop Tor: {ex.Message}");
            }
            finally
            {
                torProcess.Dispose();
                torProcess = null;
            }
        }
    }
}
