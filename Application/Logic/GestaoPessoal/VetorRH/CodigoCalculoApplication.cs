using System.Collections.Generic;
using System.Linq;
using Application.Architecture;
using Application.Interfaces.Modules.GestaoPessoal.VetorRH;
using Application.ViewModel.GestaoPessoal.VetorRH;
using AutoMapper;
using Domain.Logic.Entities.GestaoPessoal.VetorRH;
using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal.VetorRH;

namespace Application.Logic.GestaoPessoal.VetorRH
{
    public class CodigoCalculoApplication : BaseApplication<CodigoCalculo>, ICodigoCalculoApplication
    {
        private readonly ICodigoCalculoRepository repository;

        public CodigoCalculoApplication(ICodigoCalculoRepository repository)
        {
            this.repository = repository;
        }

        public List<int> ObterAnosPorCpf(string cpf)
        {
            var calculos = repository.ObterCodigoCalculo(cpf);
            if (calculos == null || !calculos.Any()) return null;

            Entidade = new CodigoCalculo();

            return  Entidade.ObterAnos(calculos.ToList());
        }

        public IEnumerable<CodigoCalculoViewModel> ObterPorCpfEAno(string cpf, int ano)
        {
            var calculos = repository.ObterCodigoCalculo(cpf);
            if (calculos == null || !calculos.Any()) return null;

            Entidade = new CodigoCalculo();

            return Mapper.Map<IEnumerable<CodigoCalculoViewModel>>(Entidade.ObterPorAno(calculos.ToList(),ano));
        }
    }
}
