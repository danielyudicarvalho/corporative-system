namespace Application.Interfaces.Modules.Processo.Atendimento.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using ViewModel.Administracao.Servico;
    using ViewModel.Processo.Atendimento.Manutencao;

    public interface IConsultaProcessoAtendimentoInteressadoApplication : IBasePaginacaoApplication<ConsultaProcessoAtendimentoViewModel>
    {
        IEnumerable<ServicoViewModel> ObterServicosUtilizados(UsuarioLogado usuarioLogado);
    }
}