namespace Application.Interfaces.Modules.Anuidade
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;

    public interface IAtualizarAnuidadeApplication : IBaseApplication<Titulo>
    {
        void AtualizarAnuidade(int tituloID, UsuarioLogado usuarioLogado);
    }
}