namespace Data.Logic.Modules.Fiscalizacao.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;
    using System.Linq;

    public class PenalidadeRepository : BaseRepositorio<Penalidade, ECreaContext>, IPenalidadeRepository
    {
        public IQueryable<Penalidade> ObterAtivas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}