namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.Noticia
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Noticia;
    using System.Collections.Generic;

    public interface INoticiaService : IBaseService<Noticia>
    {
        void CadastrarNoticia(Noticia noticia, string nomeBanco, UsuarioLogado usuarioLogado);
        void AtualizarNoticia(Noticia noticia, string nomeBanco, UsuarioLogado usuarioLogado);
        Noticia AtivarNoticia(int noticiaID, List<int> grupos, UsuarioLogado usuarioLogado);
        Noticia CancelarNoticia(int noticiaID, UsuarioLogado usuarioLogado);
        Noticia RegistrarLeitura(int noticiaID, UsuarioLogado usuarioLogado);
    }
}