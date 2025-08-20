using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Domain.Logic.Entities.Autenticacao;

namespace Application.ViewModel.Anuidade
{
    public class AnuidadeAutomaticaViewModel
    {
        public UsuarioLogado UsuarioLogado { get; set; }

        [Display(Name = "Qual operação deseja realizar?")]
        public int? OperacaoID { get; set; }

        [Display(Name = "Exercício:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? Exercicio { get; set; }

        [Display(Name = "Profissional/Empresa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? PessoaID { get; set; }

        [Display(Name = "Quantidade de Anuidades:")]
        public int? QtdAnuidades { get; set; }

        public IEnumerable<SelectListItem> TipoAnuidade => new List<SelectListItem>()
        {
            new SelectListItem { Value = "1", Text = "Anuidade"},
            new SelectListItem { Value = "2", Text = "Arquivo txt das anuidade geradas"}
        };
    }
}
