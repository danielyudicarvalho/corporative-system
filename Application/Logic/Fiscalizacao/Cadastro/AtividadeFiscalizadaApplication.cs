using System.Collections.Generic;
using Application.Architecture;
using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
using Application.ViewModel.Fiscalizacao.Cadastro.Atividade;
using AutoMapper;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;

namespace Application.Logic.Fiscalizacao.Cadastro
{
    public class AtividadeFiscalizadaApplication : BaseApplication<AtividadeFiscalizada>, IAtividadeFiscalizadaApplication
    {
        private readonly IAtividadeFiscalizadaRepository repository;

        public AtividadeFiscalizadaApplication(IAtividadeFiscalizadaRepository repository)
        {
            this.repository = repository;
        }
        public IEnumerable<AtividadeFiscalizadaViewModel> ObterAtivas()
        {
            return Mapper.Map<IEnumerable<AtividadeFiscalizadaViewModel>>(repository.ObterAtivas());
        }
    }
}
