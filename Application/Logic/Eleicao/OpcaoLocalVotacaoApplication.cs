namespace Application.Logic.Eleicao
{
    using Domain.Logic.ConstantTypes;
    using global::AutoMapper;
    using Domain.Logic.Interfaces.Service.Modules.Eleicao;
    using Application.Interfaces.Modules.Eleicao;
    using Architecture;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Application.ViewModel.Eleicao;
    using Domain.Logic.Entities.Autenticacao;
    public class OpcaoLocalVotacaoApplication : BaseApplication<ProfissionalSistema>, IOpcaoLocalVotacaoApplication
    {
        private IRealizarOpcaoLocalVotacaoService service;
        private ICalendarioEleitoralApplication calendarioEleitoralApp;
        public OpcaoLocalVotacaoApplication(IRealizarOpcaoLocalVotacaoService service, ICalendarioEleitoralApplication calendarioEleitoralApp)
        {
            this.service = service;
            this.calendarioEleitoralApp = calendarioEleitoralApp;
        }

        public RealizarOpcaoLocalVotacaoViewModel RealizarOpcao(RealizarOpcaoLocalVotacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
           Entidade = service.RealizarOpcao(viewModel.LocalVotacaoID ?? 0, usuarioLogado);
           viewModel.EhValido = Entidade.EhValido;
           viewModel.AdicionarMensagens(Entidade.ObterMensagens());
           return viewModel;
        }
        public RealizarOpcaoLocalVotacaoViewModel ObterProfissionalParaRealizarOpcao(UsuarioLogado usuarioLogado)
        {
            Entidade = service.ObterProfissionalParaRealizarOpcao(usuarioLogado);
            var viewModel = Mapper.Map<RealizarOpcaoLocalVotacaoViewModel>(Entidade);
            if (Entidade.EhValido)
            {
                viewModel.ConfigurarCalendario(calendarioEleitoralApp.ObterCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral.OPÇÃO_DO_LOCAL_DE_VOTAÇÃO));
                viewModel.UltimaOpcao = Mapper.Map<OpcaoLocalVotacaoViewModel>(Entidade.ObterUltimaOpcaoValidaPorCalendarioEleitoralID(viewModel.Calendario?.CalendarioEleitoralID ?? 0));
            }
            else
            {
                viewModel.EhValido = Entidade.EhValido;
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            }
            return viewModel;
        }

    }
}
