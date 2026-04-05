namespace BackToStockDataEE71
{
    public interface IModemProfile
    {
        void Load();

        string GetWifiSSID(int radio = 2);
        string GetWifiPassword();
        string GetWebPassword();

        void SetWifiSSID2G(string value);
        void SetWifiSSID5G(string value);
        void SetWifiPassword(string value);
        void SetWebPassword(string value);

        void SaveAll();

        string GetWifiPreview();
        string GetWebPreview();
    }
}