using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

namespace Application.Logic.Processo.Administrativo
{
    using System.Collections.Generic;
    using Architecture;
    using Interfaces.Modules.Processo.Administrativo;
    using ViewModel.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::AutoMapper;

    public class TipoPublicacaoProcessoAdmApplication : BaseApplication<TipoPublicacaoProcessoAdm>, ITipoPublicacaoProcessoAdmApplication
    {
        private readonly ITipoPublicacaoProcessoAdmRepository _repository;

        public TipoPublicacaoProcessoAdmApplication(ITipoPublicacaoProcessoAdmRepository repository)
        {
            _repository = repository;
        }

        public List<TipoPublicacaoProcessoAdmViewModel> ObterAtivas()
        {
            return Mapper.Map<List<TipoPublicacaoProcessoAdmViewModel>>(_repository.ObterAtivas());
        }

        public List<TipoPublicacaoProcessoAdmViewModel> ObterAtivasQuePossuaVinculoComProcessoAtivo()
        {
            return Mapper.Map<List<TipoPublicacaoProcessoAdmViewModel>>(_repository.ObterAtivasQuePossuaVinculoComProcessoAtivo());
        }
    }
}