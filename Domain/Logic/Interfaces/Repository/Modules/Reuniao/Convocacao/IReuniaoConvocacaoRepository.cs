namespace Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao
{
    using System;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Architecture;

    public interface IReuniaoConvocacaoRepository : IBaseRepositorio<ReuniaoConvocacao>
    {
        ReuniaoConvocacao ObterPorConvocadoID(Guid id);
    }
}
