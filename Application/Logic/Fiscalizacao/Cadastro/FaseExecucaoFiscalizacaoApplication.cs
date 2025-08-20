using System.Collections.Generic;
using Application.Architecture;
using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
using Application.ViewModel.Fiscalizacao.Cadastro.Fase;
using AutoMapper;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;

namespace Application.Logic.Fiscalizacao.Cadastro
{
    public class FaseExecucaoFiscalizacaoApplication : BaseApplication<FaseExecucaoFiscalizacao>, IFaseExecucaoFiscalizacaoApplication
    {
        private readonly IFaseExecucaoFiscalizacaoRepository repository;

        public FaseExecucaoFiscalizacaoApplication(IFaseExecucaoFiscalizacaoRepository repository)
        {
            this.repository = repository;
        }

        public IEnumerable<FaseExecucaoFiscalizacaoViewModel> ObterAtivos()
        {
            return Mapper.Map<IEnumerable<FaseExecucaoFiscalizacaoViewModel>>(repository.ObterAtivos());
        }
    }
}
