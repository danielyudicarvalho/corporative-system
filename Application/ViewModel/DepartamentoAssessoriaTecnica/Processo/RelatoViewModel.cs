namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class RelatoViewModel
    {
        public int RelatoID { get; set; }
        public int? PessoaAreaID { get; set; }
        public int ServicoID { get; set; }
        public int AreaResponsavelProcessoID { get; set; }
        public int ProcessoID { get; set; }
        public int AreaID { get; set; }

        [Display(Name = "Relato:")]
        public string DescricaoRelato { get; set; }

        [Display(Name = "Voto:")]
        public string Voto { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoRelato? SituacaoRelatoValorID { get; set; }

        [Display(Name = "Aprovação Ad Referendum:")]
        public bool? AprovacaoAdReferendum { get; set; }


        [Display(Name = "Coordenador:")]
        public int? ProfissionalSistemaConselheiroRelatorID { get; set; }
        public List<SelectListItem> Coordenadores { get; set; } = new List<SelectListItem>();


        [Display(Name = "Atividade:"), Required(ErrorMessage = "Informe a Atividade!")]
        public int? AtividadeArtID { get; set; }
        public IEnumerable<SelectListItem> AtividadesArt { get; set; } = new List<SelectListItem>();

        [Display(Name = "Grupo:"), Required(ErrorMessage = "Informe o Grupo!")]
        public int? GrupoArtID { get; set; }
        public IEnumerable<SelectListItem> GruposArt { get; set; } = new List<SelectListItem>();

        [Display(Name = "Subgrupo:"), Required(ErrorMessage = "Informe o Subgrupo!")]
        public int? SubGrupoArtID { get; set; }
        public IEnumerable<SelectListItem> SubGruposArt { get; set; } = new List<SelectListItem>();

        [Display(Name = "Obra/Serviço:"), Required(ErrorMessage = "Informe a Obra / Serviço!")]
        public int? TipoObraServicoArtID { get; set; }
        public IEnumerable<SelectListItem> TiposObraServico { get; set; } = new List<SelectListItem>();

        [Display(Name = "Complemento: (obrigatório quando existir)"), Required(ErrorMessage = "Informe o Complemento!")]
        public int? TipoObraServicoComplementoArtID { get; set; }
        public IEnumerable<SelectListItem> Complementos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Informe o Motivo!")]
        public string Motivo { get; set; }

        public IEnumerable<RestricaoRelato> Restricoes { get; set; } = new List<RestricaoRelato>();
        public ProcessoViewModel Processo { get; set; }
        public PessoaArea PessoaArea { get; set; }
        public RelatoPessoaFisicaViewModel RelatoPessoaFisica { get; set; }
        public RelatoPessoaJuridicaViewModel RelatoPessoaJuridica { get; set; }
        public DiligenciaRelatoViewModel DiligenciaRelato { get; set; }
        public bool EhFuncionarioCrea { get; set; }
    }
}