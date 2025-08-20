namespace Application.Logic.Art.ArtSubstituicao
{
    using Architecture;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Service.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art.ArtSubstituicao;
    using System.Collections.Generic;
    using ViewModel.Art.ArtSubstituicao;

    public class ArtSubstituicaoApplication : BaseApplication<ArtSubstituicao>, IArtSubstituicaoApplication
    {
        private readonly IArtSubstituicaoService _service;
        private readonly IArtMotivoIndeferimentoSubstituicaoRepository _artMotivoIndeferimentoSubstituicaoRepository;

        public ArtSubstituicaoApplication(IArtSubstituicaoService service, IArtMotivoIndeferimentoSubstituicaoRepository artMotivoIndeferimentoSubstituicaoRepository)
        {
            _service = service;
            _artMotivoIndeferimentoSubstituicaoRepository = artMotivoIndeferimentoSubstituicaoRepository;
        }

        public Art GerarAnaliseDeSubstituicao(Art artSubstituida, UsuarioLogado usuarioLogado)
        {
            return _service.GerarAnaliseDeSubstituicao(artSubstituida, usuarioLogado);
        }

        public AnaliseArtSubstituicaoViewModel DeferirOuIndeferirSubstituicao(AnaliseArtSubstituicaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = Mapper.Map<ArtSubstituicao>(viewModel);
            var analise = _service.DeferirOuIndeferirSubstituicao(Entidade, usuarioLogado);

            viewModel.EhValido = analise.EhValido;
            viewModel.AdicionarMensagens(analise.ObterMensagens());
            return viewModel;
        }

        public AnaliseArtSubstituicaoViewModel ObterParaAnalisar(int artSubstituicaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaAnalisar(artSubstituicaoID, usuarioLogado);

            var viewModel = Mapper.Map<AnaliseArtSubstituicaoViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            if (viewModel.EhValido) viewModel.Motivos = Mapper.Map<IEnumerable<ArtMotivoIndeferimentoSubstituicaoViewModel>>(_artMotivoIndeferimentoSubstituicaoRepository.ObterMotivosAtivos());

            return viewModel;
        }

        public ArtSubstituicaoViewModel ObterParaVisualizar(int artSubstituicaoID, UsuarioLogado usuarioLogado)
        {
            var retorno = _service.ObterParaVisualizar(artSubstituicaoID, usuarioLogado);

            var viewModel = Mapper.Map<ArtSubstituicaoViewModel>(retorno);
            viewModel.EhValido = retorno.EhValido;
            viewModel.AdicionarMensagens(retorno.ObterMensagens());
            return viewModel;
        }
    }
}