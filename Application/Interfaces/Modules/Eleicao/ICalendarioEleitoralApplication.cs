namespace Application.Interfaces.Modules.Eleicao
{
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Application.ViewModel.Eleicao.Calendario;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Eleicao;
    public interface ICalendarioEleitoralApplication : IBaseApplication<CalendarioEleitoral>
    {
        bool ExisteCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral tipoCalendario);
        CalendarioEleitoralViewModel ObterCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral tipoCalendario);
        bool ProfissionalDeveRealizarOpcaoDeLocalDevotacao(UsuarioLogado usuarioLogado);
    }
}
