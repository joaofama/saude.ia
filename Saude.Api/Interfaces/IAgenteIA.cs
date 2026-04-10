using Saude.Api.Model;
using Saude.Api.Services;

namespace Saude.Api.Interfaces
{

    // O Contrato (Padrão Strategy)
    public interface IAgenteIA
    {
        Task<string> AnalisarAsync(ProntuarioPaciente paciente);
    }
}
