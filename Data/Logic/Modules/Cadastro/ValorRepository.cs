namespace Data.Logic.Modules.Cadastro
{
    using System.Linq;
    using Commons.Util;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    public class ValorRepository : BaseRepositorio<Valor,ECreaContext>, IValorRepository
    {
        public IQueryable<Valor> ObterPorTipo(ETipo tipo)
        {
            return ObterPorTipo(tipo.ToInt32());
        }

        public IQueryable<Valor> ObterPorTipo(int tipoID)
        {
            return ObterSomente(x => x.TipoID == tipoID);
        }
    }
}
