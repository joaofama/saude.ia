using Microsoft.AspNetCore.Mvc;
using Saude.Api.Model;
using Saude.Api.Services;

namespace Saude.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaudeController : ControllerBase
    {
        private readonly OrquestradorSaude _orquestrador;

        public SaudeController(OrquestradorSaude orquestrador)
        {
            _orquestrador = orquestrador;
        }

        [HttpPost("analisar")]
        public async Task<IActionResult> AnalisarPerfil([FromBody] PerfilUsuario perfil)
        {
            // O orquestrador agora devolve um objeto estruturado com todos os laudos
            var resultadoIA = await _orquestrador.ExecutarConsultaCompletaAsync(perfil.Peso, perfil.Altura, perfil.Idade);

            // O ASP.NET transforma automaticamente em JSON: { "relatorio": { "imc": ..., "tmb": ..., "laudoClinico": ... } }
            return Ok(new { relatorio = resultadoIA });
        }
    }
}