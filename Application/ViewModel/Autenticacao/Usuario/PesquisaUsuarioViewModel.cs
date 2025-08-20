using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Autenticacao.Usuario
{
    public class PesquisaUsuarioViewModel : BaseViewModel
    {
        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisa? SituacaoID { get; set; }

        [StringLength(100, ErrorMessage = "O e-mail deve possuir no máximo 100 caracteres!")]
        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Display(Name = "Cpf:")]
        public string CpfCnpj { get; set; }

        public bool UsuarioLogadoPodeResetarSenha { get; set; }
        public IQueryable<Domain.Logic.Entities.Autenticacao.Usuario> Usuarios { get; set; }
    }
}