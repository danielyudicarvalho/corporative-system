namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using System.Linq;

    public class MotivoRepository : BaseRepositorio<Motivo, ECreaContext>, IMotivoRepository
    {
        public IQueryable<Motivo> ObterAtivosPorTipo(ETipoMotivo tipo)
        {
            return ObterSomente(x => x.TipoMotivoValorID == tipo && x.SituacaoValorID == ESituacaoMotivo.ATIVO).OrderBy(x => x.Descricao);
        }

        public IQueryable<Motivo> ObterPorTipoEValorID(ETipoMotivo tipo, int valorID)
        {
            return ObterSomente(x => x.TipoMotivoValorID == tipo && x.ValorID == valorID && x.SituacaoValorID == ESituacaoMotivo.ATIVO).OrderBy(x => x.Descricao);
        }
    }
}