namespace Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca
{
    using Architecture;
    using Entities.Anuidade.Cobranca;
    using System.Collections.Generic;
    using System.Linq;

    public interface IAnuidadeCobrancaRepository : IBaseRepositorio<AnuidadeCobranca>
    {
        List<int> ObterCobrancasAguardandoGeracaoDeProcesso();
        IQueryable<AnuidadeCobranca> ObterCobrancasParaAtualizarAndamento();
        IQueryable<AnuidadeCobranca> ObterTodasCobrancasComSituacaoEncaminharParaDividaAtiva();
    }
}