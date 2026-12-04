public interface IEmprestimoService
{
    Task<EmprestimoResponseDto> SolicitarAsync(SolicitarEmprestimoDto dto);
    Task<EmprestimoResponseDto> GetPorIdAsync(int id);
    Task<List<EmprestimoResponseDto>> GetPorClienteIdAsync(int clienteId);
    Task<ParcelaResponseDto> PagarParcelaAsync(int parcelaId);
}
