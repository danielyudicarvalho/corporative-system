namespace Data.Logic.Modules.Reuniao.Convocacao
{
    using System;
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao;
    public class ReuniaoConvocacaoRepository : BaseRepositorio<ReuniaoConvocacao,ECreaContext>, IReuniaoConvocacaoRepository
    {
        public ReuniaoConvocacao ObterPorConvocadoID(Guid id)
        {
            return Obter(x => x.Convocados.Any(c=>c.Id == id));
        }
    }
}
