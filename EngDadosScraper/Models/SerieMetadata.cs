namespace EngDadosScraper.Models
{
    public class SerieMetadata
    {
        public int Codigo { get; set; }  // Mudança: de string para int
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string IdUnico { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? Unidade { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public string? Periodicidade { get; set; }
    }
}