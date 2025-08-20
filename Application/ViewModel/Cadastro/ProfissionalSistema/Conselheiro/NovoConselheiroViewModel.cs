namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro
{
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class NovoConselheiroViewModel : BaseViewModel
    {
        public int? ProfissionalSistemaID { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        public EUF UFRegistroID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }
        public IEnumerable<ProfissionalTituloVisualizacaoViewModel> TitulosValidos { get; set; } = new List<ProfissionalTituloVisualizacaoViewModel>();

        [Display(Name = "Data Início efetivo do Mandato:"), Required(ErrorMessage = "Informe a Data de Início Efetivo do Mandato!")]
        public DateTime? DataInicioMandato { get; set; }

        [Display(Name = "Câmara:"), Required(ErrorMessage = "Informe a Câmara.")]
        public int AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Modalidade:"), Required(ErrorMessage = "Informe a Modalidade.")]
        public int? ModalidadeCursoValorID { get; set; }
        public List<SelectListItem> Modalidades { get; set; } = new List<SelectListItem>();

        [Display(Name = "Entidade de classe ou Instituição de ensino:"), Required(ErrorMessage = "Informe a Entidade de classe ou Instituição de ensino.")]
        public int? PessoaJuridicaID { get; set; }
        public List<SelectListItem> PessoasJuridicas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Período de mandato:"), Required(ErrorMessage = "Informe o Período de mandato.")]
        public int? CalendarioRenovacaoTercoID { get; set; }
        public IList<SelectListItem> Calendarios { get; set; } = new List<SelectListItem>();

        public void CarregarInformaceosDaTela(NovoConselheiroViewModel viewModel)
        {
            DataInicioMandato = viewModel.DataInicioMandato;
            AreaID = viewModel.AreaID;
            ModalidadeCursoValorID = viewModel.ModalidadeCursoValorID;
            PessoaJuridicaID = viewModel.PessoaJuridicaID;
            CalendarioRenovacaoTercoID = viewModel.CalendarioRenovacaoTercoID;
            EhValido = true;
        }
    }
}