namespace Domain.Logic.Entities.Fiscalizacao.Denuncia
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro.PF;
    using System;
    using Autenticacao;
    using ConstantTypes;
    public class HistoricoDenunciaFiscalizacao : BaseEntity
    {

        public HistoricoDenunciaFiscalizacao() { }

        public HistoricoDenunciaFiscalizacao(ESituacaoDenuncia situacao,int usuarioID)
        {
            SituacaoValorID = situacao;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
        }

        public int HistoricoDenunciaFiscalizacaoID { get; set; }
        public int DenunciaFiscalizacaoID { get; set; }
        public int? FiscalPessoaID { get; set; }
        public ESituacaoDenuncia SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual DenunciaFiscalizacao DenunciaFiscalizacao { get; set; }
        public virtual PessoaFisica Fiscal { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public override bool EstadoValido()
        {
            if(SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação do histórico!");

            if(DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data do cadastro do histórico!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário do cadastro do histórico!");

            return EhValido;
        }
    }
}