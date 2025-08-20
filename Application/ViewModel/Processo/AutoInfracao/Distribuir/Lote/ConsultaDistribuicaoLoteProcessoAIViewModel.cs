namespace Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaDistribuicaoLoteProcessoAIViewModel : BaseViewModel
    {
        [Display(Name = "Nível Instância:")]
        public ENivelInstanciaProcesso? NivelInstanciaValorID { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public IList<SelectListItem> InstanciasJulgadorasSelectList { get; set; }

        [Display(Name = "Situação Processo AI:")]
        public ESituacaoProcessoAutoInfracaoDistribuicao? SituacaoProcessoAIValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProcessoAIDistribuicaoLote? SituacaoValorID { get; set; }

        [Display(Name = "Conselheiro:")]
        public int? ConselheiroPessoaID { get; set; }
        public IList<SelectListItem> ConselheirosSelectList { get; set; }

        [Display(Name = "Tipo Distribuição:")]
        public ETipoDistribuicao? TipoDistribuicaoValorID { get; set; }

        [Display(Name = "Tipo Processo AI:")]
        public ETipoProcessoAutoInfracao? TipoProcessoProcessoAIValorID { get; set; }

        public IList<ResultadoConsultaDistribuicaoLoteProcessoAIViewModel> Distribuicoes { get; set; } = new List<ResultadoConsultaDistribuicaoLoteProcessoAIViewModel>();
    }
}
