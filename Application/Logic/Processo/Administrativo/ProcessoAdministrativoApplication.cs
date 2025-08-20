namespace Application.Logic.Processo.Administrativo
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Administracao;
    using ViewModel.Autenticacao.Usuario;
    using ViewModel.Processo.Administrativo;
    using ViewModel.Processo.Administrativo.Classificacao;
    using ViewModel.Processo.Administrativo.NivelAcesso;
    using ViewModel.Processo.Administrativo.NovoAlterar;
    using ViewModel.Processo.Administrativo.Visualizar;

    public class ProcessoAdministrativoApplication : BaseApplication<ProcessoAdministrativo>, IProcessoAdministrativoApplication
    {
        private readonly INovoProcessoAdministrativoService _novoProcessoAdmService;
        private readonly ITramitarProcessoAdministrativoService _tramitarProcessoAdmService;
        private readonly IProcessoAdministrativoRepository _repository;
        private readonly IMonitorarProcessoAdministrativoService _monitorarProcessoAdmService;
        private readonly IReceberProcessoAdministrativoService _receberProcessoAdmService;
        private readonly IAtribuirProcessoAdministrativoService _atribuirProcessoAdmService;
        private readonly IAlterarProcessoAdministrativoService _alterarProcessoAdmService;
        private readonly IAndamentoProcessoAdministrativoService _andamentoProcessoAdmService;
        private readonly ICredencialAcessoProcessoAdministrativoService _credencialAcessoProcessoAdmService;
        private readonly IImpedimentoProcessoAdministrativoService _impedimentoProcessoAdministrativoService;
        private readonly IArquivarDesarquivarProcessoAdministrativoService _arquivarDesarquivarProcessoAdministrativoService;
        private readonly IAnexoProcessoAdministrativoService _anexarProcessoAdministrativoService;
        private readonly IRelacionarProcessoAdministrativoService _relacionarProcessoAdministrativoService;
        private readonly IAssociarProcessoTipoPublicacaoService _associarProcessoTipoPublicacaoService;
        private readonly IClassificarProcessoAdministrativoService _classificarProcessoAdministrativoService;
        private readonly IVolumeProcessoAdministrativoService volumeProcessoAdmService;


        public ProcessoAdministrativoApplication(INovoProcessoAdministrativoService novoProcessoAdmService, ITramitarProcessoAdministrativoService tramitarProcessoAdmService,
            IProcessoAdministrativoRepository repository, IMonitorarProcessoAdministrativoService monitorarProcessoAdmService, IReceberProcessoAdministrativoService receberProcessoAdmService,
            IAtribuirProcessoAdministrativoService atribuirProcessoAdmService, IAlterarProcessoAdministrativoService alterarProcessoAdmService, IAndamentoProcessoAdministrativoService andamentoProcessoAdmService,
            ICredencialAcessoProcessoAdministrativoService credencialAcessoProcessoAdmService, IImpedimentoProcessoAdministrativoService impedimentoProcessoAdministrativoService,
            IArquivarDesarquivarProcessoAdministrativoService arquivarDesarquivarProcessoAdministrativoService, IAnexoProcessoAdministrativoService anexarProcessoAdministrativoService, IRelacionarProcessoAdministrativoService relacionarProcessoAdministrativoService,
            IAssociarProcessoTipoPublicacaoService associarProcessoTipoPublicacaoService, IClassificarProcessoAdministrativoService classificarProcessoAdministrativoService, IVolumeProcessoAdministrativoService volumeProcessoAdmService)
        {
            _novoProcessoAdmService = novoProcessoAdmService;
            _tramitarProcessoAdmService = tramitarProcessoAdmService;
            _repository = repository;
            _monitorarProcessoAdmService = monitorarProcessoAdmService;
            _receberProcessoAdmService = receberProcessoAdmService;
            _atribuirProcessoAdmService = atribuirProcessoAdmService;
            _alterarProcessoAdmService = alterarProcessoAdmService;
            _andamentoProcessoAdmService = andamentoProcessoAdmService;
            _credencialAcessoProcessoAdmService = credencialAcessoProcessoAdmService;
            _impedimentoProcessoAdministrativoService = impedimentoProcessoAdministrativoService;
            _arquivarDesarquivarProcessoAdministrativoService = arquivarDesarquivarProcessoAdministrativoService;
            _anexarProcessoAdministrativoService = anexarProcessoAdministrativoService;
            _relacionarProcessoAdministrativoService = relacionarProcessoAdministrativoService;
            _associarProcessoTipoPublicacaoService = associarProcessoTipoPublicacaoService;
            _classificarProcessoAdministrativoService = classificarProcessoAdministrativoService;
            this.volumeProcessoAdmService = volumeProcessoAdmService;
        }

        public VisualizarProcessoAdministrativoViewModel ObterProcessoParaVisualizacao(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado == null) return null;

            return Mapper.Map<VisualizarProcessoAdministrativoViewModel>(_repository.ObterProcessoParaVisualizacao(processoAdministrativoID, usuarioLogado));
        }

        public VisualizarProcessoAdministrativoViewModel ObterProcessoParaVisualizacaoPorGuid(Guid id, UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado == null) return null;

            return Mapper.Map<VisualizarProcessoAdministrativoViewModel>(_repository.ObterProcessoParaVisualizacaoPorGuid(id, usuarioLogado));
        }

        public MenuDocumentoVisualizarProcessoAdmViewModel ObterDocumentosAtivosPaginado(MenuDocumentoVisualizarProcessoAdmViewModel viewModel)
        {
            Entidade = _repository.ObterPorGuid(viewModel.Id);

            if (Entidade == null) return viewModel;

            var quantidadePorPagina = ELimite.CINQUENTA_POR_PAGINA.ToInt32();

            viewModel.QtdItens = Entidade.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Count();
            viewModel.QtdPaginas = viewModel.QtdItens > quantidadePorPagina ? viewModel.QtdItens / quantidadePorPagina : 0;

            if (viewModel.QtdItens % quantidadePorPagina > 0) viewModel.QtdPaginas++;

            if (viewModel.QtdItens <= 0 || viewModel.QtdPaginas == 1 && viewModel.PaginaAtual > 0) return viewModel;

            viewModel.InicioPesquisa = viewModel.PaginaAtual > 0 ? (viewModel.PaginaAtual - 1) * quantidadePorPagina : 0;
            viewModel.MenuDocumentosAtivos = Mapper.Map<List<VisualizarProcessoAdmDocumentoViewModel>>(Entidade.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).OrderBy(x=>x.DataCadastro).Skip(viewModel.InicioPesquisa).Take(quantidadePorPagina));
            return viewModel;
        }

        public MenuDocumentoVisualizarProcessoAdmViewModel ObterDocumentosAtivosPorVolume(MenuDocumentoVisualizarProcessoAdmViewModel viewModel)
        {
            Entidade = _repository.ObterPorGuid(viewModel.Id);

            if (Entidade == null || !Entidade.Volumes.Any()) return viewModel;

            if (viewModel.PaginaAtual == 0)
                viewModel.PaginaAtual = Entidade.Volumes.Max(x => x.ProcessoAdmVolumeID);

            viewModel.MenuDocumentosAtivos = Mapper.Map<List<VisualizarProcessoAdmDocumentoViewModel>>(Entidade.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Where(x => x.ProcessoAdmVolumeID == viewModel.PaginaAtual));
            return viewModel;
        }

        public NovoAlterarProcessoAdministrativoViewModel Novo(NovoAlterarProcessoAdministrativoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _novoProcessoAdmService.Novo(Mapper.Map<ProcessoAdministrativo>(viewModel), usuarioLogado);

            viewModel.ProcessoAdministrativoID = Entidade.ProcessoAdministrativoID;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public void Tramitar(TramitarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _tramitarProcessoAdmService.Tramitar(Mapper.Map<ProcessoAdmTramitar>(viewModel), usuarioLogado);
        }

        public VisualizarProcessoAdministrativoViewModel InserirMonitor(NovoProcessoAdmMonitorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _monitorarProcessoAdmService.InserirMonitor(Mapper.Map<ProcessoAdmMonitor>(viewModel), usuarioLogado);

            return Mapper.Map<VisualizarProcessoAdministrativoViewModel>(Entidade);
        }

        public VisualizarProcessoAdministrativoViewModel ExcluirMonitor(NovoProcessoAdmMonitorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _monitorarProcessoAdmService.ExcluirMonitor(Mapper.Map<ProcessoAdmMonitor>(viewModel), usuarioLogado);

            return Mapper.Map<VisualizarProcessoAdministrativoViewModel>(Entidade);
        }

        public void Receber(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _receberProcessoAdmService.Receber(processoAdministrativoID, usuarioLogado);
        }

        public void Atribuir(AtribuirProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _atribuirProcessoAdmService.Atribuir(viewModel.ProcessoAdministrativoID, viewModel.UsuarioAtribuicaoID ?? 0, usuarioLogado);
        }

        public void Classificar(ClassificarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _classificarProcessoAdministrativoService.Classificar(viewModel.ProcessoAdministrativoID,
                viewModel.ClassificacaoProcessoAdmID, usuarioLogado);
        }

        public NovoAlterarProcessoAdministrativoViewModel ObterParaAlterar(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _alterarProcessoAdmService.ObterParaAlterar(processoAdministrativoID, usuarioLogado);

            var viewModel = Mapper.Map<NovoAlterarProcessoAdministrativoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public NovoAlterarProcessoAdministrativoViewModel Alterar(NovoAlterarProcessoAdministrativoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _alterarProcessoAdmService.Alterar(Mapper.Map<ProcessoAdministrativo>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public void AtualizarAndamento(AndamentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _andamentoProcessoAdmService.Atualizar(viewModel.ProcessoAdministrativoID, viewModel.Descricao, usuarioLogado);
        }

        public void AdicionarUsuario(AdicionarUsuarioNivelAcessoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _credencialAcessoProcessoAdmService.AdicionarUsuario(viewModel.ProcessoAdministrativoID, viewModel.IdsUsuario, usuarioLogado);
        }

        public void ExcluirUsuario(int processoAdministrativoID, int usuarioID, UsuarioLogado usuarioLogado)
        {
            Entidade = _credencialAcessoProcessoAdmService.ExcluirUsuario(processoAdministrativoID, usuarioID, usuarioLogado);
        }

        public AnexarRelacionarProcessoAdmViewModel AnexarProcesso(AnexarRelacionarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _anexarProcessoAdministrativoService.AnexarProcesso(viewModel.ProcessoAdministrativoID, viewModel.NumeroProtocolo, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public AnexarRelacionarProcessoAdmViewModel RemoverProcessoAnexo(AnexarRelacionarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _anexarProcessoAdministrativoService.RemoverProcessoAnexo(viewModel.ProcessoAdministrativoID,viewModel.ProcessoAdministrativoAnexadoID,viewModel.NumeroProtocolo, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public void RelacionarProcesso(AnexarRelacionarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _relacionarProcessoAdministrativoService.RelacionarProcesso(viewModel.ProcessoAdministrativoID, viewModel.NumeroProtocolo, usuarioLogado);
        }

        public void ExcluirRelacionamento(int processoAdministrativoID, int processoAdmRelacionadoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _relacionarProcessoAdministrativoService.ExcluirRelacionamento(processoAdministrativoID, processoAdmRelacionadoID, usuarioLogado);
        }

        public List<UsuarioViewModel> ObterUsuariosAtribuicaoPorNomeOuCpf(string nomeOuCpf)
        {
            return _repository.ObterProcessoCujoUsuarioAtribuicaoEstejaPreenchidoPorNomeOuCpf(nomeOuCpf).AsEnumerable().Select(x => Mapper.Map<UsuarioViewModel>(x.UsuarioAtribuicao)).GroupBy(x => x.UsuarioID).Select(x => x.First()).ToList();
        }

        public ImpedimentoProcessoAdmViewModel InterromperRemoverImpedimento(ImpedimentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _impedimentoProcessoAdministrativoService.InterromperRemoverImpedimento(Mapper.Map<ProcessoAdministrativo>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ArquivarDesarquivarProcessoAdmViewModel Arquivar(ArquivarDesarquivarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _arquivarDesarquivarProcessoAdministrativoService.Arquivar(Mapper.Map<ProcessoAdministrativo>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ArquivarDesarquivarProcessoAdmViewModel Desarquivar(ArquivarDesarquivarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _arquivarDesarquivarProcessoAdministrativoService.Desarquivar(Mapper.Map<ProcessoAdministrativo>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }       

        public NovoProcessoAdmTipoPublicacaoViewModel AssociarTipoPublicacao(NovoProcessoAdmTipoPublicacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _associarProcessoTipoPublicacaoService.AssociarTipoPublicacao(Mapper.Map<ProcessoAdmTipoPublicacao>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ProcessoAdmTipoPublicacaoViewModel AtivarTipoPublicacao(ProcessoAdmTipoPublicacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _associarProcessoTipoPublicacaoService.AtivarTipoPublicacao(Mapper.Map<ProcessoAdmTipoPublicacao>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ProcessoAdmTipoPublicacaoViewModel ExcluirTipoPublicacao(ProcessoAdmTipoPublicacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _associarProcessoTipoPublicacaoService.ExcluirTipoPublicacao(Mapper.Map<ProcessoAdmTipoPublicacao>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public IEnumerable<Select2> ObterPorNumeroProtocoloCpfNomeInteressadoSelect2Query(Select2Query param)
        {
            var select = Enumerable.Empty<Select2>();

            if (string.IsNullOrWhiteSpace(param?.q.RemoveMascara())) return select;

            return _repository.ObterPorNumeroProtocoloCpfNomeInteressado(param.q).Take(100).ToList()
                .Select(p => new Select2(p.ProcessoAdministrativoID, p.ObterProtocoloEInteressado()));
        }

        public IList<SelectListItem> ObterPorIDSelectList(int processoAdministrativoID)
        {
            Entidade = _repository.ObterPorID(processoAdministrativoID);

            if (Entidade == null) return null;

            return new List<SelectListItem>
            {
              new SelectListItem {  Text = Entidade?.ObterProtocoloEInteressado(), Value = Entidade.ProcessoAdministrativoID.ToString()}
            };
        }

        public int? ObterIdPorNumero(string numeroProcessoAdministrativo)
        {
            return _repository.ObterProcessoPorNumeroDeProtocolo(numeroProcessoAdministrativo)?.ProcessoAdministrativoID;
        }

        public ProcessoAdministrativo ObterPorID(int processoAdministrativoID)
        {
            return _repository.ObterPorID(processoAdministrativoID);
        }

        public void CirarVolumes(UsuarioLogado usuarioLogado)
        {
           volumeProcessoAdmService.CirarVolume(usuarioLogado);
        }

       
    }
}