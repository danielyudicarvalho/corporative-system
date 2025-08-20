namespace Domain.Logic.Interfaces.Repository.Modules.Diaria
{
    using Architecture;
    using Entities.Diaria.DeslocamentoTerrestre;

    public interface IDiariaDeslocamentoTerrestreRepository : IBaseRepositorio<DiariaDeslocamentoTerrestre>
    {
        bool ExisteDeslocamentoTerrestreAtivo(int municipioOrigemID, int municipioDestinoID, int diariaDeslocamentoTerrestreID);
        int? ObterDistanciaAtiva(int municipioOrigemID, int municipioDestinoID);
        DiariaDeslocamentoTerrestre ObterDeslocamentoTerrestreAtivo(int municipioOrigemID, int municipioDestinoID);
    }
}