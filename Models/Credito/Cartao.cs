namespace BancoAula.Api.Models.Credito;

    public class Cartao
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public string NomeImpresso { get; set; } = string.Empty;
        public decimal Limite { get; set; }
        public decimal LimiteDisponivel { get; set; }
        public string Status { get; set; } = "Ativo";
        public DateTime DataEmissao { get; set; }

        public int ContaId { get; set; }
        public Conta? Conta { get; set; }

         public List<CompraCartao> Compras { get; set; } = new();

    }



    