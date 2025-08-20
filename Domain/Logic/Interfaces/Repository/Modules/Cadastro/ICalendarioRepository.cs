namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using System;
    using System.Linq;
    using ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Calendario;
    using Architecture;
    public interface ICalendarioRepository : IBaseRepositorio<Calendario>
    {
        bool ExisteDiferenteDeCanceladoPorTipoEPeriodo(int calendarioID,ETipoCalendario tipo, DateTime dataInicio, DateTime dataFim);
        bool ExisteCalendarioAtivoPorPessoaID(ETipoCalendario tipo, int pessoaID);
        Calendario  ObterValidoParaAtualizacaoCadastralNaoRespondidoPorPessoaID(int perfilID, int pessoaID);
        Calendario ObterValidoPorTipoEPefilId(ETipoCalendario tipo, int perfilID);
        Calendario ObterValidoPorTipo(ETipoCalendario tipo);
        IQueryable<Calendario> ObterValidosPorTipos(ETipoCalendario[] tipos);
    }
}
