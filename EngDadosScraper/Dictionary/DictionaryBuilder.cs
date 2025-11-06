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

            using var writer = new StreamWriter(caminho);
            writer.WriteLine("id_unico,description,file_path");
            foreach (var meta in metadados)
            {
                writer.WriteLine($"{meta.IdUnico},{meta.Description},{meta.FilePath}");
            }
        }
    }
}