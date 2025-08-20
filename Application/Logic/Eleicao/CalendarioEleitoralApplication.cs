namespace Application.Logic.Eleicao
{
    using global::AutoMapper;
    using Architecture;
    using Application.Interfaces.Modules.Eleicao;
    using Application.ViewModel.Eleicao.Calendario;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Eleicao;
    using Domain.Logic.Interfaces.Repository.Modules.Eleicao;
    public class CalendarioEleitoralApplication : BaseApplication<CalendarioEleitoral>, ICalendarioEleitoralApplication
    {
        private readonly ICalendarioEleitoralRepository repository;

        public CalendarioEleitoralApplication(ICalendarioEleitoralRepository repository)
        {
            this.repository = repository;
        }
        public bool ExisteCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral tipoCalendario)
        {
            return repository.ExisteCalendarioAtivoVigentePorTipo(tipoCalendario);
        }
        public CalendarioEleitoralViewModel ObterCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral tipoCalendario)
        {
            var calendario = repository.ObterCalendarioAtivoVigentePorTipo(tipoCalendario);
            return Mapper.Map<CalendarioEleitoralViewModel>(calendario);
        }

        public bool ProfissionalDeveRealizarOpcaoDeLocalDevotacao(UsuarioLogado usuarioLogado)
        {
            return usuarioLogado.EhProfissionalSistema && repository.ProfissionalDeveRealizarOpcaoDeLocalDevotacao(usuarioLogado.PessoaID);
        }
    }
}
