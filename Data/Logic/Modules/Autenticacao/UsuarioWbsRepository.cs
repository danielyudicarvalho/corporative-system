namespace Data.Logic.Modules.Autenticacao
{
    using System;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;

    public class UsuarioWbsRepository : BaseRepositorio<UsuarioWbs, ECreaContext>, IUsuarioWbsRepository
    {
        public UsuarioWbs ObterPorChaveDeAcesso(Guid chaveAcesso)
        {
            return ObterUltimo(x => x.ChaveAcesso == chaveAcesso);
        }

        public UsuarioWbs ObterPorPessoaID(int pessoaID)
        {
            return Obter(x => x.PessoaID == pessoaID);
        }
    }
}