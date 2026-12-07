using System.ComponentModel.DataAnnotations;

public class ContasDto
{
    [Required]
    public int Numero { get; set; }

    [Required]
    public string Tipo { get; set; } = "Corrente";

    public decimal Saldo { get; set; }

    public bool Ativa { get; set; } = true;

    [Required]
    public int ClienteId { get; set; }

    [Required]
    public int AgenciaId { get; set; }
}
