using Shaunebu.Azure.AppConfiguration.Models;
using Shaunebu.Azure.AppConfiguration.Services;

Console.WriteLine("Azure App Configurations");


var configurations = new List<ConfigurationDto>()
{
    new ConfigurationDto
    {
        Environment = "DEV",
        AzureAppConfigConnectionString = "Endpoint=https://yourUrl.azconfig.io;Id=+UGT;Secret=E7ubZItb3wp5oT7Z3DybewoiJzMGgaqa7lpJrQpke27FYKuvok1QJQQJ99BIACYeBjF3q9iGAAACAZAC1l69",
        JsonFileName = "Config-DEV.json",
        XmlFileName = "Config-DEV.xml",
        AllJsonFileName = "Config-All.json",
        AllXmlFileName = "Config-All.xml"
    },
     new ConfigurationDto
    {
        Environment = "PROD",
        AzureAppConfigConnectionString = "Endpoint=https://yourUrl.azconfig.io;Id=+UGT;Secret=E7ubZItb3wp5oT7Z3DybewoiJzMGgaqa7lpJrQpke27FYKuvok1QJQQJ99BIACYeBjF3q9iGAAACAZAC1l69",
        JsonFileName = "Config-PROD.json",
        XmlFileName = "Config-PROD.xml",
        AllJsonFileName = "Config-All.json",
        AllXmlFileName = "Config-All.xml"
    }
};

AppConfigurationService.Instance.Initialize(configurations, defaultEnvironment: "DEV");


var devConfigs = AppConfigurationService.Instance.GetAllConfigurationByEnvironment();

var prodConfigs = AppConfigurationService.Instance.GetAllConfigurationByEnvironment(environment: "PROD");

Console.WriteLine(devConfigs);
Console.WriteLine(prodConfigs);
Console.ReadLine();