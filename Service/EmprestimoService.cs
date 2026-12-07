using BancoAula.Api.Models.Credito;

public class EmprestimoService : IEmprestimoService
{
    private readonly IEmprestimoRepository _emprestimoRepo;
    private readonly IContaRepository _contaRepo;

    public EmprestimoService(IEmprestimoRepository emprestimoRepo, IContaRepository contaRepo)
    {
        _emprestimoRepo = emprestimoRepo;
        _contaRepo = contaRepo;
    }

    public async Task<EmprestimoResponseDto> SolicitarAsync(SolicitarEmprestimoDto dto)
    {
        if (dto.ValorSolicitado <= 0)
            throw new ArgumentException("O valor solicitado deve ser maior que zero.");

        if (dto.QuantidadeParcelas < 1 || dto.QuantidadeParcelas > 48)
            throw new ArgumentException("A quantidade de parcelas deve ser entre 1 e 48.");

        var conta = await _contaRepo.GetPorIdAsync(dto.ContaId)
            ?? throw new KeyNotFoundException($"Conta {dto.ContaId} não encontrada.");

        if (conta.ClienteId != dto.ClienteId)
            throw new ArgumentException("A conta informada não pertence a este cliente.");

        var emprestimosAnteriores = await _emprestimoRepo.GetPorClienteIdAsync(dto.ClienteId);
        bool possuiEmprestimoAtivo = emprestimosAnteriores.Any(e => e.Status == "Aprovado");

        var emprestimo = new Emprestimo
        {
            ClienteId = dto.ClienteId,
            ContaId = dto.ContaId,
            ValorSolicitado = dto.ValorSolicitado,
            TaxaJurosMensal = dto.TaxaJurosMensal,
            QuantidadeParcelas = dto.QuantidadeParcelas,
            DataSolicitacao = DateTime.UtcNow
        };

        // Análise automática de crédito
        if (!conta.Ativa)
        {
            emprestimo.Status = "Recusado";
            emprestimo.MotivoRecusa = "Conta bancária inativa.";
        }
        else if (possuiEmprestimoAtivo)
        {
            emprestimo.Status = "Recusado";
            emprestimo.MotivoRecusa = "Cliente já possui um empréstimo ativo em aberto.";
        }
        else if (dto.ValorSolicitado > 50000m)
        {
            emprestimo.Status = "Recusado";
            emprestimo.MotivoRecusa = "Valor solicitado excede o limite máximo de R$ 50.000,00.";
        }
        else
        {
            // Aprovado: credita na conta, registra transação e gera parcelas
            emprestimo.Status = "Aprovado";

            conta.Saldo += dto.ValorSolicitado;
            conta.Transacoes.Add(new Transacao
            {
                Descricao = "Crédito de Empréstimo Aprovado",
                Tipo = "Deposito",
                Valor = dto.ValorSolicitado,
                DataHora = DateTime.UtcNow
            });

            decimal fatorJuros = 1 + ((dto.TaxaJurosMensal / 100m) * dto.QuantidadeParcelas);
            decimal valorTotalComJuros = dto.ValorSolicitado * fatorJuros;
            decimal valorParcela = Math.Round(valorTotalComJuros / dto.QuantidadeParcelas, 2);

            for (int i = 1; i <= dto.QuantidadeParcelas; i++)
            {
                emprestimo.Parcelas.Add(new Parcela
                {
                    Numero = i,
                    Valor = valorParcela,
                    DataVencimento = DateTime.UtcNow.AddMonths(i),
                    Status = "Pendente"
                });
            }

            await _contaRepo.AtualizarAsync(conta);
        }

        var criado = await _emprestimoRepo.CriarAsync(emprestimo);
        return Mapper(criado);
    }

    public async Task<EmprestimoResponseDto> GetPorIdAsync(int id)
    {
        var emp = await _emprestimoRepo.GetPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Empréstimo {id} não encontrado.");
        return Mapper(emp);
    }

    public async Task<List<EmprestimoResponseDto>> GetPorClienteIdAsync(int clienteId)
    {
        var lista = await _emprestimoRepo.GetPorClienteIdAsync(clienteId);
        return lista.Select(Mapper).ToList();
    }

    public async Task<ParcelaResponseDto> PagarParcelaAsync(int parcelaId)
    {
        var parcela = await _emprestimoRepo.GetParcelaPorIdAsync(parcelaId)
            ?? throw new KeyNotFoundException($"Parcela {parcelaId} não encontrada.");

        if (parcela.Status == "Paga")
            throw new InvalidOperationException("Esta parcela já foi paga.");

        var emprestimo = parcela.Emprestimo!;
        var conta = await _contaRepo.GetPorIdAsync(emprestimo.ContaId)
            ?? throw new KeyNotFoundException("Conta vinculada ao empréstimo não encontrada.");

        if (!conta.Ativa)
            throw new InvalidOperationException("Conta inativa.");

        if (conta.Saldo < parcela.Valor)
            throw new SaldoInsuficienteException("Saldo insuficiente na conta para pagar a parcela.");

        // Debita da conta e registra no extrato
        conta.Saldo -= parcela.Valor;
        conta.Transacoes.Add(new Transacao
        {
            Descricao = $"Pagamento Parcela {parcela.Numero}/{emprestimo.QuantidadeParcelas} - Empréstimo #{emprestimo.Id}",
            Tipo = "Saque",
            Valor = parcela.Valor,
            DataHora = DateTime.UtcNow
        });

        // Baixa a parcela
        parcela.Status = "Paga";
        parcela.DataPagamento = DateTime.UtcNow;

        // Se todas as parcelas foram pagas, quita o empréstimo
        if (emprestimo.Parcelas.All(p => p.Status == "Paga"))
        {
            emprestimo.Status = "Quitado";
        }

        await _contaRepo.AtualizarAsync(conta);
        await _emprestimoRepo.AtualizarAsync(emprestimo);

        return new ParcelaResponseDto
        {
            Id = parcela.Id,
            Numero = parcela.Numero,
            Valor = parcela.Valor,
            DataVencimento = parcela.DataVencimento,
            Status = parcela.Status,
            DataPagamento = parcela.DataPagamento.GetValueOrDefault()
        };
    }

    private static EmprestimoResponseDto Mapper(Emprestimo e)
    {
        return new EmprestimoResponseDto
        {
            Id = e.Id,
            ClienteId = e.ClienteId,
            ContaId = e.ContaId,
            ValorSolicitado = e.ValorSolicitado,
            TaxaJurosMensal = e.TaxaJurosMensal,
            QuantidadeParcelas = e.QuantidadeParcelas,
            Status = e.Status,
            MotivoRecusa = e.MotivoRecusa,
            DataSolicitacao = e.DataSolicitacao,
            Parcelas = e.Parcelas.Select(p => new ParcelaResponseDto
            {
                Id = p.Id,
                Numero = p.Numero,
                Valor = p.Valor,
                DataVencimento = p.DataVencimento,
                Status = p.Status,
                DataPagamento = p.DataPagamento.GetValueOrDefault()
            }).ToList()
        };
    }
}
