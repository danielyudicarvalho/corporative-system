namespace Data.Logic.Modules.Diaria
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;

    public class DiariaDeslocamentoTerrestreRepository : BaseRepositorio<DiariaDeslocamentoTerrestre, ECreaContext>, IDiariaDeslocamentoTerrestreRepository
    {
        public bool ExisteDeslocamentoTerrestreAtivo(int municipioOrigemID, int municipioDestinoID, int diariaDeslocamentoTerrestreID)
        {
            return Existe(dt => dt.SituacaoValorID == ESituacaoDiariaDeslocamentoTerrestre.ATIVO
                && dt.MunicipioOrigemID == municipioOrigemID
                && dt.MunicipioDestinoID == municipioDestinoID
                && dt.DiariaDeslocamentoTerrestreID != diariaDeslocamentoTerrestreID);
        }

        public int? ObterDistanciaAtiva(int municipioOrigemID, int municipioDestinoID)
        {
            return ObterDeslocamentoTerrestreAtivo(municipioOrigemID, municipioDestinoID)?.Quilometro;
        }

        public DiariaDeslocamentoTerrestre ObterDeslocamentoTerrestreAtivo(int municipioOrigemID, int municipioDestinoID)
        {
            return ObterUltimo(dt => dt.SituacaoValorID == ESituacaoDiariaDeslocamentoTerrestre.ATIVO
                && dt.MunicipioOrigemID == municipioOrigemID
                && dt.MunicipioDestinoID == municipioDestinoID);
        }
    }
}