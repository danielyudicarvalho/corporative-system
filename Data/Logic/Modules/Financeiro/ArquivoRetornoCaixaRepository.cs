namespace Data.Logic.Modules.Financeiro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    public class ArquivoRetornoCaixaRepository : BaseRepositorio<ArquivoRetornoCaixa, ECreaContext>, IArquivoRetornoCaixaRepository
    {
    }
}