namespace Application.ViewModel.Autenticacao
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class GrupoAcessoViewModel
    {
        [Required(ErrorMessage = "Selecione um Grupo de Acesso."), Display(Name = "Grupo de Acesso:")]
        public int GrupoAcessoID { get; set; }

        [Required(ErrorMessage = "Selecione um Perfil."), Display(Name = "Perfil:")]
        public int PerfilID { get; set; }

        public List<Domain.Logic.Entities.Autenticacao.Perfil> Perfis { get; set; }
        public List<Domain.Logic.Entities.Autenticacao.GrupoAcesso> GrupoAcesos { get; set; }
    }
}