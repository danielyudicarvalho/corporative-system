using Application.ViewModel.Autenticacao.Perfil;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Autenticacao.GrupoAcesso
{
    public class GrupoAcessoAssociarPerfilViewModel
    {

        public int GrupoAcessoID { get; set; }

        public Domain.Logic.Entities.Autenticacao.GrupoAcesso GrupoAcesso { get; set; }

        [Required(ErrorMessage = "Informe o nome."), StringLength(100, ErrorMessage = "Nome deve possuir no máximo 100 caracteres!"), Display(Name = "Nome:")]
        public string Nome { get; set; }

        public IList<ResultadoConsultaPerfilViewModel> Perfis { get; set; } = new List<ResultadoConsultaPerfilViewModel>();

        public List<int> PerfisPermitidos { get; set; }
    }
}