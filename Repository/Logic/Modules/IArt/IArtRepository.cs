namespace Repository.Logic.Modules.IArt
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    using Domain.Logic.Entities.Art;
    public interface IArtRepository : IBaseRepositorio<Art>
    {
        Art ObterPorNumero(string numero);
        Art ObterArtPelaSubstituida(string numero, int profissionalID);
        Art ObterArtSubstituta(int artID);
        Art ObterUltimaArtSubstituta(int artID);
        Art ObterArtValida(int artID);
    }
}
