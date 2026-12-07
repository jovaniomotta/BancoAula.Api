using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

/// <summary>
/// Controlador responsável pelas operações relacionadas às contas bancárias.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ContasController : ControllerBase
{
    private readonly IContaService _service;

    /// <summary>
    /// initializes a new instance of the <see cref="ContasController"/> class. 
    /// </summary>
    /// <param name="service"></param>

    public ContasController(IContaService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtém todas as contas bancárias.
    /// </summary>
    /// <returns>Lista com todas as contas cadastradas.</returns>
    [AllowAnonymous]
    [HttpGet("publico")]
    public async Task<ActionResult<List<ContaResponseDto>>> Get()
    {
        var contas = await _service.GetTodasAsync();
        return Ok(contas);
    }

/// <summary>
/// Busca uma conta pelo identificador.
/// </summary>
/// <remarks>
/// Requer autenticação: clique em **Authorize** e cole o token JWT obtido no login.
/// 
/// Exemplo:
/// 
///     GET /api/contas/1
/// </remarks>
/// <param name="id">Id da conta.</param>
/// <response code="200">Conta encontrada.</response>
/// <response code="401">Token ausente ou inválido.</response>
/// <response code="404">Conta não existe.</response>
[Authorize]
[ProducesResponseType(typeof(ContaResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ContaResponseDto>> GetPorId(int id)=> Ok(await _service.GetPorIdAsync(id));                                                         

    /// <summary>
    /// Cria uma nova conta bancária.
    /// </summary>
    /// <param name="nova">Dados da conta a ser criada.</param>
    /// <returns>A conta criada.</returns>
    [HttpPost]
    public async Task<ActionResult<ContasDto>> Criar(ContasDto nova)
    {
        var tiposValidos = new[] { "Corrente", "Poupanca", "Salario" };

        if (!tiposValidos.Contains(nova.Tipo))
        {
            return BadRequest("Tipo de conta inválido. Use: Corrente, Poupanca ou Salario.");
        }

        var conta = await _service.CriarAsync(nova);
        return CreatedAtAction(nameof(GetPorId), new { id = conta.Numero }, conta);
    }

  
// [HttpPost("{id:int}/depositar")]
//     public ActionResult<Conta> Depositar(int id, ValorDto valor)
//     {
//         var conta = _contas.FirstOrDefault(c => c.Id == id);
//         if(conta == null){
//             return NotFound();
//         }
//         if(valor.Valor <=0)
//             return BadRequest("O valor do depósito deve ser maior que zero.");
//         conta.Saldo += valor.Valor;
//         return Ok(conta);
//     }


    //     [HttpPut("{id:int}")]
    // public IActionResult Atualizar(int id, Conta dados){
    //     var conta = _contas.FirstOrDefault(c => c.Id == id);
    //     if(conta == null){
    //         return NotFound();
    //     }
    //     conta.Tipo = dados.Tipo;
    //     conta.Saldo = dados.Saldo;
    //     conta.Ativa = dados.Ativa;
    //     return NoContent();
    // }
    /// <summary>
    /// Remove uma conta pelo identificador.
    /// </summary>
    /// <param name="id">Id da conta a ser removida.</param>
    /// <returns>Uma resposta indicando que a conta foi removida ou que não foi encontrada.</returns>
    [Authorize(Roles = "Gerente")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id){
        var conta = await _service.RemoverAsync(id);
        if(!conta){
            return NotFound();
        }
        return NoContent();
    }

    /// <summary>
    /// Realiza um saque em uma conta bancária.
    /// </summary>
    /// <param name="id">Identificador da conta.</param>
    /// <param name="valor">Valor a ser sacado.</param>
    /// <returns>A conta atualizada após o saque.</returns>
    [HttpPost("{id:int}/sacar")]
    public async Task<ActionResult<ContaResponseDto>> Sacar(int id, ValorDto valor) => Ok(await _service.SacarAsync(id, valor.Valor));

    /// <summary>
    /// Realiza um depósito em uma conta bancária.
    /// </summary>
    /// <param name="id">Identificador da conta.</param>
    /// <param name="valor">Valor a ser depositado.</param>
    /// <returns>A conta atualizada após o depósito.</returns>
    [HttpPost("{id:int}/depositar")]
    public async Task<ActionResult<ContaResponseDto>> Depositar(int id, ValorDto valor) => Ok(await _service.DepositarAsync(id, valor.Valor));
    /// <summary>
    /// Obtém as transações associadas a uma conta.
    /// </summary>
    /// <param name="id">Identificador da conta.</param>
    /// <returns>Dados da conta e suas transações.</returns>
    [HttpGet("{id:int}/buscartransacoes")]
    public async Task<ActionResult<ContaResponseDto>> GetTransacoes(int id) => Ok(await _service.GetPorIdAsync(id));

    /// <summary>
    /// Realiza uma transferência entre duas contas bancárias.
    /// </summary>
    [HttpPost("transferir")]
    public async Task<IActionResult> Transferir(TransferenciaDto transferencia)
    {
        await _service.TransferirAsync(transferencia.ContaOrigemId, transferencia.ContaDestinoId, transferencia.Valor);
        return Ok(new { mensagem = "Transferência realizada com sucesso." });
    }

    /// <summary>
    /// Obtém o extrato da conta com filtros opcionais de data e tipo.
    /// </summary>
    [HttpGet("{id:int}/extrato")]
    public async Task<ActionResult<List<TransacaoResponseDto>>> GetExtrato(
        int id,
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] string? tipo)
    {
        var extrato = await _service.GetExtratoAsync(id, dataInicio, dataFim, tipo);
        return Ok(extrato);
    }
}