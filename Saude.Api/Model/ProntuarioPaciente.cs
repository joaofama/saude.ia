namespace Saude.Api.Model
{
    // O Prontuário do Paciente (Contexto)
    public class ProntuarioPaciente
    {
        public double Peso { get; set; }
        public double Altura { get; set; }
        public int Idade { get; set; }
        public double Imc { get; set; }
        public double Tmb { get; set; }

        // O Nutricionista vai ler o laudo que o Clínico escreveu aqui:
        public string LaudoClinicoBase { get; set; } = "";
    }
}
