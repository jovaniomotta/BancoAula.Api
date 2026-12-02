namespace BancoAula.Api.Models
{
    public static class TipoConta
    {
public const string Corrente = "Corrente";
        public const string Poupanca = "Poupança";
        public const string Salario = "Salário";

        public static readonly string[] TiposValidos = { Corrente, Poupanca, Salario };
    }
}