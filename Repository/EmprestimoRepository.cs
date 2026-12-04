using Microsoft.EntityFrameworkCore;
using BancoAula.Api.Models.Credito;

public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly BancoContext _context;

    public EmprestimoRepository(BancoContext context)
    {
        _context = context;
    }

    public async Task<Emprestimo?> GetPorIdAsync(int id)
    {
        return await _context.Emprestimos
            .Include(e => e.Parcelas)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<Emprestimo>> GetPorClienteIdAsync(int clienteId)
    {
        return await _context.Emprestimos
            .Include(e => e.Parcelas)
            .Where(e => e.ClienteId == clienteId)
            .ToListAsync();
    }

    public async Task<Parcela?> GetParcelaPorIdAsync(int parcelaId)
    {
        return await _context.Parcelas
            .Include(p => p.Emprestimo)
                .ThenInclude(e => e!.Parcelas)
            .FirstOrDefaultAsync(p => p.Id == parcelaId);
    }

    public async Task<Emprestimo> CriarAsync(Emprestimo emprestimo)
    {
        _context.Emprestimos.Add(emprestimo);
        await _context.SaveChangesAsync();
        return emprestimo;
    }

    public async Task AtualizarAsync(Emprestimo emprestimo)
    {
        _context.Emprestimos.Update(emprestimo);
        await _context.SaveChangesAsync();
    }
}
