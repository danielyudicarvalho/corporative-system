namespace Application.Logic.Processo.Administrativo
{
    using System.Linq;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Documento.Assinatura;
    using Domain.Logic.ConstantTypes;
    using Application.ViewModel.Processo.Administrativo.Documento.Assinatura.Lote;
    using Application.ViewModel.Processo.Administrativo.Visualizar;

    public class ProcessoAdmDocumentoApplication : BaseApplication<ProcessoAdministrativo>, IProcessoAdmDocumentoApplication
    {
        private readonly IProcessoAdministrativoRepository _repository;
        private readonly IProcessoAdmDocumentoRepository _processoAdmDocumentoRepository;
        private readonly IDocumentoProcessoAdministrativoService _service;

        public ProcessoAdmDocumentoApplication(IProcessoAdministrativoRepository repository, IDocumentoProcessoAdministrativoService service, IProcessoAdmDocumentoRepository processoAdmDocumentoRepository)
        {
            _repository = repository;
            _service = service;
            _processoAdmDocumentoRepository = processoAdmDocumentoRepository;
        }

        public DocumentoAnexoProcessoAdmViewModel ObterParaAnexarDocumento(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            return Mapper.Map<DocumentoAnexoProcessoAdmViewModel>(_repository.ObterProcessoParaVisualizacao(processoAdministrativoID, usuarioLogado));
        }

        public AlterarOuIncluirDocumentoProcessoAdmViewModel ValidarParaIncluirOuEditarDocumento(int processoAdministrativoID, UsuarioLogado usuarioLogado, int? processoAdmDocumentoID)
        {
            var processoAdmDocumento = _service.ValidarParaIncluirOuEditarDocumento(processoAdministrativoID, usuarioLogado, processoAdmDocumentoID);

            var viewModel = Mapper.Map<AlterarOuIncluirDocumentoProcessoAdmViewModel>(processoAdmDocumento);
            viewModel.EhValido = processoAdmDocumento.EhValido;
            viewModel.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
            return viewModel;
        }

        public ProcessoAdmDocumentoViewModel ObterPorID(int processoAdmDocumentoID)
        {
            return Mapper.Map<ProcessoAdmDocumentoViewModel>(_processoAdmDocumentoRepository.ObterPorID(processoAdmDocumentoID));
        }

        public ProcessoAdmDocumentoViewModel ObterPorIDeCodigoVerificador(int processoAdmDocumentoID, string codigoVerificador)
        {
            return Mapper.Map<ProcessoAdmDocumentoViewModel>(_processoAdmDocumentoRepository.ObterPorIDeCodigoVerificador(processoAdmDocumentoID,codigoVerificador));
        }

        public ProcessoAdmDocumentoViewModel ObterPorIDeCodigoVerificador(int processoAdmDocumentoID, string codigoVerificador, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = _processoAdmDocumentoRepository.ObterPorIDeCodigoVerificador(processoAdmDocumentoID, codigoVerificador);

            var viewModel = Mapper.Map<ProcessoAdmDocumentoViewModel>(processoAdmDocumento);

            if (viewModel != null)
                viewModel.ConfigurarPermissoesVisualizar(processoAdmDocumento.Processo.PodeInteragirNoProcesso(usuarioLogado), processoAdmDocumento.Processo.PodeSolicitarCiencia(usuarioLogado));

            return viewModel;
            
        }

        public ProcessoAdmDocumentoViewModel ObterParaVisualizar(int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = _service.ObterParaVisualizar(processoAdmDocumentoID, usuarioLogado);

            var viewModel = Mapper.Map<ProcessoAdmDocumentoViewModel>(processoAdmDocumento);

            if (viewModel != null)
                viewModel.ConfigurarPermissoesVisualizar(processoAdmDocumento.Processo.PodeInteragirNoProcesso(usuarioLogado), processoAdmDocumento.Processo.PodeSolicitarCiencia(usuarioLogado));

            viewModel.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
            return viewModel;
        }

        public IEnumerable<Select2> ObterPorIDDocOuTituloSelect2Query(Select2Query param)
        {
            var select = Enumerable.Empty<Select2>();

            if(string.IsNullOrWhiteSpace(param?.q.RemoveMascara())) return select;

            return _processoAdmDocumentoRepository.ObterPorIDDocOuTitulo(param.q).Take(ELimite.CEM_POR_PAGINA.ToInt32()).ToList()
                .Select(p => new Select2(p.ProcessoAdmDocumentoID, p.ObterIdentificacaoParaVisualizacao()));
        }

        public void AnexarDocumento(DocumentoAnexoProcessoAdmViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AnexarDocumento(Mapper.Map<ProcessoAdmDocumento>(viewModel), nomeBanco, usuarioLogado);
        }

        public void AnexarDocumentoExistente(DocumentoAnexoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AnexarDocumentoExistente(Mapper.Map<ProcessoAdmDocumento>(viewModel), usuarioLogado);
        }

        public void ExcluirDocumento(int processoAdministrativoID, int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ExcluirDocumento(new ProcessoAdmDocumento { ProcessoAdministrativoID = processoAdministrativoID, ProcessoAdmDocumentoID = processoAdmDocumentoID }, usuarioLogado);
        }

        public void SolicitarAssinaturaDocumento(SolicitarAssinaturaProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SolicitarAssinaturaDocumento(viewModel.ProcessoAdministrativoID, viewModel.UsuarioIds, Mapper.Map<ProcessoAdmControleAssinatura>(viewModel), usuarioLogado);
        }

        public void CancelarSolicitacaoAssinatura(CancelarSolicitacaoAssinaturaDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarSolicitacaoAssinaturaDocumento(viewModel.ProcessoAdministrativoID, Mapper.Map<ProcessoAdmControleAssinatura>(viewModel), usuarioLogado);
        }

        public void AtribuirInformacaoParaAssinaturaDeDocumento(InformarTextoAssinaturaDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtribuirInformacaoParaAssinaturaDeDocumento(viewModel.ProcessoAdministrativoID, Mapper.Map<ProcessoAdmControleAssinatura>(viewModel), usuarioLogado);
        }

        public void AssinarDocumento(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado, string nomeBanco)
        {
            Entidade = _service.AssinarDocumento(Mapper.Map<List<ProcessoAdmControleAssinatura>>(viewModel.Solicitacoes), usuarioLogado, viewModel.CargoID, viewModel.Senha, nomeBanco);
        }

        public void BloquearDocumentoParaAssinatura(SolicitacaoPendenteDeAssinaturaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.BloquearDocumentoParaAssinatura(viewModel.ProcessoAdministrativoID, viewModel.ProcessoAdmDocumentoID, usuarioLogado);
        }

        public void DesbloquearDocumentoParaAssinatura(UsuarioLogado usuarioLogado)
        {
            _service.DesbloquearDocumentoParaAssinatura(usuarioLogado);
        }

        public SolicitarAssinaturaEmLoteProcessoAdmViewModel ObterParaSolicitarAssinaturaEmLote(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            var processoAdm = _service.ObterParaSolicitarAssinatura(processoAdministrativoID, usuarioLogado);
            var viewModel = Mapper.Map<SolicitarAssinaturaEmLoteProcessoAdmViewModel>(processoAdm);
            viewModel.AdicionarMensagens(viewModel.ObterMensagens());
            return viewModel;
        }

        public SolicitarAssinaturaEmLoteProcessoAdmViewModel ObterDocumentosAtivosPorVolumeParaSolicitarAssinaturaEmLote(int processoAdministrativoID, int processoAdmVolumeID, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = _service.ObterParaSolicitarAssinatura(processoAdministrativoID, usuarioLogado);

            var viewModel = Mapper.Map<SolicitarAssinaturaEmLoteProcessoAdmViewModel>(processoAdministrativo);
            viewModel.EhValido = processoAdministrativo.EhValido;
            viewModel.AdicionarMensagens(processoAdministrativo.ObterMensagens());
            if (viewModel.EhValido)
                viewModel.MenuDocumentosAtivos = Mapper.Map<List<VisualizarProcessoAdmDocumentoViewModel>>(processoAdministrativo.DocumentosValidosParaGerarPdfPorVolume(processoAdmVolumeID));

            return viewModel;
        }

        public SolicitarAssinaturaEmLoteProcessoAdmViewModel SolicitarAssinaturaEmLote(SolicitarAssinaturaEmLoteProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SolicitarAssinaturaEmLote(viewModel.ProcessoAdministrativoID, viewModel.UsuarioIds,
                viewModel.DocumentosSelecionados, viewModel.TipoAssinaturaValorID ?? 0, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public AlterarOuIncluirDocumentoProcessoAdmViewModel NovoDocumento(AlterarOuIncluirDocumentoProcessoAdmViewModel documento, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = _service.NovoDocumento(Mapper.Map<ProcessoAdmDocumento>(documento), usuarioLogado);

            documento.EhValido = processoAdmDocumento.EhValido;
            documento.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
            return documento;
        }

        public AlterarOuIncluirDocumentoProcessoAdmViewModel AlterarDocumento(AlterarOuIncluirDocumentoProcessoAdmViewModel documento, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = _service.AlterarDocumento(Mapper.Map<ProcessoAdmDocumento>(documento), usuarioLogado);

            documento.EhValido = processoAdmDocumento.EhValido;
            documento.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
            return documento;
        }

        public ProcessoAdmDocumentoViewModel FinalizarDocumento(ProcessoAdmDocumentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = _service.Finalizar(Mapper.Map<ProcessoAdmDocumento>(viewModel), usuarioLogado);

            viewModel.EhValido = processoAdmDocumento.EhValido;
            viewModel.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
            return viewModel;
        }

        
    }
}