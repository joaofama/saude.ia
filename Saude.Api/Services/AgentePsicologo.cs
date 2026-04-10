using Saude.Api.Interfaces;
using Saude.Api.Model;

namespace Saude.Api.Services
{
    public class AgentePsicologo : IAgenteIA
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public AgentePsicologo(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["GoogleAi:ApiKey"] ?? throw new Exception("API Key ausente");
        }

        public async Task<string> AnalisarAsync(ProntuarioPaciente paciente)
        {
            var prompt = $@"Você é um psicólogo focado em mudança de hábitos.
Paciente de {paciente.Idade} anos. Laudo: '{paciente.LaudoClinicoBase}'.
Escreva uma mensagem de apoio emocional e 3 dicas de como manter a resiliência e não desistir do processo.";

            return await GeminiCore.ProcessarPromptAsync(_httpClient, _apiKey, prompt);
        }
    }
}