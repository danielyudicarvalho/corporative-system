namespace Repository.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Repository.Logic.Modules.ICadastro.RenovacaoTerco;
    using static System.DateTime;

    public class CalendarioRenovacaoTercoRepository : RepositorioGenerico<CalendarioRenovacaoTerco, CadastroContext>, ICalendarioRenovacaoTercoRepository
    {
        public CalendarioRenovacaoTerco ObterCalendarioAtivoVigentePorTipo(ETipoRenovacaoTerco tipoOpcaoValorID)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoCalendarioRenovacaoTerco.ATIVO && x.DataInicio <= Today && x.DataFim >= Today && x.TipoOpcaoValorID == tipoOpcaoValorID);
        }
    }
}