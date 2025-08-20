namespace Domain.Logic.Interfaces.Repository.Modules.Autenticacao
{
    using System;
    using Entities.Autenticacao;
    using Architecture;

    public interface IUsuarioWbsRepository : IBaseRepositorio<UsuarioWbs>
    {
        UsuarioWbs ObterPorChaveDeAcesso(Guid chaveAcesso);
        UsuarioWbs ObterPorPessoaID(int pessoaID);
    }
}