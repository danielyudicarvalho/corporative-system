using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Application.ViewModel.GestaoPessoal.VetorRH;
using Domain.Logic.Entities.GestaoPessoal.VetorRH;

namespace Application.Interfaces.Modules.GestaoPessoal.VetorRH
{
    public interface ICodigoCalculoApplication :IBaseApplication<CodigoCalculo>
    {
        List<int> ObterAnosPorCpf(string cpf);

        IEnumerable<CodigoCalculoViewModel> ObterPorCpfEAno(string cpf, int ano);

    }
}
