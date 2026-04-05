using AdvancedSharpAdbClient;
using AdvancedSharpAdbClient.Models;
using AdvancedSharpAdbClient.Receivers;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace BackToStockDataEE71
{
    public static class AdbHelper
    {
        private static readonly AdbServer Server = new();
        private static bool _started;
        // If we extract an embedded adb.exe it will be stored here so we can delete it on stop
        private static string? _extractedAdbPath;

        public static void StartServer(string adbPath)
        {
            if (_started)
                return;

            // Prefer explicit paths. If a relative name is provided, try to find adb next to the app
            string adbToUse = adbPath;
            try
            {
                if (!Path.IsPathRooted(adbToUse))
                {
                    var local = Path.Combine(AppContext.BaseDirectory, adbToUse);
                    if (File.Exists(local))
                    {
                        adbToUse = local;
                    }
                    else
                    {
                        // Try to extract embedded resource `adb.exe` if the binary was embedded into the assembly
                        var extracted = ExtractEmbeddedAdb();
                        if (!string.IsNullOrEmpty(extracted) && File.Exists(extracted))
                        {
                            adbToUse = extracted;
                            _extractedAdbPath = extracted;
                        }
                    }
                }

                Server.StartServer(adbToUse, restartServerIfNewer: false);
                _started = true;
            }
            catch
            {
                // If extraction created a file but server failed to start, try to cleanup the extracted file
                try
                {
                    if (!string.IsNullOrEmpty(_extractedAdbPath) && File.Exists(_extractedAdbPath))
                        File.Delete(_extractedAdbPath);
                }
                catch { }

                throw;
            }
        }

        public static void StopServer()
        {
            if (!_started)
                return;

            try
            {
                Server.StopServer();
            }
            finally
            {
                _started = false;

                // Remove any extracted temporary adb executable
                try
                {
                    if (!string.IsNullOrEmpty(_extractedAdbPath) && File.Exists(_extractedAdbPath))
                    {
                        File.Delete(_extractedAdbPath);
                        _extractedAdbPath = null;
                    }
                }
                catch { }
            }
        }

        // Try to extract an embedded adb.exe resource from the assembly and return the path to the extracted file,
        // or null if no embedded resource exists.
        private static string? ExtractEmbeddedAdb()
        {
            var asm = Assembly.GetExecutingAssembly();
            var resourceName = asm.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("adb.exe", StringComparison.OrdinalIgnoreCase));

            if (resourceName == null)
                return null;

            var outPath = Path.Combine(Path.GetTempPath(), $"adb_{Guid.NewGuid():N}.exe");

            using (var rs = asm.GetManifestResourceStream(resourceName))
            {
                if (rs == null)
                    return null;

                using (var fs = File.Create(outPath))
                {
                    rs.CopyTo(fs);
                }
            }

            return outPath;
        }

        public static DeviceData GetReadyDevice()
        {
            var device = AdbClient.Instance
                .GetDevices()
                .FirstOrDefault(d => d.State == DeviceState.Online);

            if (device == null)
                throw new InvalidOperationException("ADB device not found.");

            return device;
        }

        public static string ReadTextFile(string remotePath)
        {
            var device = GetReadyDevice();
            var receiver = new StringOutputReceiver();

            AdbClient.Instance.ExecuteRemoteCommand(
                $"cat \"{Escape(remotePath)}\"",
                device,
                receiver);

            return NormalizeToLf(receiver.GetOutput());
        }

        public static void WriteTextFile(string remotePath, string content)
        {
            var device = GetReadyDevice();
            string normalized = NormalizeToLf(content);
            string tempRemotePath = $"/data/local/tmp/{Guid.NewGuid():N}.tmp";
            byte[] bytes = Encoding.ASCII.GetBytes(normalized);

            using (var stream = new MemoryStream(bytes))
            using (var sync = new SyncService(device))
            {
                sync.Push(stream, tempRemotePath, (UnixFileStatus)420, DateTime.Now, null, default);
            }

            try
            {
                AdbClient.Instance.ExecuteRemoteCommand(
                    $"cp \"{Escape(tempRemotePath)}\" \"{Escape(remotePath)}\" && chmod 0644 \"{Escape(remotePath)}\"",
                    device,
                    new StringOutputReceiver());
            }
            finally
            {
                try
                {
                    AdbClient.Instance.ExecuteRemoteCommand(
                        $"rm -f \"{Escape(tempRemotePath)}\"",
                        device,
                        new StringOutputReceiver());
                }
                catch
                {
                }
            }
        }

        public static string RunCommand(string command)
        {
            var device = GetReadyDevice();
            var receiver = new StringOutputReceiver();

            AdbClient.Instance.ExecuteRemoteCommand(command, device, receiver);
            return NormalizeToLf(receiver.GetOutput());
        }

        public static string NormalizeToLf(string value)
        {
            if (value == null)
                return string.Empty;

            return value.Replace("\r\n", "\n").Replace("\r", "\n");
        }

        private static string Escape(string value)
        {
            return value.Replace("\"", "\\\"");
        }
    }

    internal sealed class StringOutputReceiver : IShellOutputReceiver
    {
        private readonly StringBuilder _builder = new();

        public bool ParsesErrors => false;

        // Синхронная версия должна возвращать bool согласно интерфейсу
        public bool AddOutput(string line)
        {
            if (line != null)
                _builder.Append(line).Append('\n');
            return true;
        }

        public void Flush()
        {
        }

        // Асинхронная версия
        public Task<bool> AddOutputAsync(string line, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled<bool>(cancellationToken);

            bool result = AddOutput(line);
            return Task.FromResult(result);
        }

        public Task FlushAsync(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled(cancellationToken);

            Flush();
            return Task.CompletedTask;
        }

        public string GetOutput()
        {
            return _builder.ToString();
        }
    }
}