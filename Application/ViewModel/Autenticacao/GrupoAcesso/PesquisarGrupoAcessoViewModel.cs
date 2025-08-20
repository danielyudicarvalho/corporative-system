using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Autenticacao.GrupoAcesso
{
    public class PesquisarGrupoAcessoViewModel : BaseViewModel
    {
        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisa? SituacaoID { get; set; }

        public IQueryable<Domain.Logic.Entities.Autenticacao.GrupoAcesso> GruposAcessos { get; set; } 
    }
}