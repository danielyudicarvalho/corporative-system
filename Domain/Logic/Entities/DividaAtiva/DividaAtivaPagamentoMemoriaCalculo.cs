namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using Financeiro.Boleto;
    using MemoriaCalculo;
    using System;
    using static System.DateTime;

    public class DividaAtivaPagamentoMemoriaCalculo : BaseEntity
    {
        public DividaAtivaPagamentoMemoriaCalculo() { }

        public DividaAtivaPagamentoMemoriaCalculo(DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            MemoriaCalculo = memoriaCalculo;
            DividaAtivaMemoriaCalculoID = memoriaCalculo.DividaAtivaMemoriaCalculoID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DividaAtivaPagamentoMemoriaCalculoID { get; set; }
        public int DividaAtivaCobrancaPagamentoID { get; set; }
        public int? BoletoID { get; set; }
        public int DividaAtivaMemoriaCalculoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DividaAtivaCobrancaPagamento Pagamento { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculo { get; set; }
        public virtual Boleto Boleto { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (MemoriaCalculo == null)
                AdicionarQuebraDeRegra("Informe a Memória de cálculo!");
            else if (!MemoriaCalculo.EstadoValido())
            {
                AdicionarMensagens(MemoriaCalculo.ObterMensagens());
                EhValido = false;
            }

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            return EhValido;
        }
    }
}