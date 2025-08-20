namespace Domain.Logic.Interfaces.Repository.Modules.Eleicao
{
    using ConstantTypes;
    using Architecture;
    using Domain.Logic.Entities.Eleicao;
    public interface ICalendarioEleitoralRepository : IBaseRepositorio<CalendarioEleitoral>
    {
        bool ExisteCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral tipoCalendario);
        CalendarioEleitoral ObterCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral tipoCalendario);
        CalendarioEleitoral ObterPorLocalDeVotacaoID(int localVotacaoID);
        bool ProfissionalDeveRealizarOpcaoDeLocalDevotacao(int profissionalPessoaID);
    }
}
