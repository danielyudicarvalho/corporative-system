namespace Application.ViewModel.Processo.Administrativo.Visualizar
{
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;

    public class ConfirmarVisualizarProcessoAdministrativoViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Nível de Acesso:")]
        public ENivelAcessoProcessoAdministrativo NivelAcessoValorID { get; set; }

        [Required(ErrorMessage = "Informe a sua senha.")]
        [Display(Name = "Senha:")]
        [StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Senha { get; set; }

    }
}
