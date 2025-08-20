namespace Application.Interfaces.Modules.Diaria.AlcadaAprovacao
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes.Diaria;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using ViewModel.Diaria.AlcadaAprovacao.EditarInserir;
    using ViewModel.Diaria.AlcadaAprovacao.Visualizar;

    public interface IDiariaAlcadaAprovacaoApplication : IBaseApplication<DiariaAlcadaAprovacao>
    {
        EditarInserirDiariaAlcadaAprovacaoViewModel Inserir(EditarInserirDiariaAlcadaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        EditarInserirDiariaAlcadaAprovacaoViewModel ObterParaEditar(int diariaAlcadaAprovacaoID);
        EditarInserirDiariaAlcadaAprovacaoViewModel Editar(EditarInserirDiariaAlcadaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDiariaAlcadaAprovacaoViewModel ObterParaVisualizar(int diariaAlcadaAprovacaoID);
        VisualizarDiariaAlcadaAprovacaoViewModel Ativar(int diariaAlcadaAprovacaoID, UsuarioLogado usuarioLogado);
        VisualizarDiariaAlcadaAprovacaoViewModel Cancelar(int diariaAlcadaAprovacaoID, UsuarioLogado usuarioLogado);
        IList<SelectListItem> ObterAtivasPorTipoParcipacaoEPessoaID(ETipoParticipacao tipoParticipacao, int pessoaID);
    }
}