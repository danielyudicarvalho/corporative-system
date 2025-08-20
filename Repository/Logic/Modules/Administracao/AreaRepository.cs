namespace Repository.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using IAdministracao;
    using System.Linq;

    public class AreaRepository : RepositorioGenerico<Area, AdministracaoContext>, IAreaRepository
    {
        public IQueryable<Area> ObterCamarasAtivas()
        {
            return ObterSomente(a => a.SituacaoValorID == ESituacaoArea.ATIVA && a.InstanciasJulgadoras.Any()).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasAtivas()
        {
            return ObterSomente(a => a.SituacaoValorID == ESituacaoArea.ATIVA).OrderBy(a => a.Descricao);
        }
    }
}