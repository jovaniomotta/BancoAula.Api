using BancoAula.Api.Models.Credito;

public interface IEmprestimoRepository
{
    Task<Emprestimo?> GetPorIdAsync(int id);
    Task<List<Emprestimo>> GetPorClienteIdAsync(int clienteId);
    Task<Parcela?> GetParcelaPorIdAsync(int parcelaId);
    Task<Emprestimo> CriarAsync(Emprestimo emprestimo);
    Task AtualizarAsync(Emprestimo emprestimo);
}