namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using System;

    public class PessoaLogEmailRepository : BaseRepositorio<PessoaLogEmail, ECreaContext>, IPessoaLogEmailRepository
    {
        public PessoaLogEmail ObterPorChave(string chave)
        {
            return Obter(x => x.Chave == new Guid(chave));
        }
    }
}