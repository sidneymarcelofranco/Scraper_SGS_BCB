using Microsoft.Extensions.Configuration;
using EngDadosScraper.Models;
using EngDadosScraper.Dictionary;
using EngDadosScraper.Utils;

namespace EngDadosScraper.Services
{
    public class UpdateManager
    {
        private readonly BcbClient _client;
        private readonly CsvWriter _csv;
        private readonly DictionaryBuilder _dict;
        private readonly IConfiguration _config;

        public UpdateManager(BcbClient client, CsvWriter csv, DictionaryBuilder dict, IConfiguration config)
        {
            _client = client;
            _csv = csv;
            _dict = dict;
            _config = config;
        }

        public async Task ExecutarAsync()
        {
            var series = _config.GetSection("Series").Get<List<SerieMetadata>>();
            if (series == null || !series.Any())
            {
                throw new InvalidOperationException("Nenhuma série configurada no appsettings.json");
            }

            var outputPath = _config["OutputPath"] ?? "data/";
            
            // Criar diretório se não existir
            if (!Directory.Exists(outputPath))
            {
                Directory.CreateDirectory(outputPath);
            }

            var metadados = new List<SerieMetadata>();

            foreach (var serie in series)
            {
                try
                {
                    Logger.Info($"Processando série: {serie.Nome} (Código: {serie.Codigo})");
                    
                    var dados = await _client.ObterSerieAsync(serie.Codigo);
                    var nomeArquivo = $"{serie.IdUnico}.csv";
                    var caminho = Path.Combine(outputPath, nomeArquivo);
                    
                    _csv.EscreverSerie(caminho, dados);

                    metadados.Add(new SerieMetadata
                    {
                        IdUnico = serie.IdUnico,
                        Description = serie.Description,
                        FilePath = nomeArquivo  // Apenas o nome do arquivo, não o path completo
                    });

                    Logger.Info($"Série {serie.Nome} salva em: {nomeArquivo}");
                }
                catch (Exception ex)
                {
                    Logger.Erro($"Erro ao processar série {serie.Nome}", ex);
                }
            }

            var dictionaryPath = Path.Combine(outputPath, "dictionary.csv");
            _dict.GerarDicionario(dictionaryPath, metadados);
            
            Logger.Info($"Dicionário gerado em: {dictionaryPath}");
        }
    }
}