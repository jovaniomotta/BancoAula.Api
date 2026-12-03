using System.ComponentModel.DataAnnotations;


public record TransferenciaDto(int ContaOrigemId, int ContaDestinoId, decimal Valor);
public record TransacaoResponseDto(int Id, string Descricao, string Tipo, decimal Valor, DateTime DataHora);
