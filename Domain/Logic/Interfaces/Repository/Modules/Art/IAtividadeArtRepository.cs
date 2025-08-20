namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using System.Linq;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art.Tos;
    using Architecture;
    public interface IAtividadeArtRepository : IBaseRepositorio<AtividadeArt>
    {
        IQueryable<AtividadeArt> ObterAtividadesArt();
        IQueryable<AtividadeArt> ObterAtividadesArtPorTipo(ETipoArt tipoArt);
        IQueryable<AtividadeArt> ObterAtividadesUtilizadasEmArt();
        IQueryable<AtividadeArt> ObterAtividadesArtPorProfissionalID(int profissionalID);
    }
}
