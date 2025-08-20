namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using MemoriaCalculo;
    using System;
    using TermoConfissao;
    using static System.DateTime;

    public class DividaAtivaCobrancaMemoriaCalculo : BaseEntity
    {
        public DividaAtivaCobrancaMemoriaCalculo() { }

        internal DividaAtivaCobrancaMemoriaCalculo(DividaAtivaAnuidade dividaAtivaAnuidade, DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
         
            Anuidade = dividaAtivaAnuidade;
            DividaAtivaAnuidadeID = dividaAtivaAnuidade?.DividaAtivaAnuidadeID;
            ConfigurarCadastro(memoriaCalculo, usuarioID);
        }

        internal DividaAtivaCobrancaMemoriaCalculo(DividaAtivaAI dividaAtivaAI, DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            AutoInfracao = dividaAtivaAI;
            DividaAtivaAIID = dividaAtivaAI?.DividaAtivaID;
            ConfigurarCadastro(memoriaCalculo, usuarioID);
        }

        internal DividaAtivaCobrancaMemoriaCalculo(DividaAtivaTCRescindido termoConfissaoRescindido, DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            TermoConfissaoRescindido = termoConfissaoRescindido;
            DividaAtivaTCRescindidoID = termoConfissaoRescindido.DividaAtivaID;
            ConfigurarCadastro(memoriaCalculo,usuarioID);
        }

        private void ConfigurarCadastro(DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            MemoriaCalculo = memoriaCalculo;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DividaAtivaCobrancaMemoriaCalculoID { get; set; }
        public int DividaAtivaCobrancaID { get; set; }
        public int DividaAtivaMemoriaCalculoID { get; set; }
        public int? DividaAtivaAnuidadeID { get; set; }
        public int? DividaAtivaAIID { get; set; }
        public int? DividaAtivaTCRescindidoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DividaAtivaCobranca Cobranca { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculo { get; set; }
        public virtual DividaAtivaAnuidade Anuidade { get; set; }
        public virtual DividaAtivaAI AutoInfracao { get; set; }
        public virtual DividaAtivaTCRescindido TermoConfissaoRescindido { get; set; }
        public virtual Usuario Usuario { get; set; }

        public DateTime ObterDataPrescricao()
        {
            if (AutoInfracao != null)
                return AutoInfracao.DataPrescricao;

            if (Anuidade != null)
                return Anuidade.DataPrescricao;

            return TermoConfissaoRescindido?.DataPrescricao ?? MinValue;
        }

        public DateTime ObterDataTermoInicial()
        {
            if (AutoInfracao != null)
                return AutoInfracao.DataTermoInicial;

            if (Anuidade != null)
                return Anuidade.DataTermoInicial;

            return TermoConfissaoRescindido?.DataTermoInicial ?? MinValue;
        }

        public override bool EstadoValido()
        {
            if (!DividaAtivaAIID.HasValue && !DividaAtivaAnuidadeID.HasValue && !DividaAtivaTCRescindidoID.HasValue)
                AdicionarQuebraDeRegra("Informe a Anuidade ou o Auto de Infração ou O Termo de Confissão Rescindido!");

            if (DividaAtivaAIID.HasValue && DividaAtivaAnuidadeID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido informar a Anuidade e o Auto de Infração na mesma Memória de cálculo!");

            if (MemoriaCalculo == null)
                AdicionarQuebraDeRegra("Informe a Memória de cálculo!");
            else if(!MemoriaCalculo.EstadoValido())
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