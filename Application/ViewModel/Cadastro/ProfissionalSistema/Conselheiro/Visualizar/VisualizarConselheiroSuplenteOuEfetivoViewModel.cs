namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    public class VisualizarConselheiroSuplenteOuEfetivoViewModel : BaseViewModel
    {
        public bool PodeEncerrarOuLicenciarOuRenunciar { get; internal set; }
        public bool PodeProrrogarOuRetornarLicenciamento { get; internal set; }
        public int ProfissionalSistemaConselheiroID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public ESituacaoProfissionalSistemaConselheiro SituacaoValorID { get; set; }
        public string Motivo { get; set; }
        public string Justificativa { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public bool PodeSerCancelado { get; internal set; }

        [Display(Name = "CPF:")]
        public string CpfConselheiro { get; set; }

        [Display(Name = "Nome:")]
        public string NomeConselheiro { get; set; }
        public List<VisualizarProfissionalSistemaConselheiroLicenciamentoViewModel> Licenciamentos { get; set; } = new List<VisualizarProfissionalSistemaConselheiroLicenciamentoViewModel>();

    }
}