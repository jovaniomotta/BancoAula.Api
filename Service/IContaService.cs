public interface IContaService
{
    Task<List<ContasDto>> GetTodasAsync();
    Task<ContaResponseDto?> GetPorIdAsync(int id);
    Task<ContasDto> CriarAsync(ContasDto nova);
    Task<bool> RemoverAsync(int id);
    Task<ContaResponseDto> SacarAsync(int id, decimal valor);
    Task<ContaResponseDto> DepositarAsync(int id, decimal valor);
    Task<List<Transacao>> GetTransacaosPorContaIdAsync(int id);
    Task TransferirAsync(int contaOrigemId, int contaDestinoId, decimal valor);
    Task<List<TransacaoResponseDto>> GetExtratoAsync(int contaId, DateTime? dataInicio, DateTime? dataFim, string? tipo);


    }