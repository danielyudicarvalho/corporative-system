using System.Collections.Generic;
using System.Linq;
using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa
{
    public interface IAnuidadeEmpresaParcelaRepository : IBaseRepositorio<AnuidadeEmpresaParcela>
    {
        IEnumerable<AnuidadeEmpresaParcela> ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas();
        IQueryable<AnuidadeEmpresaParcela> ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado();
    }
}