namespace Domain.Logic.Interfaces.Service.Modules.Anuidade
{
    using Architecture;
    using Entities.Anuidade.Poco;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using System;

    public interface IRenegociacaoAnuidadeServiceTest : IBaseService<Titulo>
    {
        Titulo GerarRenegociacao(RenegociarAnuidadePoco renegociarAnuidadePoco, DateTime dataInicioOperacao, UsuarioLogado usuarioLogado);
        Titulo CancelarRenegociacao(int tituloID, UsuarioLogado usuarioLogado);
    }
}