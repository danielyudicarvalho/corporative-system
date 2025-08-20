namespace Data.Logic.Modules.Diaria
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;

    public class DiariaAutorizadorRepository : BaseRepositorio<DiariaAutorizador, ECreaContext>, IDiariaAutorizadorRepository
    {
        public DiariaAutorizador ObterUltimoAtivo()
        {
            return ObterUltimo(a => a.SituacaoValorID == ESituacaoDiariaAutorizador.ATIVO);
        }
    }
}