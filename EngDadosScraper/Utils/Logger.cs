namespace EngDadosScraper.Utils
{
    public static class Logger
    {
        public static void Info(string mensagem)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[INFO] {mensagem}");
            Console.ResetColor();
        }

        public static void Erro(string mensagem, Exception? ex = null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERRO] {mensagem}");
            if (ex != null)
                Console.WriteLine($"[EXCEÇÃO] {ex.Message}");
            Console.ResetColor();
        }
    }
}
