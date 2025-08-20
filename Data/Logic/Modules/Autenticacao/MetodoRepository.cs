using System.Linq;
using Domain.Logic.ConstantTypes;

namespace Data.Logic.Modules.Autenticacao
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    public class MetodoRepository : BaseRepositorio<Metodo, ECreaContext>, IMetodoRepository
    {
        public IQueryable<Metodo> ObterPorPerfilID(int perfilID)
        {
            return ObterSomente(x => x.SituacaoID == ESituacao.ATIVO && x.Perfils.Any(p => p.PerfilID == perfilID));
        }
    }
}