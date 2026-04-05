using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BackToStockDataEE71
{
    public partial class BackToStockDetails : Form
    {
        public BackToStockDetails()
        {
            InitializeComponent();
        }

        private void BackToStockDetails_Load(object sender, EventArgs e)
        {
            try
            {
                AdbHelper.StartServer("adb.exe");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message, "ADB error");
            }
        }

        private void BackToStockDetails_FormClosing(object sender, FormClosingEventArgs e)
        {
            AdbHelper.StopServer();
        }

        private IModemProfile CreateProfile()
        {
            return new EE71();
        }

        private void buttonRead_Click(object sender, EventArgs e)
        {
            try
            {
                var profile = CreateProfile();
                profile.Load();

                textssid2g.Text = profile.GetWifiSSID(2);
                textssid5g.Text = profile.GetWifiSSID(5);
                textpasswdwifi.Text = profile.GetWifiPassword();
                textpasswdui.Text = profile.GetWebPassword();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message, "Read error");
            }
        }

        private void buttonWrite_Click(object sender, EventArgs e)
        {
            try
            {
                string ssid2g = textssid2g.Text.Trim();
                string ssid5g = textssid5g.Text.Trim();
                string wifiPassword = textpasswdwifi.Text.Trim();
                string uiPassword = textpasswdui.Text.Trim();

                if (!string.IsNullOrEmpty(wifiPassword) && wifiPassword.Length < 8)
                {
                    ShowError("Wi-Fi password must be at least 8 characters.", "Write error");
                    return;
                }

                var profile = CreateProfile();
                profile.Load();

                var written = new List<string>();

                if (!string.IsNullOrEmpty(ssid2g))
                {
                    profile.SetWifiSSID2G(ssid2g);
                    written.Add("SSID 2.4G");
                }

                if (!string.IsNullOrEmpty(ssid5g))
                {
                    profile.SetWifiSSID5G(ssid5g);
                    written.Add("SSID 5G");
                }

                if (!string.IsNullOrEmpty(wifiPassword))
                {
                    profile.SetWifiPassword(wifiPassword);
                    written.Add("Wi-Fi password");
                }
                if (!string.IsNullOrEmpty(uiPassword))
                {
                    profile.SetWebPassword(uiPassword);
                    written.Add("UI password");
                }

                if (written.Count == 0)
                {
                    MessageBox.Show(
                        "No data to write.",
                        "Info",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                profile.SaveAll();
                MessageBox.Show(
                    $"Written:\n- {string.Join("\n- ", written)}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message, "Write error");
            }
        }

        private static void ShowError(string message, string title)
        {
            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}