namespace Core.Logic.Fiscalizacao.Denuncia
{
    using System;
    using Autenticacao;
    using ConstantTypes;
    using Logic.Cadastro;

    public class HistoricoDenunciaFiscalizacao
    {
        public int HistoricoDenunciaFiscalizacaoID { get; set; }
        public int DenunciaFiscalizacaoID { get; set; }
        public int? FiscalPessoaID { get; set; }
        public ESituacaoDenuncia SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual DenunciaFiscalizacao DenunciaFiscalizacao { get; set; }
        public virtual PessoaFisica Fiscal { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
    }
}