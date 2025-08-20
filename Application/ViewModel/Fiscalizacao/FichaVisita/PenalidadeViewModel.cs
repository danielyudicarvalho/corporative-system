namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;

    public class PenalidadeViewModel
    {
        public int PenalidadeID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; } // enum
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ETipoCriterioCobrancaAutoInfracaoPF? TipoCriterioCobrancaMinimoPessoaFisicaID { get; set; }
        public ETipoCriterioCobrancaAutoInfracaoPF? TipoCriterioCobrancaMaximoPessoaFisicaID { get; set; }

        public ETipoCriterioCobrancaAutoInfracaoPJ? TipoCriterioCobrancaMinimoPessoaJuridicaID { get; set; }
        public ETipoCriterioCobrancaAutoInfracaoPJ? TipoCriterioCobrancaMaximoPessoaJuridicaID { get; set; }
    }
}