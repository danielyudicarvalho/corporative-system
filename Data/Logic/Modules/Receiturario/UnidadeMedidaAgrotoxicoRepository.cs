namespace Data.Logic.Modules.Receiturario
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    public class UnidadeMedidaAgrotoxicoRepository : BaseRepositorio<UnidadeMedidaAgrotoxico,ECreaContext>, IUnidadeMedidaAgrotoxicoRepository
    {
        public bool ExisteUnidadeMedidaDoseOuVolumeDeCalda(int codigoUnidadeMedidaIagroID)
        {
            return Existe(x =>
                !x.EhQuantidadeTotal && x.CodigoUnidadeMedidaIagroID == codigoUnidadeMedidaIagroID &&
                x.SituacaoValorID == ESituacao.ATIVO);
        }

        public bool ExisteUnidadeMedidaQuantidadeTotal(int codigoUnidadeMedidaIagroID)
        {
            return Existe(x =>
                x.EhQuantidadeTotal && x.CodigoUnidadeMedidaIagroID == codigoUnidadeMedidaIagroID &&
                x.SituacaoValorID == ESituacao.ATIVO);
        }

        public IQueryable<UnidadeMedidaAgrotoxico> ObterTodasAtivas()
        {
           return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && !x.EhQuantidadeTotal).OrderBy(x => x.Nome);
        }

        public IQueryable<UnidadeMedidaAgrotoxico> ObterTodasUnidadesQuantidadeTotal()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.EhQuantidadeTotal).OrderBy(x => x.Nome);
        }

        public IQueryable<UnidadeMedidaAgrotoxico> ObterUnidadesMedidadesPorProdutoID(int codigoProdutoIagroID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.ProdutosComerciais.Any(u => u.CodigoProdutoIagroID == codigoProdutoIagroID)).OrderBy(x => x.Nome);
        }
    }
}
