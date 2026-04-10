using Saude.Api.Interfaces;
using Saude.Api.Model;

namespace Saude.Api.Services
{
    public class AgenteNutricionista : IAgenteIA
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public AgenteNutricionista(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["GoogleAi:ApiKey"] ?? throw new Exception("API Key ausente");
        }

        public async Task<string> AnalisarAsync(ProntuarioPaciente paciente)
        {
            var prompt = $@"Você é um nutricionista especialista.
O Clínico Geral gerou este laudo: '{paciente.LaudoClinicoBase}'.
Taxa Metabólica Basal: {paciente.Tmb} kcal.
Crie uma sugestão de dieta equilibrada com 3 refeições baseada neste laudo, usando formatação Markdown (negritos e listas).";

            return await GeminiCore.ProcessarPromptAsync(_httpClient, _apiKey, prompt);
        }
    }
}