namespace Application.ViewModel.Autenticacao.Perfil
{
    using Application.ViewModel.Base;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System.ComponentModel.DataAnnotations;

    public class PerfilViewModel : BaseViewModel
    {
        public int PerfilID { get; set; }

        [Required(ErrorMessage = "Informe o nome."), StringLength(60, ErrorMessage = "Nome deve possuir no máximo 60 caracteres!"), Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Grupo perfil:"), Required(ErrorMessage = "Informe o grupo perfil.")]
        public EGrupoPerfil GrupoPerfilID { get; set; }

        [Display(Name = "Peso:"), Required(ErrorMessage = "Informe o peso.")]
        public int? Peso { get; set; }

        [Display(Name = "Horário de acesso será somente o expediente do conselho?")]
        public bool ValidaHorarioAcesso { get; set; }

        [Display(Name = "Bloqueia o acesso caso o colaborador possua afastamento?")]
        public bool ValidaAfastamento { get; set; }
    }
}