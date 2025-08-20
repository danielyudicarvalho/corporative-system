namespace Domain.Logic.Interfaces.Application.Modules.SistemaLegado.Art
{
    using Entities.Galera;
    using Architecture;

    public interface IArtSistemaLegadoApplication : IBaseApplication<ArtGaleraPoco>
    {
        ArtGaleraPoco ObterPorNumeroECpfProfissional(string numero, string cpf);
        ArtGaleraPoco ObterPorNumero(string numero);
    }
}