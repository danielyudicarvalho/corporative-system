namespace Data.Logic.Modules.Cadastro.Correios
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro.Correios;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Correios;
    using System.Collections.Generic;
    using System.Linq;

    public class MotivoDevolucaoArRepository : BaseRepositorio<MotivoDevolucaoAR, ECreaContext>, IMotivoDevolucaoArRepository
    {
        public IQueryable<MotivoDevolucaoAR> ObterVisiveis()
        {
            return ObterSomente(x => x.Visivel);
        }

        public List<MotivoDevolucaoAR> ObterMotivosUtilizadosEmAutoInfracao()
        {
            return ObterSomente(x => x.Postagens.Any(p => p.AutoInfracaoID.HasValue)).GroupBy(m => m.MotivoDevolucaoARID).ToList().Select(m => m.First()).ToList();
        }

        public List<MotivoDevolucaoAR> ObterMotivosUtilizadosEmProcessoAdmPostagem()
        {
            return ObterSomente(x => x.Postagens.Any(p => p.ProcessoAdmPostagemID.HasValue)).GroupBy(m => m.MotivoDevolucaoARID).ToList().Select(m => m.First()).ToList();
        }
    }
}