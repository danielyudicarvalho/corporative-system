namespace Data.Logic.Modules.Reuniao.Pauta
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    public class ReuniaoPautaRepository : BaseRepositorio<ReuniaoPauta, ECreaContext>, IReuniaoPautaRepository
    {
        public bool ExisteAtivoPorAgendaReuniao(int agendaReuniaoID)
        {
            return Existe(x => x.AgendaReuniaoID == agendaReuniaoID && x.SituacaoValorID == ESituacaoReuniaoPauta.ATIVA);
        }
    }
}