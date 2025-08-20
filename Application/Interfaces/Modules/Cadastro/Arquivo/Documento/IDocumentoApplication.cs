namespace Application.Interfaces.Modules.Cadastro.Arquivo.Documento
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Arquivo.Documento;
    using ViewModel.Cadastro.Arquivo.Documento.Manutencao;
    using ViewModel.Processo.Administrativo.Manutencao.Documento;

    public interface IDocumentoApplication : IBaseApplication<Documento>
    {
        void Inserir(DocumentoViewModel viewModel, UsuarioLogado usuarioLogado);
        void Editar(DocumentoViewModel viewModel, UsuarioLogado usuarioLogado);
        DocumentoViewModel ObterPendente(int documentoID);
        DocumentoViewModel ObterPorID(int documentoID);
        ConsultaDocumentoViewModel Cancelar(ConsultaDocumentoViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaDocumentoViewModel Ativar(ConsultaDocumentoViewModel viewModel, UsuarioLogado usuarioLogado);
        VincularServicoDocumentoViewModel ObterParaVincularServicos(int documentoID);
        DocumentoViewModel VincularServico(DocumentoServicoViewModel viewModel, UsuarioLogado usuarioLogado);
        DocumentoViewModel DesvincularServico(DocumentoServicoViewModel viewModel, UsuarioLogado usuarioLogado);
        List<SelectListItem> ObterSelectListItemsAtivosPorServicoID(int servicoID);
        IEnumerable<Select2> ObterDocumentosAtivosSelect2Query(Select2Query param, int usuarioLogadoID);
        DocumentoPorMetadadoViewModel ObterDocumentoPorMetadado(int documentoID);
        void ObterAtivoAutomaticoPorServicoIDTipoDocumento(int servicoID, ETipoDocumentoAutomatico tipoDocumentoAutomatico);
    }
}