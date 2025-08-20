namespace Application.ViewModel.Atendimento.Certidao.PJ
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;

    public class ImprimirCertidaoPJViewModel : BaseViewModel
    {
        public int CertidaoPessoaJuridicaID { get; set; }
        public ETipoCertidaoPJ TipoCertidaoPJValorID { get; set; }
        public ESituacaoCertidaoPessoaJuridica SituacaoValorID { get; set; }
        public Guid Numero { get; set; }
    }
}