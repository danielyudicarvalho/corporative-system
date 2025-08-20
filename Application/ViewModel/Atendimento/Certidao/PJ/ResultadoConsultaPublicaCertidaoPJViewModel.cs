namespace Application.ViewModel.Atendimento.Certidao.PJ
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaPublicaCertidaoPJViewModel
    {
        public int CertidaoPessoaJuridicaID { get; set; }
        public string CertidaoPessoaJuridicaIDNumero { get; set; }
        public Guid Numero { get; set; }
        public string NumeroProtocolo { get; set; }
        public ETipoCertidaoPJ TipoCertidaoPJValorID { get; set; }
        public string Cnpj { get; set; }
        public string RazaoSocial { get; set; }
        public string ObjetoSocial { get; set; }
        public ESituacaoCertidaoPessoaJuridica SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public bool EstaValida =>  !DataValidade.HasValue || DataValidade >= DateTime.Today;

        public List<CertidaoPessoaJuridicaAtividadeEconomicaViewModel> AtividadesEconomicas { get; set; } = new List<CertidaoPessoaJuridicaAtividadeEconomicaViewModel>();
    }
}