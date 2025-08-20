namespace Repository.Logic.Modules.IArt
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    using Domain.Logic.Entities.Art;

    public interface INumeroArtRaRepository : IBaseRepositorio<NumeroArtRa>
    {
        string GerarNumero(int codigoConfeaCrea, int usuarioID, int? exercicio = null);
    }
}
