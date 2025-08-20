namespace Data.Logic.Modules.GestaoPessoal
{
    using Data.Architecture;
    using Data.Logic.Context;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    public class TipoAfastamentoColaboradorRepository : BaseRepositorio<TipoAfastamentoColaborador, ECreaContext>, ITipoAfastamentoColaboradorRepository
    {
        public IQueryable<TipoAfastamentoColaborador> ObterAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoTipoAfastamento.ATIVO);
        }
    }
}
