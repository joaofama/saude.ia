using Saude.Api.Model;

namespace Saude.Api.Rag
{
    public class BaseDeConhecimentoService
    {
        // Simulando um banco de dados de artigos médicos (como PDFs do Ministério da Saúde)
        private readonly List<ArtigoSaude> _bancoDeArtigos = new()
        {
            new ArtigoSaude("Abaixo do peso", "Para ganho de peso saudável, focar em superávit calórico com proteínas de alto valor biológico e treinos de hipertrofia."),
            new ArtigoSaude("Peso Normal", "Manutenção da saúde exige 150 minutos de exercícios aeróbicos semanais e dieta rica em fibras e vegetais."),
            new ArtigoSaude("Sobrepeso", "A OMS recomenda redução gradual de 300 a 500 calorias diárias da TMB. Priorizar alimentos de baixa densidade calórica para dar saciedade."),
            new ArtigoSaude("Geral", "A hidratação ideal média é de 35ml de água por quilo de peso corporal por dia.")
        };

        public string BuscarDiretrizes(double imc)
        {
            // 1. Lógica de "Busca" (Retrieval)
            var artigosFiltrados = new List<string>();

            // Regra de negócio simples para buscar o texto certo
            if (imc < 18.5) artigosFiltrados.Add(_bancoDeArtigos[0].Conteudo);
            else if (imc >= 18.5 && imc < 24.9) artigosFiltrados.Add(_bancoDeArtigos[1].Conteudo);
            else artigosFiltrados.Add(_bancoDeArtigos[2].Conteudo);

            // Sempre adiciona a diretriz geral (como beber água)
            artigosFiltrados.Add(_bancoDeArtigos[3].Conteudo);

            // 2. Formata os artigos encontrados em um único texto
            return string.Join("\n- ", artigosFiltrados);
        }
    }
}
