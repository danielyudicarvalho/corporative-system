namespace Application.Interfaces.Modules.Administracao.Servico
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Application.ViewModel.Administracao.Servico;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    public interface IServicoApplication : IBaseApplication<Domain.Logic.Entities.Administracao.Servico>
    {
        ServicoViewModel Inserir(ServicoViewModel viewModel, UsuarioLogado usuarioLogado);
        ServicoViewModel Editar(ServicoViewModel viewModel, UsuarioLogado usuarioLogado);
        ServicoViewModel Cancelar(int servicoID, UsuarioLogado usuarioLogado);
        ServicoViewModel ObterPorID(int servicoID);
        InserirServicoAprovadorViewModel ObterParaInformarAprovadorPorID(int servicoID);
        InserirServicoAprovadorViewModel InserirAprovador(InserirServicoAprovadorViewModel viewModel, UsuarioLogado usuarioLogado);
        InserirServicoAprovadorViewModel CancelarAprovador(int servicoID,int servicoAprovadorID, UsuarioLogado usuarioLogado);
        VisualizarServicoViewModel ObterParVisualizar(int servicoID);
        List<SelectListItem> ObterServicosNoProcessoAdministrativo();
        List<SelectListItem> ObterServicosNoDocumento();
        List<SelectListItem> ObterServicosUtilizadosNoGeDoc();
        IList<SelectListItem> ObterServicosUtilizadosNoGeDocPermitidoNaConsultaPublica();
        List<SelectListItem> ObterAreasDeServicosNoDocumento();
        List<SelectListItem> ObterServicosAtivosPFPJ();
        IEnumerable<Select2> ObterServicosAtivosPorDescricaoSelect2(Select2Query param);
        IEnumerable<Select2> ObterServicosAtivosPorAreaSelect2(Select2Query param, UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterServicosAtivosDeProcessoAdministrativoPorAreaSelect2(Select2Query param, UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterServicosAtivosPorAreaIDSelect2(int areaID, UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterServicosAtivosDeProcessoAdministrativoPorAreaSelect2(int areaID, UsuarioLogado usuarioLogado);
        List<SelectListItem> ObterServicosQueGeraramBoleto();
        List<SelectListItem> ObterServicosQueGeraramBoletoPorInteressado(int pessoaID);
        List<SelectListItem> ObterServicosAtivosPorAreaIDSelectList(int areaID);
        List<Select2> ObterServicosPorArea(int areaID, bool eHservicoExterno, int areaOrigemID, int usuarioID);
    }
}