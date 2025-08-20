namespace Application.ViewModel.GestaoDocumento.Passo.NivelAcesso
{
    using Base;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AdicionarNivelAcessoGeDocViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public string Perfil { get; set; }
        public int? PerfilID { get; set; }

        [Display(Name = "Grupo de Acesso:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EGrupoPerfil? GrupoPerfilValorID { get; set; }

        [Display(Name = "Perfis:")]
        public List<int> PerfisSelecionados { get; set; } = new List<int>();
        public List<SelectListItem> Perfis { get; set; } = new List<SelectListItem>();

        [Display(Name = "Todos os Perfis?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool TodosOsPerfis { get; set; }
    }
}