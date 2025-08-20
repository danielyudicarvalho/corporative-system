using System;
using Domain.Architecture;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;

namespace Domain.Logic.Entities.DividaAtiva.Executiva
{
    using static System.DateTime;

    public class DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo : BaseEntity
    {
        public DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo() { }

        public DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo(DividaAtivaCertidao dividaAtivaCertidao, DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            Certidao = dividaAtivaCertidao;
            DividaAtivaCertidaoID = dividaAtivaCertidao.DividaAtivaCertidaoID;
            MemoriaCalculo = memoriaCalculo;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public int DividaAtivaCertidaoID { get; set; }
        public int DividaAtivaMemoriaCalculoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DividaAtivaCobrancaExecucaoFiscal ExecucaoFiscal { get; set; }
        public virtual DividaAtivaCertidao Certidao { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculo { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (DividaAtivaCertidaoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a CDA!");

            if (MemoriaCalculo == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Memória de Cálculo!");
            else if (!MemoriaCalculo.EstadoValido())
            {
                AdicionarMensagens(MemoriaCalculo.ObterMensagens());
                EhValido = false;
            }

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de cadastro!");

            return EhValido;
        }
    }
}