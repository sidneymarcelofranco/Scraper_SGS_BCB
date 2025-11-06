using EngDadosScraper.Models;

public class CsvWriter
{
    public void EscreverSerie(string caminho, List<Serie> dados)
    {
        using var writer = new StreamWriter(caminho);
        writer.WriteLine("date,value");
        foreach (var item in dados)
        {
            writer.WriteLine($"{item.Data:yyyy-MM-dd},{item.Valor}");
        }
    }
}