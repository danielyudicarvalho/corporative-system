namespace Application.Interfaces.Modules.Processo.AutoInfracao.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using ViewModel.Processo.AutoInfracao.Manutencao.Julgado;

    public interface IConsultaProcessoAutoInfracaoJulgadoApplication : IBasePaginacaoApplication<ConsultaProcessoAutoInfracaoJulgadoViewModel>
    {
        List<Select2> ObterTodosOsMotivosPorSituacaoNulidadeSelect2(int? processoInstanciaID);
    }
}