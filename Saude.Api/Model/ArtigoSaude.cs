namespace Saude.Api.Model
{
    public class ArtigoSaude(string categoria, string conteudo)
    {
        public string Categoria { get; set; } = categoria;
        public string Conteudo { get; set; } = conteudo;
    }
}
