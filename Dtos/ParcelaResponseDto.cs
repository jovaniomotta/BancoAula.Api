using System.ComponentModel.DataAnnotations;

public class ParcelaResponseDto
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public string Status { get; set; } = "";
    public DateTime DataPagamento { get; set; }
}