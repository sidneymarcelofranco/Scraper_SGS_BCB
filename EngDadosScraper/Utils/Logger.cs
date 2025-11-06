using System.Text;

namespace EngDadosScraper.Utils
{
    public static class Logger
    {
        private static string? _logFilePath;
        private static bool _fileLoggingEnabled = false;
        private static readonly object _lockObject = new object();

        public static void ConfigurarLogArquivo(string caminhoArquivo = "")
        {
            try
            {
                if (string.IsNullOrEmpty(caminhoArquivo))
                {
                    var logDirectory = "logs";
                    
                    if (!Directory.Exists(logDirectory))
                    {
                        Directory.CreateDirectory(logDirectory);
                    }
                    
                    // Arquivo único para log incremental
                    var nomeArquivo = "execucoes_bcb.txt";
                    _logFilePath = Path.Combine(logDirectory, nomeArquivo);
                }
                else
                {
                    var directory = Path.GetDirectoryName(caminhoArquivo);
                    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }
                    _logFilePath = caminhoArquivo;
                }

                _fileLoggingEnabled = true;

                // Cabeçalho da nova execução (append)
                var cabecalhoExecucao = new StringBuilder();
                cabecalhoExecucao.AppendLine("=".PadRight(80, '='));
                cabecalhoExecucao.AppendLine($"NOVA EXECUÇÃO - {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                cabecalhoExecucao.AppendLine("=".PadRight(80, '='));

                // Se arquivo não existe, criar com cabeçalho geral
                if (!File.Exists(_logFilePath))
                {
                    var cabecalhoGeral = new StringBuilder();
                    cabecalhoGeral.AppendLine("LOG HISTÓRICO - SISTEMA DE COLETA BCB");
                    cabecalhoGeral.AppendLine($"Arquivo criado em: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    cabecalhoGeral.AppendLine("=".PadRight(80, '='));
                    cabecalhoGeral.Append(cabecalhoExecucao.ToString());
                    
                    File.WriteAllText(_logFilePath, cabecalhoGeral.ToString(), Encoding.UTF8);
                }
                else
                {
                    // Append nova execução ao arquivo existente
                    File.AppendAllText(_logFilePath, cabecalhoExecucao.ToString(), Encoding.UTF8);
                }
                
                Console.WriteLine($"Log: {_logFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro configurando log: {ex.Message}");
                _fileLoggingEnabled = false;
            }
        }

        public static void Info(string message)
        {
            EscreverLogArquivo("INFO", message);
        }

        public static void Debug(string message)
        {
            EscreverLogArquivo("DEBUG", message);
        }

        public static void Warning(string message)
        {
            EscreverLogArquivo("AVISO", message);
        }

        public static void Erro(string message, Exception? exception = null)
        {
            var mensagemCompleta = exception != null 
                ? $"{message}\n    Exceção: {exception.Message}\n    Stack: {exception.StackTrace}"
                : message;
            
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"ERRO: {message}");
            Console.ResetColor();
            
            EscreverLogArquivo("ERRO", mensagemCompleta);
        }

        private static void EscreverLogArquivo(string nivel, string message)
        {
            if (!_fileLoggingEnabled || string.IsNullOrEmpty(_logFilePath)) return;

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            
            lock (_lockObject)
            {
                try
                {
                    var linhaLog = $"[{timestamp}] [{nivel}] {message}";
                    // SEMPRE APPEND - nunca sobrescrever
                    File.AppendAllText(_logFilePath, linhaLog + Environment.NewLine, Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro gravando log: {ex.Message}");
                }
            }
        }

        public static void FinalizarLog(string mensagemFinal = "")
        {
            if (!_fileLoggingEnabled || string.IsNullOrEmpty(_logFilePath)) return;

            try
            {
                var rodape = new StringBuilder();
                rodape.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] Execução finalizada: {mensagemFinal}");
                rodape.AppendLine("-".PadRight(80, '-'));
                rodape.AppendLine();

                // APPEND do rodapé
                File.AppendAllText(_logFilePath, rodape.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro finalizando log: {ex.Message}");
            }
        }

        // Método para limpeza periódica (opcional)
        public static void LimparLogsAntigos(int manterUltimasDias = 30)
        {
            if (!_fileLoggingEnabled || string.IsNullOrEmpty(_logFilePath)) return;

            try
            {
                var arquivo = new FileInfo(_logFilePath);
                
                // Se arquivo for muito antigo (mais de X dias), renomear para backup
                if (arquivo.Exists && arquivo.CreationTime < DateTime.Now.AddDays(-manterUltimasDias))
                {
                    var nomeBackup = $"backup_{DateTime.Now:yyyy-MM-dd}_execucoes_bcb.txt";
                    var caminhoBackup = Path.Combine(Path.GetDirectoryName(_logFilePath)!, nomeBackup);
                    
                    File.Move(_logFilePath, caminhoBackup);
                    Info($"Log arquivado como backup: {nomeBackup}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro limpando logs antigos: {ex.Message}");
            }
        }

        // Obter estatísticas do log
        public static void MostrarEstatisticasLog()
        {
            if (!_fileLoggingEnabled || string.IsNullOrEmpty(_logFilePath) || !File.Exists(_logFilePath)) return;

            try
            {
                var linhas = File.ReadAllLines(_logFilePath);
                var totalExecucoes = linhas.Count(l => l.Contains("NOVA EXECUÇÃO"));
                var totalErros = linhas.Count(l => l.Contains("[ERRO]"));
                
                Console.WriteLine($"Estatísticas do log: {totalExecucoes} execuções, {totalErros} erros registrados");
                Info($"Estatísticas: {totalExecucoes} execuções históricas, {totalErros} erros registrados");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro calculando estatísticas: {ex.Message}");
            }
        }
    }
}
