namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using System.Linq;

    public class CargoRepository : BaseRepositorio<Cargo, ECreaContext>, ICargoRepository
    {
        public IQueryable<Cargo> ObterTodosCargosAtivosPorPessoaID(int pessoaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoCargo.ATIVO && x.PessoasAreas.Any(a => a.PessoaID == pessoaID && a.DataFinal == null)).OrderBy(c => c.Nome);
        }

        public IQueryable<Cargo> ObterEnquadramentosColaboradores()
        {
            return ObterSomente(x => x.Enquadramentos.Any()).OrderBy(c => c.Nome);
        }

        public IQueryable<Cargo> ObterCargosAtivosPorArea(int areaID)
        {
            return ObterSomente(c => c.SituacaoValorID == ESituacaoCargo.ATIVO && c.Areas.Any(a => a.SituacaoValorID == ESituacaoCargo.ATIVO && a.AreaID == areaID && a.AreaCargoPaiID == null)).OrderBy(c => c.Nome);
        }

        public IQueryable<Cargo> ObterCargosAtivosQueNaoEstaoVinculadosArea(int areaID)
        {
            return ObterSomente(x =>
                x.SituacaoValorID == ESituacaoCargo.ATIVO &&
                !x.Areas.Any(a => a.SituacaoValorID == ESituacaoCargo.ATIVO && a.AreaID == areaID));
        }

        public IQueryable<Cargo> ObterTodosCargosAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoCargo.ATIVO).OrderBy(t=>t.Nome);
        }

        public IQueryable<Cargo> ObterAtivosPorNome(string nome)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoCargo.ATIVO && x.Nome.Contains(nome)).OrderBy(c => c.Nome);
        }
    }
}