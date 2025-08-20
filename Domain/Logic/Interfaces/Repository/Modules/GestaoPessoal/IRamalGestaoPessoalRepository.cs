namespace Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal
{
    using Architecture;
    using Entities.Poco.GestaoPessoal;
    using System.Collections.Generic;

    public interface IRamalGestaoPessoalRepository : IBaseRepositorio<RamalGestaoPessoal>
    {
        List<RamalGestaoPessoal> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
    }
}