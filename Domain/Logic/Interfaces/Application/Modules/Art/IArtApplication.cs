namespace Domain.Logic.Interfaces.Application.Modules.Art
{
    using Entities.Art;
    using Architecture;

    public interface IArtApplication : IBaseApplication<Art>
    {
        Art ObterPorNumeroEProfissionalID(string numero, int profissionalID);
        Art ObterPorNumeroECpfProfissional(string numero, string cpf);
        Art ObterPorNumero(string numero);
        Art Obter(int id);
    }
}