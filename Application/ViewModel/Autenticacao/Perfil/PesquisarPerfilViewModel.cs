using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Autenticacao;

namespace Application.ViewModel.Autenticacao.Perfil
{
    public class PesquisarPerfilViewModel : BaseViewModel
    {        

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPerfil? SituacaoID { get; set; }

        [Display(Name = "Grupo:")]
        public EGrupoPerfil? GrupoPerfilID { get; set; }

        public IEnumerable<ResultadoConsultaPerfilViewModel> Perfils { get; set; } = new List<ResultadoConsultaPerfilViewModel>();
    }
}