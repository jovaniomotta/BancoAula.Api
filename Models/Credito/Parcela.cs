namespace BancoAula.Api.Models.Credito;

public class Parcela
{
    public int Id { get; set; }
     public int EmprestimoId { get; set; }
    public Emprestimo? Emprestimo { get; set; }
    public int Numero { get; set; }

    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public string Status { get; set; } = "Pendente";
    public DateTime? DataPagamento { get; set; }

}