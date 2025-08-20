namespace Data.Logic.Modules.Administracao
{
    using Data.Architecture;
    using Data.Logic.Context;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using System;
    using Domain.Logic.ConstantTypes;
    using System.Linq;

    public class ExpedienteRepository : BaseRepositorio<Expediente, ECreaContext>, IExpedienteRepository
    {
        public Expediente ObterValido()
        {
            return ObterUltimo(x=>x.SituacaoValorID == ESituacaoExpediente.ATIVO && (x.Data == DateTime.Today || x.Data == null));
        }

        public Expediente ObterValidoPorPerfil(int perfilID)
        {
           return  ObterUltimo(x => x.SituacaoValorID == ESituacaoExpediente.ATIVO 
           && (x.Data == DateTime.Today || x.PerfilID == perfilID || x.PerfilID == null && x.Data == null));
        }

        public IQueryable<Expediente> ObterValidos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoExpediente.ATIVO);
        }
    }
}
