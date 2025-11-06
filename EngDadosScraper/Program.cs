using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using EngDadosScraper.Services;
using EngDadosScraper.Dictionary;
using EngDadosScraper.Utils;

var config = new ConfigLoader().Configuration;

var services = new ServiceCollection();

// Configurar HttpClient básico (headers serão adicionados no BcbClient)
services.AddSingleton<HttpClient>(provider =>
{
    var client = new HttpClient();
    client.Timeout = TimeSpan.FromSeconds(30);
    return client;
});

services.AddSingleton<BcbClient>();
services.AddSingleton<CsvWriter>();
services.AddSingleton<DictionaryBuilder>();
services.AddSingleton<UpdateManager>();
services.AddSingleton<IConfiguration>(config);

var provider = services.BuildServiceProvider();
var manager = provider.GetRequiredService<UpdateManager>();

try
{
    await manager.ExecutarAsync();
    Logger.Info("Execução concluída com sucesso.");
}
catch (Exception ex)
{
    Logger.Erro("Erro durante a execução", ex);
}
