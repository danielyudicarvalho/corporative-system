namespace Data.Logic.Modules.RecuperacaoCredito
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    public class RecuperacaoCreditoCalendarioRepository : BaseRepositorio<RecuperacaoCreditoCalendario,ECreaContext>, IRecuperacaoCreditoCalendarioRepository
    {
        public RecuperacaoCreditoCalendario ObterCalendarioVigente()
        {
            return ObterUltimo(x =>
                x.DataInicio <= DateTime.Today && x.DataFim >= DateTime.Today && x.SituacaoValorID == ESituacaoRecuperacaoCreditoCalendario.ATIVO);
        }

        public bool ExisteCalendarioVigente()
        {
            return Existe(x =>
                x.DataInicio <= DateTime.Today && x.DataFim >= DateTime.Today && x.SituacaoValorID == ESituacaoRecuperacaoCreditoCalendario.ATIVO);
        }
    }
}
