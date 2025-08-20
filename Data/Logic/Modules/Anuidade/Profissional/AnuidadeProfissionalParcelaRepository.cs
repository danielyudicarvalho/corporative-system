namespace Data.Logic.Modules.Anuidade.Profissional
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using static System.DateTime;

    public class AnuidadeProfissionalParcelaRepository : BaseRepositorio<AnuidadeProfissionalParcela, ECreaContext>, IAnuidadeProfissionalParcelaRepository
    {
        public IEnumerable<AnuidadeProfissionalParcela> ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas()
        {
            return ObterSomente(x => x.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente
                && (!x.DataPagamento.HasValue || x.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL)
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && x.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO).Take(500).OrderBy(app => app.NumeroParcela);
        }

        public IQueryable<AnuidadeProfissionalParcela> ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado()
        {
            return ObterSomente(x => new[] { ESituacaoBoleto.SUBSTITUÍDO, ESituacaoBoleto.CANCELADO }.Contains(x.Boleto.SituacaoValorID)
                && x.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente
                && !x.DataPagamento.HasValue
                && x.ValorPago == 0
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        }

        public IQueryable<AnuidadeProfissionalParcela> ObterParcelasQueDevemSerEnviadasAoConfea(int profissionalSistemaID, bool ignorarLog)
        {
            return ObterSomente(p => p.AnuidadeProfissional.ProfissionalSistemaID == profissionalSistemaID
                && p.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente
                && p.ValorPago > 0
                && (p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO || (p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.NossoNumero != null))
                && p.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && (!ignorarLog || !p.LogsTransmissaoConfea.Any(l => DbFunctions.TruncateTime(l.Data).Value == Today) || p.LogsTransmissaoConfea.Count < 5)).OrderByDescending(p => p.AnuidadeProfissionalID).ThenBy(p => p.NumeroParcela);
        }
    }
}