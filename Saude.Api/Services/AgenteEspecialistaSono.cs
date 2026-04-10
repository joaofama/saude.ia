using Saude.Api.Interfaces;
using Saude.Api.Model;

namespace Saude.Api.Services
{
    public class AgenteEspecialistaSono : IAgenteIA
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public AgenteEspecialistaSono(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["GoogleAi:ApiKey"] ?? throw new Exception("API Key ausente");
        }

        public async Task<string> AnalisarAsync(ProntuarioPaciente paciente)
        {
            var prompt = $@"Você é um somnologista (especialista em sono).
Paciente de {paciente.Idade} anos. Laudo: '{paciente.LaudoClinicoBase}'.
Crie um protocolo prático de Higiene do Sono com 3 passos para ajudar na recuperação metabólica.";

            return await GeminiCore.ProcessarPromptAsync(_httpClient, _apiKey, prompt);
        }
    }
}