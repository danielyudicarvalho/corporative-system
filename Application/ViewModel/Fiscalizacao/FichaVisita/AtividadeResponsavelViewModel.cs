namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Administracao;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AtividadeResponsavelViewModel : BaseViewModel
    {
        public int FichaVisitaID { get; set; }
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public int ResponsavelFichaVisitaID { get; set; }

        [Display(Name = "Tipo Responsável:")]
        public ETipoResponsavelFiscalizacao? TipoResponsavelFichaVisitaID { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Atividade:")]
        public int? AtividadeFiscalizadaID { get; set; }
        public List<SelectListItem> AtividadesFiscalizadas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo da Execução:")]
        public ETipoExecucao? TipoExecucaoValorID { get; set; }

        [Display(Name = "Fase da Execução:")]
        public int? FaseExecucaoFiscalizacaoID { get; set; }
        public List<FaseExecucaoFiscalizacao> FasesExecucao { get; set; } = new List<FaseExecucaoFiscalizacao>();

        [Display(Name = "Unidade Medida:")]
        public int? UnidadeMedidaAreaID { get; set; }
        public List<SelectListItem> UnidadesMedidas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Área:")]
        public decimal? Area { get; set; }

        [Display(Name = "Nº de Pavimentos:")]
        public int? NumeroPavimentos { get; set; }

        [Display(Name = "Câmara:"), Required(ErrorMessage = "Campo obrigatório!")]
        public List<int> AreaSelecionada { get; set; } = new List<int>();
        public List<AreaViewModel> Areas { get; set; } = new List<AreaViewModel>();

        [Display(Name = "Modalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EModalidadeCurso? ModalidadeValorID { get; set; }
    }
}