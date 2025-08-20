namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using Architecture;
    using Entities.Art;

    public interface INumeroArtRaRepository : IBaseRepositorio<NumeroArtRa>
    {
        string GerarNumero(int usuarioID, int exercicio);
    }
}