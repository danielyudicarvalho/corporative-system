namespace Application.Interfaces.Modules.GestaoDocumento
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using ViewModel.GestaoDocumento;
    using ViewModel.GestaoDocumento.Manutencao;

    public interface IConsultaProcedimentoOuManualApplication : IBasePaginacaoApplication<ConsultaGeDocViewModel>
    {
        List<ProcedimentoOuManualAcessoRapidoViewModel> ObterProcedimentosOuManuaisPorServicoParaExibicaoDeAjuda(int servicoID, UsuarioLogado usuarioLogado);
    }
}