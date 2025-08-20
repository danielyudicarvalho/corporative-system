namespace Data.Logic.Modules.Diaria
{
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;

    public class DiariaAlcadaAprovacaoRepository : BaseRepositorio<DiariaAlcadaAprovacao, ECreaContext>, IDiariaAlcadaAprovacaoRepository
    {
        public bool ExisteAlcada(int areaID, ETipoParticipacao tipoParticipacao, int diariaAlcadaAprovacaoID)
        {
            return Existe(a => a.AreaID == areaID && a.TipoParticipacaoValorID == tipoParticipacao && a.DiariaAlcadaAprovacaoID != diariaAlcadaAprovacaoID);
        }

        public IQueryable<DiariaAlcadaAprovacao> ObterAtivasPorTipoParcipacaoEPessoaID(ETipoParticipacao tipoParticipacao, int pessoaID)
        {
            return ObterSomente(x =>
                x.SituacaoValorID == ESituacaoDiariaAlcadaAprovacao.ATIVA
                     && x.TipoParticipacaoValorID == tipoParticipacao
                        && x.Area.PessoasAreas.Any(pa => pa.PessoaID == pessoaID && pa.DataFinal == null));
        }
    }
}