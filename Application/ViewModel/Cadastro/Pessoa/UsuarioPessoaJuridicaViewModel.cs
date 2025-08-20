using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Domain.Logic.Entities.Cadastro.PJ;

namespace Application.ViewModel.Cadastro.Pessoa
{
    public class UsuarioPessoaJuridicaViewModel
    {
        public UsuarioPessoaJuridicaViewModel()
        {
            Usuarios = new List<int>();
            ListaUsuarios = new List<SelectListItem>();
        }

        [Display(Name = "Usuarios:"), Required(ErrorMessage = "Informe ao menos um usuário!")]
        public List<int> Usuarios { get; set; }
        public List<SelectListItem> ListaUsuarios { get; set; }

        public PessoaJuridica PessoaJuridica { get; set; }
        public int PessoaID { get; set; }
        public string ActionRetorno { get; set; }
    }
}
