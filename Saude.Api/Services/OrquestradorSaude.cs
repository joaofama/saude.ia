using Saude.Api.Model;

namespace Saude.Api.Services
{
    public class OrquestradorSaude
    {
        private readonly AgenteClinico _clinico;
        private readonly AgenteNutricionista _nutricionista;
        private readonly AgenteTreinador _treinador;
        private readonly AgentePsicologo _psicologo;
        private readonly AgenteEspecialistaSono _especialistaSono;

        public OrquestradorSaude(
            AgenteClinico clinico,
            AgenteNutricionista nutri,
            AgenteTreinador treinador,
            AgentePsicologo psicologo,
            AgenteEspecialistaSono especialistaSono)
        {
            _clinico = clinico;
            _nutricionista = nutri;
            _treinador = treinador;
            _psicologo = psicologo;
            _especialistaSono = especialistaSono;
        }

        public async Task<object> ExecutarConsultaCompletaAsync(double peso, double altura, int idade)
        {
            // Alterado de ContextoSaude para ProntuarioPaciente
            var paciente = new ProntuarioPaciente
            {
                Peso = peso,
                Altura = altura,
                Idade = idade,
                Imc = Math.Round(peso / (altura * altura), 2),
                Tmb = Math.Round((10 * peso) + (6.25 * (altura * 100)) - (5 * idade) + 5, 0)
            };

            // 1. Clínico roda sozinho
            string laudoClinico = await _clinico.AnalisarAsync(paciente);
            paciente.LaudoClinicoBase = laudoClinico;


            // 2. Passo Sequencial Seguro (Para respeitar o limite do plano gratuito do Google)
            // Em vez de rodar tudo junto, vamos chamar um, esperar terminar, e chamar o próximo.
            string laudoNutri = await _nutricionista.AnalisarAsync(paciente);
            string laudoTreino = await _treinador.AnalisarAsync(paciente);
            string laudoPsico = await _psicologo.AnalisarAsync(paciente);
            string laudoSono = await _especialistaSono.AnalisarAsync(paciente);

            // 3. Monta o objeto final e retorna para o Controller
            return new
            {
                imc = paciente.Imc,
                tmb = paciente.Tmb,
                laudoClinico = laudoClinico, // Esse já foi gerado lá no começo
                nutricao = laudoNutri,
                treino = laudoTreino,
                psicologia = laudoPsico,
                sono = laudoSono
            };
        }
    }
}