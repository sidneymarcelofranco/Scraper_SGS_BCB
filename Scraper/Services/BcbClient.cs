using EngDadosScraper.Models;
using Newtonsoft.Json;

namespace EngDadosScraper.Services
{
    public class BcbClient
    {
        private readonly HttpClient _httpClient;

        public BcbClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Serie>> ObterSerieAsync(int codigoSgs)
        {
            // Definir período dos últimos 2 anos para evitar problemas de limite
            var dataFinal = DateTime.Today;
            var dataInicial = dataFinal.AddYears(-2);
            
            var dataInicialStr = dataInicial.ToString("dd/MM/yyyy");
            var dataFinalStr = dataFinal.ToString("dd/MM/yyyy");

            // URLs com parâmetros de data
            var urls = new[]
            {
                $"https://api.bcb.gov.br/dados/serie/bcdata.sgs.{codigoSgs}/dados?formato=json&dataInicial={dataInicialStr}&dataFinal={dataFinalStr}",
                $"https://api.bcb.gov.br/dados/serie/bcdata.sgs.{codigoSgs}/dados/ultimos/100?formato=json"
            };

            foreach (var baseUrl in urls)
            {
                try
                {
                    Console.WriteLine($"[DEBUG] Tentando URL: {baseUrl}");
                    
                    using var request = new HttpRequestMessage(HttpMethod.Get, baseUrl);
                    request.Headers.Add("User-Agent", "EngDadosScraper/1.0");
                    request.Headers.Add("Accept", "application/json");
                    
                    var response = await _httpClient.SendAsync(request);
                    
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        
                        // Verificar se não é uma mensagem de erro
                        if (content.Contains("\"error\"") || content.Contains("\"message\""))
                        {
                            Console.WriteLine($"[WARN] API retornou erro: {content.Substring(0, Math.Min(100, content.Length))}...");
                            continue;
                        }
                        
                        if (string.IsNullOrEmpty(content) || content.Trim() == "[]")
                        {
                            Console.WriteLine($"[WARN] Resposta vazia para série {codigoSgs}");
                            continue;
                        }

                        var dados = JsonConvert.DeserializeObject<List<dynamic>>(content);

                        if (dados == null || !dados.Any())
                        {
                            Console.WriteLine($"[WARN] Nenhum dado encontrado para série {codigoSgs}");
                            continue;
                        }

                        var series = dados.Select(d => new Serie
                        {
                            Data = DateTime.Parse(d.data.ToString()),
                            Valor = decimal.Parse(d.valor.ToString())
                        }).ToList();

                        Console.WriteLine($"[SUCCESS] Série {codigoSgs}: {series.Count} registros obtidos");
                        return series;
                    }
                    else
                    {
                        Console.WriteLine($"[WARN] {baseUrl} retornou: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[WARN] Erro com URL {baseUrl}: {ex.Message}");
                }
            }

            Console.WriteLine($"[ERROR] Todas as URLs falharam para série {codigoSgs}");
            return new List<Serie>();
        }
    }
}