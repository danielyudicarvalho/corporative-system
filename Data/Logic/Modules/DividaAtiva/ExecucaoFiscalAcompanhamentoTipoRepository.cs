namespace Data.Logic.Modules.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    public class ExecucaoFiscalAcompanhamentoTipoRepository : BaseRepositorio<ExecucaoFiscalAcompanhamentoTipo,ECreaContext>, IExecucaoFiscalAcompanhamentoTipoRepository
    {
        public IQueryable<ExecucaoFiscalAcompanhamentoTipo> ObterAtivosPorTipo(ETipoAcompanhamentoAcaoExecucaoFiscal tipo)
        {
            return ObterSomente(s =>
                                    s.SituacaoValorID == ESituacaoExecucaoFiscalAcompanhamento.ATIVO &&
                                            s.TipoAcompanhamentoValorID == tipo);
        }
    }
}
