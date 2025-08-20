namespace Domain.Logic.Interfaces.Service.Modules.Cadastro
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    public interface IRestricaoService : IBaseService<Restricao>
    {
        Restricao Inserir(Restricao restricao, string nomeBanco, UsuarioLogado usuarioLogado);
        Restricao Editar(Restricao restricao, string nomeBanco, UsuarioLogado usuarioLogado);
        Restricao Finalizar(int  restricaoID, DateTime dataFinal, UsuarioLogado usuarioLogado);
        Restricao Cancelar(int restricaoID, UsuarioLogado usuarioLogado);
        Restricao ObterPorID(int restricaoID);
    }
}
