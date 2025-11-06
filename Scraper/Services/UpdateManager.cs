using EngDadosScraper.Models;
using EngDadosScraper.Utils;
using EngDadosScraper.Dictionary;
using Microsoft.Extensions.Configuration;

namespace EngDadosScraper.Services
{
    public class UpdateManager
    {
        private readonly BcbClient _client;
        private readonly CsvWriter _csv;
        private readonly DictionaryBuilder _dictionary;
        private readonly IConfiguration _config;

        public UpdateManager(BcbClient client, CsvWriter csv, DictionaryBuilder dictionary, IConfiguration config)
        {
            _client = client;
            _csv = csv;
            _dictionary = dictionary;
            _config = config;
        }

        public async Task ExecutarAsync()
        {
            var outputPath = _config["OutputPath"] ?? "data/";
            
            // Usando configuração dinâmica ao invés de modelo específico
            var seriesConfig = _config.GetSection("Series");
            var seriesArray = seriesConfig.GetChildren().ToArray();

            if (!Directory.Exists(outputPath))
            {
                Directory.CreateDirectory(outputPath);
                Logger.Info($"Diretório criado: {outputPath}");
            }

            var metadados = new List<SerieMetadata>();
            var totalSeries = seriesArray.Length;
            var seriesProcessadas = 0;

            // Log apenas no arquivo
            Logger.Info($"Iniciando processamento de {totalSeries} séries");
            Logger.Info($"Diretório de saída: {outputPath}");

            foreach (var serieSection in seriesArray)
            {
                try
                {
                    seriesProcessadas++;
                    
                    var codigo = serieSection.GetValue<int>("Codigo");
                    var nome = serieSection.GetValue<string>("Nome") ?? "unknown";
                    var descricao = serieSection.GetValue<string>("Descricao") ?? "";
                    var idUnico = serieSection.GetValue<string>("IdUnico") ?? nome;
                    var description = serieSection.GetValue<string>("Description") ?? "";
                    
                    // Terminal: progresso simples
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"[{seriesProcessadas}/{totalSeries}] {nome}");
                    Console.ResetColor();
                    
                    // Arquivo: log detalhado
                    Logger.Info($"Processando série: {nome} (Código: {codigo})");
                    
                    var dados = await _client.ObterSerieAsync(codigo);
                    
                    if (!dados.Any())
                    {
                        Logger.Warning($"Nenhum dado encontrado para série {nome}");
                        continue;
                    }
                    
                    var caminho = Path.Combine(outputPath, $"{nome}.csv");
                    _csv.EscreverSerie(caminho, dados);

                    metadados.Add(new SerieMetadata
                    {
                        Codigo = codigo,
                        Nome = nome,
                        Descricao = descricao,
                        IdUnico = idUnico,
                        Description = description,
                        FilePath = $"{nome}.csv"
                    });

                    // Arquivo: detalhes completos
                    Logger.Info($"Série {nome} salva: {Path.GetFileName(caminho)} ({dados.Count} registros)");
                    
                    // Terminal: apenas confirmação visual
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✓ {nome} ({dados.Count} registros)");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    var nomeErro = serieSection.GetValue<string>("Nome") ?? "série desconhecida";
                    Logger.Erro($"Falha ao processar {nomeErro}", ex);
                }
            }

            // Gerar dicionário
            try
            {
                var dictionaryPath = Path.Combine(outputPath, "dictionary.csv");
                _dictionary.GerarDicionario(dictionaryPath, metadados);
                
                Logger.Info($"Dicionário gerado: {Path.GetFileName(dictionaryPath)}");
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✓ Dicionário: {metadados.Count} séries documentadas");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Logger.Erro("Falha ao gerar dicionário", ex);
            }

            // Log final apenas no arquivo
            Logger.Info($"Processamento concluído: {metadados.Count}/{totalSeries} séries processadas");
        }
    }
}