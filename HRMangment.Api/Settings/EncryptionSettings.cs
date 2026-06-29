namespace HRMangment.Api.Settings
{
    public class EncryptionSettings
    {
        public static string cryptionName = "CryptoSettings";
        public string Key { get; set; }
        public string IV { get; set; }
    }
}