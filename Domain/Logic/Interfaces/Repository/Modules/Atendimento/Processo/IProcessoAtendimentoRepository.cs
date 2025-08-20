namespace Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo
{
    using System.Linq;
    using Architecture;
    using Entities.Atendimento;
    using System.Collections.Generic;

    public interface IProcessoAtendimentoRepository : IBaseRepositorio<Processo>
    {
        List<Processo> ObterComSql(string sql);
        List<Processo> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
        IQueryable<Processo> ObterProcessosQueEstaoAguardandoAprovacao(int areaID);
        IQueryable<Processo> ObterPorNumeroProtocoloOuCpfCnpjOuNome(string protocoloNomeOuCpfCnpj);
    }
}