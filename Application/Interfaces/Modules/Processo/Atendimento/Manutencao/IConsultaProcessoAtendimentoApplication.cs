namespace Application.Interfaces.Modules.Processo.Atendimento.Manutencao
{
    using Architecture;
    using System.Collections.Generic;
    using ViewModel.Administracao.Servico;
    using ViewModel.Processo.Atendimento.Manutencao;
    public interface IConsultaProcessoAtendimentoApplication : IBasePaginacaoApplication<ConsultaProcessoAtendimentoViewModel>
    {
        IEnumerable<ServicoViewModel> ObterServicosUtilizados();
    }
}