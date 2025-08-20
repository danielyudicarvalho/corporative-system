namespace Domain.Logic.Interfaces.Service.Modules.Anuidade
{
    using Architecture;
    using Entities.Anuidade.Poco;
    using Entities.Autenticacao;
    using Entities.Financeiro;

    public interface IRenegociacaoAnuidadeService : IBaseService<Titulo>
    {
        Titulo GerarRenegociacao(RenegociarAnuidadePoco renegociarAnuidadePoco, UsuarioLogado usuarioLogado);
        RenegociarAnuidadePoco MontarRenegociacao(int pessoaID, int exercicio, UsuarioLogado usuarioLogado);
        Titulo CancelarRenegociacao(int tituloID, UsuarioLogado usuarioLogado);
    }
}