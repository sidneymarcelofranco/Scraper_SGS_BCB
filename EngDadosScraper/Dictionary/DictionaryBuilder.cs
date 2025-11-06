using EngDadosScraper.Models;

namespace EngDadosScraper.Dictionary
{
    public class DictionaryBuilder
    {
        public void GerarDicionario(string caminho, List<SerieMetadata> metadados)
        {
            var diretorio = Path.GetDirectoryName(caminho);
            if (!string.IsNullOrEmpty(diretorio) && !Directory.Exists(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            using var writer = new StreamWriter(caminho, false, System.Text.Encoding.UTF8);
            
            // Header do CSV conforme especificação do teste
            writer.WriteLine("id_unico,description,file_path");
            
            foreach (var meta in metadados)
            {
                // Escapar aspas duplas na descrição se houver
                var descricaoEscapada = meta.Description?.Replace("\"", "\"\"") ?? "";
                
                // Formato: id_unico,description,file_path
                writer.WriteLine($"{meta.IdUnico},\"{descricaoEscapada}\",{meta.FilePath}");
            }
        }
    }
}