namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using System.Linq;

    public class PainelControleWbsRepository : BaseRepositorio<PainelControleWbs, ECreaContext>, IPainelControleWbsRepository
    {
        public IQueryable<PainelControleWbs> ObterAtivos()
        {
            return ObterSomente(a => a.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}