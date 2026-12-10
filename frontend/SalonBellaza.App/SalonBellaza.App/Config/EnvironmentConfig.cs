namespace SalonBellaza.App.Config
{
    public static class EnvironmentConfig
    {
        // URL del perfil "https" de SalonBelleza.Api (Properties/launchSettings.json)
        public const string BaseUrl = "https://localhost:7027/";

        // El emulador de Android ve la máquina anfitriona en 10.0.2.2 (no en localhost)
        public const string BaseUrlAndroidEmulador = "https://10.0.2.2:7027/";

        public static string UrlActual =>
            DeviceInfo.Platform == DevicePlatform.Android ? BaseUrlAndroidEmulador : BaseUrl;
    }
}
