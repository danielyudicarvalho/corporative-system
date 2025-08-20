namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarConselheiroViewModel : BaseViewModel
    {
        public int ProfissionalSistemaConselheiroID { get; set; }
        public int? ProfissionalSistemaConselheiroOrigemID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public bool PodeSerCancelado { get; internal set; }
        public bool PodeCadastrarSuplente { get; protected set; }
        public bool PodeEncerrarOuLicenciarOuRenunciar { get; internal set; }
        public bool PodeProrrogarOuRetornarLicenciamento { get; internal set; }

        [Display(Name = "CPF Conselheiro:")]
        public string CpfConselheiro { get; set; }

        [Display(Name = "Nome Conselheiro:")]
        public string NomeConselheiro { get; set; }

        [Display(Name = "Cargo:")]
        public string Cargo { get; set; }

        [Display(Name = "Câmara/Plenário:")]
        public string Area { get; set; }

        [Display(Name = "Modalidade:")]
        public EModalidadeCurso ModalidadeCursoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProfissionalSistemaConselheiro SituacaoValorID { get; set; }

        [Display(Name = "Motivo:")]
        public string Motivo { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoEmpresa TipoEmpresaValorID { get; set; }

        [Display(Name = "CNPJ:")]
        public string CNPJ { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Data Início Mandato:")]
        public DateTime DataInicioMandato { get; set; }

        [Display(Name = "Data Final Mandato:")]
        public DateTime? DataFinalMandato { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data Início Mandato:")]
        public DateTime DataInicioMandatoCalendarioRenovacaoTerco { get; set; }

        [Display(Name = "Data Final Mandato:")]
        public DateTime? DataFinalMandatoCalendarioRenovacaoTerco { get; set; }

        public List<VisualizarConselheiroSuplenteOuEfetivoViewModel> Suplentes { get; set; } = new List<VisualizarConselheiroSuplenteOuEfetivoViewModel>();
        public List<VisualizarProfissionalSistemaConselheiroLicenciamentoViewModel> Licenciamentos { get; set; } = new List<VisualizarProfissionalSistemaConselheiroLicenciamentoViewModel>();
    }
}