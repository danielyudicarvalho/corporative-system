namespace Domain.Logic.Interfaces.Repository.Modules.Receiturario
{
    using System.Linq;
    using Entities.Receituario;
    using Architecture;
    public interface IUnidadeMedidaAgrotoxicoRepository : IBaseRepositorio<UnidadeMedidaAgrotoxico>
    {
        bool ExisteUnidadeMedidaDoseOuVolumeDeCalda(int codigoUnidadeMedidaIagroID);
        bool ExisteUnidadeMedidaQuantidadeTotal(int codigoUnidadeMedidaIagroID);
        IQueryable<UnidadeMedidaAgrotoxico> ObterTodasAtivas();
        IQueryable<UnidadeMedidaAgrotoxico> ObterTodasUnidadesQuantidadeTotal();
        IQueryable<UnidadeMedidaAgrotoxico> ObterUnidadesMedidadesPorProdutoID(int codigoProdutoIagroID);
    }
}
