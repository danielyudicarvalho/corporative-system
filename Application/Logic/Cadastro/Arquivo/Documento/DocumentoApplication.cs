namespace Application.Logic.Cadastro.Arquivo.Documento
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Arquivo.Documento;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Arquivo.Documento;
    using ViewModel.Cadastro.Arquivo.Documento.Manutencao;
    using ViewModel.Processo.Administrativo.Manutencao.Documento;

    public class DocumentoApplication : BaseApplication<Documento>, IDocumentoApplication
    {
        private readonly IDocumentoService _service;
        private readonly IDocumentoRepository _repository;

        public DocumentoApplication(IDocumentoService service, IDocumentoRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public void Inserir(DocumentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<Documento>(viewModel), usuarioLogado);
        }

        public void Editar(DocumentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Editar(Mapper.Map<Documento>(viewModel), usuarioLogado);
        }

        public DocumentoViewModel ObterPendente(int documentoID)
        {
            return Mapper.Map<DocumentoViewModel>(_repository.ObterPendente(documentoID));
        }

        public DocumentoViewModel ObterPorID(int documentoID)
        {
            return Mapper.Map<DocumentoViewModel>(_repository.ObterPorID(documentoID));
        }

        public ConsultaDocumentoViewModel Cancelar(ConsultaDocumentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(viewModel.DocumentoID, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConsultaDocumentoViewModel Ativar(ConsultaDocumentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Ativar(viewModel.DocumentoID, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VincularServicoDocumentoViewModel ObterParaVincularServicos(int documentoID)
        {
            Entidade = _service.ObterParaVincularServicos(documentoID);

            var viewModel = Mapper.Map<VincularServicoDocumentoViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DocumentoViewModel VincularServico(DocumentoServicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.VincularServico(Mapper.Map<DocumentoServico>(viewModel), usuarioLogado);

            var documentoViewModel = Mapper.Map<DocumentoViewModel>(Entidade);
            documentoViewModel.EhValido = Entidade.EhValido;
            documentoViewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return documentoViewModel;
        }

        public DocumentoViewModel DesvincularServico(DocumentoServicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.DesvincularServico(Mapper.Map<DocumentoServico>(viewModel), usuarioLogado);

            var documentoViewModel = Mapper.Map<DocumentoViewModel>(Entidade);
            documentoViewModel.EhValido = Entidade.EhValido;
            documentoViewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return documentoViewModel;
        }

        public List<SelectListItem> ObterSelectListItemsAtivosPorServicoID(int servicoID)
        {
            return _repository.ObterAtivosQueNaoSaoAutomaticosPorServicoID(servicoID).ToList().Select(x => new SelectListItem { Text = x.Descricao, Value = x.DocumentoID.ToString() }).ToList();
        }

        public IEnumerable<Select2> ObterDocumentosAtivosSelect2Query(Select2Query param, int usuarioLogadoID)
        {
            var documentos = Enumerable.Empty<Select2>();
            if (usuarioLogadoID == 0 || string.IsNullOrWhiteSpace(param?.q.RemoveMascara())) return documentos;

            param.q = param.q.RemoveMascara();
            documentos = _repository.ObterAtivosPorDescricao(param.q).AsEnumerable().Select(a => new Select2(a.DocumentoID, a.Descricao));
            return documentos;
        }

        public DocumentoPorMetadadoViewModel ObterDocumentoPorMetadado(int documentoID)
        {
            Entidade = _repository.ObterPorID(documentoID);

            var viewModel = Mapper.Map<DocumentoPorMetadadoViewModel>(Entidade);
            return viewModel;
        }

        public void NovoDocumento(DocumentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<Documento>(viewModel), usuarioLogado);
        }

        public void ObterAtivoAutomaticoPorServicoIDTipoDocumento(int servicoID, ETipoDocumentoAutomatico tipoDocumentoAutomatico)
        {
            Entidade = _service.ObterAtivoAutomaticoPorServicoIDTipoDocumento(servicoID, tipoDocumentoAutomatico);
        }
    }
}