using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;

namespace Application.ViewModel.Autenticacao.Modulo
{
    public class PesquisaModuloViewModel :BaseViewModel
    {
        [Display(Name = "Nome:")]
        public string Descricao { get; set; }

        public IQueryable<Domain.Logic.Entities.Autenticacao.Modulo> Modulos { get; set; } 
    }
}