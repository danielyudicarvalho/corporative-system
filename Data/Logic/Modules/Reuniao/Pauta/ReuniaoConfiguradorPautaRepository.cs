namespace Data.Logic.Modules.Reuniao.Pauta
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    using System.Linq;

    public class ReuniaoConfiguradorPautaRepository : BaseRepositorio<ReuniaoConfiguradorPauta, ECreaContext>, IReuniaoConfiguradorPautaRepository
    {
        public bool ExisteSequenciaParaConfiguradorDePautaAtivo(int reuniaoConfiguradorPautaID, EFinalidadeReuniao finalidadeValorID, int sequencia)
        {
            return Existe(x => x.SituacaoValorID == ESituacaoReuniaoConfiguradorPauta.ATIVO && x.Sequencia == sequencia && x.FinalidadeValorID == finalidadeValorID && x.ReuniaoConfiguradorPautaID != reuniaoConfiguradorPautaID && !x.ReuniaoConfiguradorPautaPaiID.HasValue);
        }

        public bool ExisteSequenciaParaConfiguradorDePautaFilhoAtivo(int reuniaoConfiguradorPautaID, int reuniaoConfiguradorPautaPaiID, EFinalidadeReuniao finalidadeValorID, int sequencia)
        {
            return Existe(x => x.SituacaoValorID == ESituacaoReuniaoConfiguradorPauta.ATIVO && x.Sequencia == sequencia && x.ReuniaoConfiguradorPautaPaiID == reuniaoConfiguradorPautaPaiID && x.FinalidadeValorID == finalidadeValorID && x.ReuniaoConfiguradorPautaID != reuniaoConfiguradorPautaID);
        }

        public IQueryable<ReuniaoConfiguradorPauta> ObterPaisAtivosPorFinalidade(EFinalidadeReuniao finalidadeValorID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoReuniaoConfiguradorPauta.ATIVO && !x.ReuniaoConfiguradorPautaPaiID.HasValue && x.FinalidadeValorID == finalidadeValorID);
        }

        public int? ObterMaiorSequenciaPorFinalidade(EFinalidadeReuniao finalidadeValorID, int? reuniaoConfiguradorPautaPaiID)
        {
            var consulta = ObterSomente(x => x.SituacaoValorID == ESituacaoReuniaoConfiguradorPauta.ATIVO && x.FinalidadeValorID == finalidadeValorID);
            consulta = reuniaoConfiguradorPautaPaiID.HasValue ? consulta.Where(x => x.ReuniaoConfiguradorPautaPaiID == reuniaoConfiguradorPautaPaiID) : consulta.Where(x => !x.ReuniaoConfiguradorPautaPaiID.HasValue);

            var maiorSequencia = consulta.Select(x => x.Sequencia).DefaultIfEmpty(0).Max();
            return maiorSequencia <= 0 ? (int?)null : maiorSequencia;
        }
    }
}