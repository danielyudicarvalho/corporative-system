namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Correios
{
    using Architecture;
    using Entities.Cadastro.Correios;
    using System.Collections.Generic;
    using System.Linq;

    public interface IMotivoDevolucaoArRepository :IBaseRepositorio<MotivoDevolucaoAR>
    {
        IQueryable<MotivoDevolucaoAR> ObterVisiveis();
        List<MotivoDevolucaoAR> ObterMotivosUtilizadosEmAutoInfracao();
        List<MotivoDevolucaoAR> ObterMotivosUtilizadosEmProcessoAdmPostagem();
    }
}