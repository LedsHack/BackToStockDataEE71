using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace BackToStockDataEE71
{
    public sealed class EE71 : IModemProfile
    {
        private const string WifiOriginalParameterPath = "/jrd-resource/resource/wifi_original_parameter";
        private const string WebsOriginalPasswordPath = "/jrd-resource/resource/webs_original_password";

        private readonly Dictionary<string, string> _wifiValues = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _webValues = new(StringComparer.OrdinalIgnoreCase);

        public void Load()
        {
            LoadWifi();
            LoadWeb();
        }

        public string GetWifiSSID(int radio = 2)
        {
            return radio == 5 ? GetWifiValue("ssid5g") : GetWifiValue("ssid2g");
        }

        public string GetWifiPassword()
        {
            return GetWifiValue("password");
        }

        public string GetWebPassword()
        {
            return GetWebValue("password");
        }

        public void SetWifiSSID2G(string value)
        {
            _wifiValues["ssid2g"] = value ?? string.Empty;
        }

        public void SetWifiSSID5G(string value)
        {
            _wifiValues["ssid5g"] = value ?? string.Empty;
        }

        public void SetWifiPassword(string value)
        {
            _wifiValues["password"] = value ?? string.Empty;
        }

        public void SetWebPassword(string value)
        {
            _webValues["password"] = value ?? string.Empty;
        }

        public void SaveAll()
        {
            AdbHelper.WriteTextFile(WifiOriginalParameterPath, BuildKeyValueMd5File(
                _wifiValues,
                new[] { "ssid2g", "ssid5g", "password" }));
            AdbHelper.WriteTextFile(WebsOriginalPasswordPath, BuildKeyValueMd5File(
                _webValues,
                new[] { "password" }));
        }


        public string GetWifiPreview()
        {
            return BuildKeyValueMd5File(_wifiValues, new[] { "ssid2g", "ssid5g", "password" });
        }

        public string GetWebPreview()
        {
            return BuildKeyValueMd5File(_webValues, new[] { "password" });
        }

        private void LoadWifi()
        {
            _wifiValues.Clear();
            string content = AdbHelper.ReadTextFile(WifiOriginalParameterPath);
            ParseKeyValueMd5File(content, _wifiValues);
        }

        private void LoadWeb()
        {
            _webValues.Clear();
            string content = AdbHelper.ReadTextFile(WebsOriginalPasswordPath);
            ParseKeyValueMd5File(content, _webValues);
        }

        private string GetWifiValue(string key)
        {
            return _wifiValues.TryGetValue(key, out var value) ? value : string.Empty;
        }

        private string GetWebValue(string key)
        {
            return _webValues.TryGetValue(key, out var value) ? value : string.Empty;
        }

        private static void ParseKeyValueMd5File(string content, Dictionary<string, string> target)
        {
            var lines = AdbHelper.NormalizeToLf(content)
                .Split('\n')
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            for (int i = 0; i < lines.Count; i++)
            {
                string line = lines[i];
                int eqIndex = line.IndexOf('=');

                if (eqIndex <= 0)
                    continue;

                string key = line[..eqIndex].Trim();
                string value = line[(eqIndex + 1)..];

                target[key] = value;

                if (i + 1 < lines.Count && IsMd5(lines[i + 1].Trim()))
                    i++;
            }
        }

        private static string BuildKeyValueMd5File(
            Dictionary<string, string> source,
            IEnumerable<string> orderedKeys)
        {
            var builder = new StringBuilder();
            var written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string key in orderedKeys)
            {
                if (!source.TryGetValue(key, out string value))
                    continue;

                Append(builder, key, value);
                written.Add(key);
            }

            foreach (var pair in source)
            {
                if (written.Contains(pair.Key))
                    continue;

                Append(builder, pair.Key, pair.Value);
            }

            return builder.ToString();
        }

        private static void Append(StringBuilder builder, string key, string value)
        {
            builder.Append(key)
                   .Append('=')
                   .Append(value)
                   .Append('\n')
                   .Append(CalculateMd5Line(key, value))
                   .Append('\n');
        }

        private static string CalculateMd5Line(string key, string value)
        {
            string data = $"{key}={value}\n";
            byte[] bytes = Encoding.ASCII.GetBytes(data);

            using var md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(bytes);

            var builder = new StringBuilder(hash.Length * 2);
            foreach (byte b in hash)
                builder.Append(b.ToString("x2"));

            return builder.ToString();
        }

        private static bool IsMd5(string value)
        {
            if (value.Length != 32)
                return false;

            foreach (char c in value)
            {
                bool isHex =
                    (c >= '0' && c <= '9') ||
                    (c >= 'a' && c <= 'f') ||
                    (c >= 'A' && c <= 'F');

                if (!isHex)
                    return false;
            }

            return true;
        }
    }
}