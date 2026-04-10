using Saude.Api.Interfaces;
using Saude.Api.Model;

namespace Saude.Api.Services
{
    public class AgenteClinico : IAgenteIA
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public AgenteClinico(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["GoogleAi:ApiKey"] ?? throw new Exception("API Key ausente");
        }

        public async Task<string> AnalisarAsync(ProntuarioPaciente paciente)
        {
            var prompt = $@"Você é um clínico geral empático.
Paciente: {paciente.Idade} anos, {paciente.Peso}kg, {paciente.Altura}m. IMC: {paciente.Imc} | TMB: {paciente.Tmb} kcal.
Faça um resumo acolhedor da saúde do paciente. Não recomende dietas específicas nem treinos, deixe isso para os especialistas.";

            return await GeminiCore.ProcessarPromptAsync(_httpClient, _apiKey, prompt);
        }
    }
}