namespace Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional
{
    using Architecture;
    using Entities.Anuidade;
    using System.Collections.Generic;
    using System.Linq;

    public interface IAnuidadeProfissionalParcelaRepository : IBaseRepositorio<AnuidadeProfissionalParcela>
    {
        IEnumerable<AnuidadeProfissionalParcela> ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas();
        IQueryable<AnuidadeProfissionalParcela> ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado();
        IQueryable<AnuidadeProfissionalParcela> ObterParcelasQueDevemSerEnviadasAoConfea(int profissionalSistemaID, bool ignorarLog);
    }
}