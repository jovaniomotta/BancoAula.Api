using System.ComponentModel.DataAnnotations;

public class TransferenciaDto
{
    [Required(ErrorMessage = "A conta de origem é obrigatória.")]
    public int ContaOrigemId { get; set; }

    [Required(ErrorMessage = "A conta de destino é obrigatória.")]
    public int ContaDestinoId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor da transferência deve ser maior que zero.")]
    public decimal Valor { get; set; }
}
