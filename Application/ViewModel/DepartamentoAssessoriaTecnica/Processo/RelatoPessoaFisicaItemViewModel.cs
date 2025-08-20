namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using System.ComponentModel.DataAnnotations;

    public class RelatoPessoaFisicaItemViewModel
    {
        public RelatoPessoaFisicaItemViewModel()
        {
        }

        public int RelatoPessoaFisicaItemID { get; set; }
        public int RelatoPessoaFisicaID { get; set; }
        public string DescricaoTitulo { get; set; }
        public string NomeEmpresa { get; set; }
        public int? ProcessoPFExclusaoResponsabilidadeID { get; set; }

        [Display(Name = "Número ART:")]
        public string NumeroArt { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoRelatoPessoaFisicaItem? SituacaoValorID { get; set; }

        [Display(Name = "Atestados vinculados ao processo?")]
        public bool AtestadoVinculadoAoProcesso { get; set; }

        [Display(Name = "Motivo do Indeferimento:")]
        public EMotivoIndeferimentoItemRelato? MotivoIndeferimentoValorID { get; set; }

        [Display(Name = "Motivo do Cancelamento:")]
        public EMotivosCancelamentoART? MotivoCancelamentoValorID { get; set; }

        [Display(Name = "Atestado possui restrição?")]
        public bool AtestadoPossuiRestricao { get; set; }

        [Display(Name = "Restrição:")]
        public string Restricao { get; set; }

        [Display(Name = "Título:")]
        public int? TituloProfissionalID { get; set; }

        [Display(Name = "Empresa Sistema:")]
        public int? EmpresaSistemaID { get; set; }
    }
}