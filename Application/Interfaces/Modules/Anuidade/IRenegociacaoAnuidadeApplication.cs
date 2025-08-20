namespace Application.Interfaces.Modules.Anuidade
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using ViewModel.Anuidade;

    public interface IRenegociacaoAnuidadeApplication : IBaseApplication<Titulo>
    {
        void GerarRenegociacao(RenegociarAnuidadeViewModel renegociarAnuidadeViewModel, UsuarioLogado usuarioLogado);
        RenegociarAnuidadeViewModel MontarRenegociacao(int pessoaID, int exercicio, UsuarioLogado usuarioLogado);
        void CancelarRenegociacao(int tituloID, UsuarioLogado usuarioLogado);
    }
}