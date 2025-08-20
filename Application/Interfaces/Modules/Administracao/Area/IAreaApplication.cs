namespace Application.Interfaces.Modules.Administracao.Area
{
    using Application.ViewModel.Administracao.Area.Visualizar;
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Administracao;
    using ViewModel.Administracao.Area;
    public interface IAreaApplication : IBaseApplication<Area>
    {
        VisualizarAreaViewModel ObterParaVisualizar(int id);
        VisualizarAreaViewModel InserirCargo(InserirAreaCargoViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarAreaViewModel CancelarCargo(int id,int cargoID, UsuarioLogado usuarioLogado);
        List<SelectListItem> ObterAreasOrigemNoProcessoAdministrativo();
        List<SelectListItem> ObterAreasAtuaisNoProcessoAdministrativo();
        List<SelectListItem> ObterAreasInteressadasNoProcessoAdministrativo();
        List<AreaViewModel> ObterAreasAtivasDiferenteDaAreaID(int areaID);
        List<SelectListItem> ObterAreasAtivasVinculadasAoUsuario(int pessoaID);
        List<SelectListItem> ObterAreasVinculadasAControleDePostagemNoProcessoAdm();
        List<SelectListItem> ObterAreasVinculadasARelatorioDePostagemNoProcessoAdm();
        List<SelectListItem> ObterAreasAtivasVinculadasAoUsuarioComAreaSelecionada(int pessoaID, int areaSelecionadaID);
        IEnumerable<Select2> ObterAreasAtivasSelect2Query(Select2Query param, int usuarioLogadoID);
        AreaViewModel ObterAreaPorID(int areaID);
        List<AreaViewModel> ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo();
        void Cancelar(int areaID, UsuarioLogado usuarioLogado);
        List<AreaViewModel> ObterAreasAtivas();
        List<SelectListItem> ObterAreasAtivasSelectList();
        EditarOuInserirAreaViewModel Inserir(EditarOuInserirAreaViewModel viewModel, UsuarioLogado usuarioLogado);
        EditarOuInserirAreaViewModel ObterParaEditar(int areaID); EditarOuInserirAreaViewModel Editar(EditarOuInserirAreaViewModel viewModel, UsuarioLogado usuarioLogado);
        List<AreaViewModel> ObterAreasPaiAtivas();
        List<AreaViewModel> ObterLotacoesColaboradores();
        IEnumerable<Select2> ObterAreasFilhasAtivasSelect2(int areaID, int usuarioLogadoID);
        List<SelectListItem> ObterAreasUtilizadasNoGeDoc();
        List<SelectListItem> ObterAreasFilhasAtivas(int areaID);
        List<SelectListItem> ObterAreaESuasFilhasAtivas(int areaID);
        List<SelectListItem> ObterAreasQuePossuamAlcadasDeAprovacoesSelectList();
        List<SelectListItem> ObterAreasQuePessoaNaoEstaVinculada(int pessoaID);
        List<SelectListItem> ObterAreasQueColaboradorNaoEstaVinculado(int colaboradorID);
        List<SelectListItem> ObterAreasOrigemTarefaPorDestino(Select2Query query);
        List<Select2> ObterAreasDestinoTarefa(Select2Query query);
        List<SelectListItem> ObterAreasFilhasQuePossuaTarefaDestino(int areaID);
        List<SelectListItem> ObterAreasFilhasQuePossuaTarefaOrigem(int areaID);
        List<Select2> ObterDestinosTarefaPorAreaID(int areaID);
        IList<SelectListItem> ObterAreasUtilizadosNoGeDocPermitidoNaConsultaPublica();
        List<Select2> ObterPorModalidadeCursoValorID(int modalidadeValorID);
        List<Select2> ObterPorFinalidadeReuniaoValorID(int finalidadeReuniaoValorID);
        IList<SelectListItem> ObterAreasQueEstaoVinculadasEstruturaBasica();
        IList<SelectListItem> ObterAtivasQuePossuamCargosDaEstruturaBasica();
    }
}