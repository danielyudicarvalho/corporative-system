namespace Data.Logic.Modules.Anuidade.Cobranca
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using System.Collections.Generic;
    using System.Linq;

    public class AnuidadeCobrancaRepository : BaseRepositorio<AnuidadeCobranca, ECreaContext>, IAnuidadeCobrancaRepository
    {
        public List<int> ObterCobrancasAguardandoGeracaoDeProcesso()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO).Select(x => x.AnuidadeCobrancaID).ToList();
        }

        public IQueryable<AnuidadeCobranca> ObterCobrancasParaAtualizarAndamento()
        {
            return ObterSomente(x => !new[]
            {
                ESituacaoAnuidadeCobranca.ARQUIVADA,
                ESituacaoAnuidadeCobranca.CANCELADA,
                ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
                ESituacaoAnuidadeCobranca.ENCERRADA
            }.Contains(x.SituacaoValorID) || x.NovaAcaoValorID.HasValue).OrderBy(x => x.EmpresaSistema != null ? x.EmpresaSistema.Nome : x.ProfissionalSistema.Nome);
        }

        public IQueryable<AnuidadeCobranca> ObterTodasCobrancasComSituacaoEncaminharParaDividaAtiva()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA);
        }
    }
}