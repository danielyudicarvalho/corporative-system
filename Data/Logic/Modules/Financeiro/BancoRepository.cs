namespace Data.Logic.Modules.Financeiro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using System.Collections.Generic;
    using System.Linq;

    public class BancoRepository : BaseRepositorio<Banco, ECreaContext>, IBancoRepository
    {
        public List<Banco> ObterBancosAtivosSelect2Query(Select2Query param)
        {
            return ObterSomente(b => b.SituacaoValorID == ESituacao.ATIVO && (b.Nome.ToLower().Contains(param.q.ToLower()) || b.Codigo.Contains(param.q))).ToList();
        }
    }
}