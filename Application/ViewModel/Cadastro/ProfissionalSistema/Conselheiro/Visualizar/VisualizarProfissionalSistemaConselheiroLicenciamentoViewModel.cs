namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Visualizar
{
    using System;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarProfissionalSistemaConselheiroLicenciamentoViewModel
    {
        public int ProfissionalSistemaConselheiroLicenciamentoID { get; set; }
        public int? ProfissionalSistemaConselheiroLicenciamentoPaiID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFinal { get; set; }
        public string Motivo { get; set; }
        public string Justificativa { get; set; }
        public DateTime? DataRetorno { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }
        
        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        public VisualizarProfissionalSistemaConselheiroLicenciamentoViewModel LicenciamentoPai { get; set; }
    }
}