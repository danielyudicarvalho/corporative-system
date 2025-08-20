namespace Repository.Logic.Modules.ICadastro.RenovacaoTerco
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Architecture;

    public interface ICalendarioRenovacaoTercoRepository : IBaseRepositorio<CalendarioRenovacaoTerco>
    {
        CalendarioRenovacaoTerco ObterCalendarioAtivoVigentePorTipo(ETipoRenovacaoTerco tipoOpcaoValorID);
    }
}