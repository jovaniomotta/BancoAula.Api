/// <summary>
/// Fornece os serviços de operações relacionadas a contas bancárias.
/// </summary>
public class ContaService : IContaService
{
    private readonly IContaRepository _repository;

    public ContaService(IContaRepository repository)
    {
        _repository = repository;
    }

    public async Task<ContaResponseDto> SacarAsync(int id, decimal valor)
    {
         if (valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        var conta = await _repository.GetPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Conta com ID {id} não encontrada.");

          if (!conta.Ativa)
            throw new InvalidOperationException("Não é possível sacar de uma conta inativa.");

        if (conta.Saldo < valor)
        {
            throw new SaldoInsuficienteException("Saldo insuficiente para realizar o saque.");
        }

        conta.Saldo -= valor;

                conta.Transacoes.Add(new Transacao
        {
            Descricao = "Saque",
            Tipo = "Saque",
            Valor = valor,
            DataHora = DateTime.UtcNow
        });

        await _repository.AtualizarAsync(conta);

       return Mapper(conta);

    }

    //buscar 1 conta
    public async Task<ContaResponseDto?> GetPorIdAsync(int id)
    {
        var conta = await _repository.GetPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Conta com ID {id} não encontrada.");
        

        return Mapper(conta);

    }

    public Task<ContaResponseDto?> Get(int id)
    {
        return GetPorIdAsync(id);
    }

    public async Task<List<ContasDto>> GetTodasAsync()
    {
        var contas = await _repository.GetTodasAsync();
        return contas.Select(c => new ContasDto
        {
            Numero = c.Numero,
            Tipo = c.Tipo,
            Saldo = c.Saldo,
            Ativa = c.Ativa,
            ClienteId = c.ClienteId,
            AgenciaId = c.AgenciaId
        }).ToList();
    }
    //criar conta
    public async Task<ContasDto> CriarAsync(ContasDto nova)
    {
        var conta = new Conta
        {
            Numero = nova.Numero,
            Tipo = nova.Tipo,
            Saldo = nova.Saldo,
            Ativa = nova.Ativa,
            ClienteId = nova.ClienteId,
            AgenciaId = nova.AgenciaId
        };

        var criada = await _repository.CriarAsync(conta);
        return new ContasDto
        {
            Numero = criada.Numero,
            Tipo = criada.Tipo,
            Saldo = criada.Saldo,
            Ativa = criada.Ativa,
            ClienteId = criada.ClienteId,
            AgenciaId = criada.AgenciaId
        };
    }
    //deletar conta
    public async Task<bool> RemoverAsync(int id)
    {
        return await _repository.RemoveAsync(id);
    }

    public async Task<ContaResponseDto> DepositarAsync(int id, decimal valor)
{
     if (valor <= 0)
            throw new ArgumentException("O valor do depósito deve ser maior que zero.");
    var conta = await _repository.GetPorIdAsync(id)
        ?? throw new KeyNotFoundException($"Conta {id} não encontrada.");
     if (!conta.Ativa)
            throw new InvalidOperationException("Não é possível depositar em uma conta inativa.");
    conta.Saldo += valor;

    conta.Transacoes.Add(new Transacao
    {
        Descricao = "Depósito",
        Tipo = "Deposito",
        Valor = valor,
        DataHora = DateTime.UtcNow
    });

    await _repository.AtualizarAsync(conta);

    return Mapper(conta);
}


public async Task TransferirAsync(int contaOrigemId, int contaDestinoId, decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor da transferência deve ser maior que zero.");

        if (contaOrigemId == contaDestinoId)
            throw new ArgumentException("A conta de origem e destino não podem ser a mesma.");

        var origem = await _repository.GetPorIdAsync(contaOrigemId)
            ?? throw new KeyNotFoundException($"Conta de origem {contaOrigemId} não encontrada.");

        var destino = await _repository.GetPorIdAsync(contaDestinoId)
            ?? throw new KeyNotFoundException($"Conta de destino {contaDestinoId} não encontrada.");

        if (!origem.Ativa || !destino.Ativa)
            throw new InvalidOperationException("As contas precisam estar ativas.");

        if (origem.Saldo < valor)
            throw new SaldoInsuficienteException("Saldo insuficiente na conta de origem.");

        origem.Saldo -= valor;
        destino.Saldo += valor;

        var agora = DateTime.UtcNow;

        origem.Transacoes.Add(new Transacao
        {
            Descricao = $"Transferência enviada para conta {destino.Numero}",
            Tipo = "Transferencia",
            Valor = valor,
            DataHora = agora
        });

        destino.Transacoes.Add(new Transacao
        {
            Descricao = $"Transferência recebida da conta {origem.Numero}",
            Tipo = "Transferencia",
            Valor = valor,
            DataHora = agora
        });

        await _repository.AtualizarAsync(origem);
        await _repository.AtualizarAsync(destino);
    }

        public async Task<List<TransacaoResponseDto>> GetExtratoAsync(int contaId, DateTime? dataInicio, DateTime? dataFim, string? tipo)
    {
        var conta = await _repository.GetPorIdAsync(contaId)
            ?? throw new KeyNotFoundException($"Conta com ID {contaId} não encontrada.");
        var transacoes = await _repository.GetTransacaosPorContaIdAsync(contaId);
        var query = transacoes.AsQueryable();

        if (dataInicio.HasValue)
            query = query.Where(t => t.DataHora >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(t => t.DataHora <= dataFim.Value);

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(t => t.Tipo.Equals(tipo, StringComparison.OrdinalIgnoreCase));

        return query.OrderByDescending(t => t.DataHora)
                    .Select(t => new TransacaoResponseDto
                    {
                        Id = t.Id,
                        Descricao = t.Descricao,
                        Tipo = t.Tipo,
                        Valor = t.Valor,
                        DataHora = t.DataHora
                    })
            .ToList();
    }
public async Task<List<Transacao>> GetTransacaosPorContaIdAsync(int id)
    {
        return await _repository.GetTransacaosPorContaIdAsync(id);
    }

    private static ContaResponseDto Mapper(Conta conta)
    {
        return new ContaResponseDto
        {
           Id = conta.Id,
           Numero = conta.Numero,
              Tipo = conta.Tipo,
              Saldo = conta.Saldo
        };
    }
}
