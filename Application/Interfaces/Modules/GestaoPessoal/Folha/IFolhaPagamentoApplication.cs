using Application.Interfaces.Architecture;
using Application.ViewModel.GestaoPessoal.Folha;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.GestaoPessoal;

namespace Application.Interfaces.Modules.GestaoPessoal.Folha
{
    public interface IFolhaPagamentoApplication : IBaseApplication<FolhaPagamento>
    {
        void Inserir(FolhaPagamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        void Editar(FolhaPagamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        void AlterarSituacao(int folhaPagamentoID, ESituacaoFolhaPagamento situacao, UsuarioLogado usuarioLogado);
    }
}