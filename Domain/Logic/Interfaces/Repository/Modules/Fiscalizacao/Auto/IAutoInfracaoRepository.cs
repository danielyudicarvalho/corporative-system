namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto
{
    using System;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Architecture;
    using System.Linq;

    public interface IAutoInfracaoRepository : IBaseRepositorio<AutoInfracao>
    {
        AutoInfracao ObterPorNumero(Guid numero);
        AutoInfracao ObterAutoPorTituloFinanceiro(int tituloID);
        IQueryable<AutoInfracao> ObterParaGerarProcesso();
        IQueryable<AutoInfracao> ObterAutosAguardandoAssinaturaPorFiscalID(int fiscalPessoaID);
    }
}
