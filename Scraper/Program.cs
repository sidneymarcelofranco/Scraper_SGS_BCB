using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using EngDadosScraper.Services;
using EngDadosScraper.Dictionary;
using EngDadosScraper.Utils;

// Configurar log incremental
Logger.ConfigurarLogArquivo();

// Mostrar estatísticas do histórico
Logger.MostrarEstatisticasLog();

var config = new ConfigLoader().Configuration;
var services = new ServiceCollection();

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
    Console.WriteLine("Iniciando coleta BCB...");
    Logger.Info("INICIANDO COLETA DE SÉRIES BCB");
    
    await manager.ExecutarAsync();
    
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Execução concluída!");
    Console.ResetColor();
    
    Logger.FinalizarLog("SUCESSO");
}
catch (Exception ex)
{
    Console.WriteLine($"ERRO: {ex.Message}");
    Logger.Erro("Falha crítica na execução", ex);
    Logger.FinalizarLog("ERRO");
    Environment.Exit(1);
}
