namespace rolezindesktop.Models
{
    public class PerfilResponse
    {
        public long Id { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string? ImagemUrl { get; set; }
        public string? Biografia { get; set; }
        public short QuantidadeConquistas { get; set; }
        public string NomePlano { get; set; } = string.Empty;
        public int SeguidoresContagem { get; set; }
        public int SeguindoContagem { get; set; }
        public string Status { get; set; } = "Ativo";
    }
}
