using Saude.Api.Interfaces;
using Saude.Api.Model;

namespace Saude.Api.Services
{
    public class AgenteTreinador : IAgenteIA
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public AgenteTreinador(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["GoogleAi:ApiKey"] ?? throw new Exception("API Key ausente");
        }

        public async Task<string> AnalisarAsync(ProntuarioPaciente paciente)
        {
            var prompt = $@"Você é um personal trainer.
Paciente ({paciente.Idade} anos, {paciente.Peso}kg). Laudo Clínico: '{paciente.LaudoClinicoBase}'.
Crie uma rotina de exercícios segura e realista para a semana, respeitando as limitações do peso e idade.";

            return await GeminiCore.ProcessarPromptAsync(_httpClient, _apiKey, prompt);
        }
    }
}