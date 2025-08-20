using Application.Interfaces.Architecture;
using Application.ViewModel.Cadastro.Noticia;
using Domain.Logic.Entities.Autenticacao;

namespace Application.Interfaces.Modules.Cadastro.Noticia
{
    public interface INoticiaApplication : IBaseApplication<Domain.Logic.Entities.Cadastro.Noticia.Noticia>
    {
        void Inserir(NoticiaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);

        void Atualizar(NoticiaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);

        void Ativar(AtivarNoticiaViewModel viewModel, UsuarioLogado usuarioLogado);

        void Cancelar(int noticiaID, UsuarioLogado usuarioLogado);

        AtivarNoticiaViewModel ObterNoticiaParaAtivar(int id);

        NoticiaViewModel ObterERegistrarLeitura(int id, UsuarioLogado usuarioLogado);
    }
}
