namespace Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class DistribuirProcessoAIEmLoteViewModel : BaseViewModel
    {
        [Display(Name = "Nível Instância:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ENivelInstanciaProcesso? NivelInstanciaValorID { get; set; }

        [Display(Name = "Instância Julgadora:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public IList<SelectListItem> InstanciasJulgadorasSelectList { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoProcessoAutoInfracaoDistribuicao? SituacaoProcessoAIValorID { get; set; }

        [Display(Name = "Conselheiro:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ConselheiroPessoaID { get; set; }
        public IList<SelectListItem> ConselheirosSelectList { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo Distribuição:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoDistribuicao? TipoDistribuicaoValorID { get; set; }

        [Display(Name = "Apenas os processos com instrução?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? ProcessosComInstrucao { get; set; }

        [Display(Name = "Analista Técnico:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? AnalistaTecnicoPessoaID { get; set; }
        public IList<SelectListItem> SelectListAnalistas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo Processo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EFiltroTipoProcessoAutoInfracaoDistribuirProcessoAIEmLote? TipoProcessoProcessoAIValorID { get; set; }
    }

    public enum EFiltroTipoProcessoAutoInfracaoDistribuirProcessoAIEmLote
    {
        Ambos = 0,
        Com_Defesa = ETipoProcessoAutoInfracao.Com_Defesa,
        Revel = ETipoProcessoAutoInfracao.Revel
    }
}