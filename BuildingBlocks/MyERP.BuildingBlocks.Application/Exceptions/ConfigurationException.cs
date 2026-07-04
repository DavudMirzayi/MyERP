namespace MyERP.BuildingBlocks.Application.Exceptions
{
    /// <summary>
    /// خطای پیکربندی
    /// </summary>
    public class ConfigurationException : ApplicationLayerException
    {
        public ConfigurationException(string configurationKey) : base($"Configuration '{configurationKey}' is missing or invalid.", "CONFIGURATION_ERROR")
        {
        }
    }
}
