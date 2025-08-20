namespace Application.Logic.Processo.Administrativo.ControlePostagem
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ControlePostagem;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.ControlePostagem;
    using System;
    using System.Collections.Generic;
    using ViewModel.Processo.Administrativo.Postagem;
    using ViewModel.Processo.Administrativo.Postagem.AR;
    using ViewModel.Processo.Administrativo.Postagem.Relatorio;
    using ViewModel.Processo.Administrativo.Postagem.Vincular;

    public class ProcessoAdmPostagemApplication : BaseApplication<ProcessoAdministrativo>, IProcessoAdmPostagemApplication
    {
        private readonly IProcessoAdmPostagemService _service;
        private readonly IProcessoAdmPostagemRepository _repository;

        public ProcessoAdmPostagemApplication(IProcessoAdmPostagemService service, IProcessoAdmPostagemRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public VincularControlePostagemPesquisaViewModel VincularControlePostagem(VincularControlePostagemPesquisaViewModel viewModel, int processoAdmInteressadoID, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativoInteressado = _service.VincularControlePostagem(processoAdmInteressadoID, usuarioLogado);

            viewModel.EhValido = processoAdministrativoInteressado.EhValido;
            viewModel.AdicionarMensagens(processoAdministrativoInteressado.ObterMensagens());
            return viewModel;
        }

        public InformarPublicacaoDiarioOficialViewModel ObterParaInformarPublicacaoDiarioOficial(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = _service.ObterParaInformarPublicacaoDiarioOficial(processoAdmPostagemID, usuarioLogado);

            var viewModel = Mapper.Map<InformarPublicacaoDiarioOficialViewModel>(processoAdmPostagem);
            viewModel.EhValido = processoAdmPostagem.EhValido;
            viewModel.AdicionarMensagens(processoAdmPostagem.ObterMensagens());
            return viewModel;
        }

        public InformarPublicacaoDiarioOficialViewModel InformarPublicacaoDiarioOficial(InformarPublicacaoDiarioOficialViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(Mapper.Map<ProcessoAdmPostagem>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = processoAdmPostagem.EhValido;
            viewModel.AdicionarMensagens(processoAdmPostagem.ObterMensagens());
            return viewModel;
        }

        public InformarNumeroARProcessoAdmViewModel InformarNumeroAR(InformarNumeroARProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = _service.InformarNumeroAR(Mapper.Map<Domain.Logic.Entities.Postagem.ControlePostagem>(viewModel), usuarioLogado);

            viewModel.EhValido = processoAdmPostagem.EhValido;
            viewModel.AdicionarMensagens(processoAdmPostagem.ObterMensagens());
            return viewModel;
        }

        public InformarNumeroARProcessoAdmViewModel ObterParaInformarNumeroAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = _service.ObterParaInformarNumeroAR(processoAdmPostagemID, usuarioLogado);

            var viewModel = Mapper.Map<InformarNumeroARProcessoAdmViewModel>(processoAdmPostagem);
            viewModel.EhValido = processoAdmPostagem.EhValido;
            viewModel.AdicionarMensagens(processoAdmPostagem.ObterMensagens());
            return viewModel;
        }

        public List<ResulatadoConsultaGerarRelatorioPostagemProcessoAdmViewModel> ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoAdm(int areaID, int? usuarioCadastroID = null)
        {
            return Mapper.Map<List<ResulatadoConsultaGerarRelatorioPostagemProcessoAdmViewModel>>(_repository.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(areaID, usuarioCadastroID));
        }

        public GerarRelatorioPostagemProcessoAdmViewModel GerarRelatorioPostagem(GerarRelatorioPostagemProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var postagem = _service.GerarRelatorioPostagem(viewModel.ObterProcessoAdmPostagemIDs(), viewModel.AreaID ?? 0, viewModel.DataPostagem ?? DateTime.MinValue, usuarioLogado);

            viewModel.EhValido = postagem.EhValido;
            viewModel.AdicionarMensagens(postagem.ObterMensagens());

            return viewModel;
        }

        public ReceberARProcessoAdmViewModel ObterParaReceberAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var postagem = _service.ObterParaReceberAR(processoAdmPostagemID, usuarioLogado);
            var viewModel = Mapper.Map<ReceberARProcessoAdmViewModel>(postagem);
            viewModel.AdicionarMensagens(postagem.ObterMensagens());
            return viewModel;
        }

        public ReceberARProcessoAdmViewModel ReceberAR(ReceberARProcessoAdmViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var postagem = _service.ReceberAR(viewModel.ProcessoAdmPostagemID, Mapper.Map<ReceberAR>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.AdicionarMensagens(postagem.ObterMensagens());
            viewModel.EhValido = postagem.EhValido;
            return viewModel;
        }

        public VisualizarProcessoAdmPostagemViewModel ObterParaVisualizar(int processoAdmPostagemID)
        {
            var processoAdmPostagem = _service.ObterParaVisualizar(processoAdmPostagemID);

            var viewModel = Mapper.Map<VisualizarProcessoAdmPostagemViewModel>(processoAdmPostagem);
            viewModel.EhValido = processoAdmPostagem.EhValido;
            viewModel.AdicionarMensagens(processoAdmPostagem.ObterMensagens());
            return viewModel;
        }

        public InformarNumeroARProcessoAdmViewModel CancelarNumeroAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var postagem = _service.CancelarNumeroAR(processoAdmPostagemID, usuarioLogado);

            var viewModel = new InformarNumeroARProcessoAdmViewModel();
            viewModel.AdicionarMensagens(postagem.ObterMensagens());
            viewModel.EhValido = postagem.EhValido;
            return viewModel;
        }

        public ReceberARProcessoAdmViewModel InformarDevolucaoARRecebido(ReceberARProcessoAdmViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var postagem = _service.InformarDevolucaoARRecebido(viewModel.ProcessoAdmPostagemID, Mapper.Map<ReceberAR>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.AdicionarMensagens(postagem.ObterMensagens());
            viewModel.EhValido = postagem.EhValido;
            return viewModel;
        }

        public ReceberARProcessoAdmViewModel ObterParaInformarDevolucaoARRecebido(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = _service.ObterParaInformarDevolucaoARRecebido(processoAdmPostagemID, usuarioLogado);

            var viewModel = Mapper.Map<ReceberARProcessoAdmViewModel>(processoAdmPostagem);
            viewModel.EhValido = processoAdmPostagem.EhValido;
            viewModel.AdicionarMensagens(processoAdmPostagem.ObterMensagens());
            return viewModel;
        }
    }
}