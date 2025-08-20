namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class RetornarLicenciamentoConselheiroViewModel
    {
        public int ProfissionalSistemaConselheiroID { get; set; }

        [Display(Name = "Data Retorno:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataRetornoLicenciamento { get; set; }
    }
}