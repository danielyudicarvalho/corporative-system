namespace Application.Logic.Anuidade.Cobranca
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Anuidade.Poco.Cobranca;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Cobranca;
    using global::AutoMapper;
    using Interfaces.Modules.Anuidade.Cobranca;
    using System;
    using System.Collections.Generic;
    using ViewModel.Anuidade.Cobranca;
    using ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;
    using ViewModel.Anuidade.Cobranca.Gerar;
    using ViewModel.Anuidade.Cobranca.Gerar.Individual;
    using ViewModel.Anuidade.Cobranca.Visualizar;

    public class AnuidadeCobrancaApplication : BaseApplication<AnuidadeCobranca>, IAnuidadeCobrancaApplication
    {
        private readonly IAnuidadeCobrancaService _service;
        private readonly IAnuidadeCobrancaRepository _repository;

        public AnuidadeCobrancaApplication(IAnuidadeCobrancaService service, IAnuidadeCobrancaRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public VisualizarAnuidadeCobrancaViewModel ObterPorIDVerificandoSePodeAcessarInformacao(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterPorIDVerificandoSePodeAcessarInformacao(anuidadeCobrancaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarAnuidadeCobrancaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerarCobrancaAnuidadeViewModel GerarCobrancas(GerarCobrancaAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarCobrancas(viewModel.TipoPessoa ?? 0, viewModel.CpfCnpjs, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<EnviarDividaAtivaAnuidadeCobrancaViewModel> ObterTodasCobrancasComSituacaoEncaminharParaDividaAtiva()
        {
            return Mapper.Map<List<EnviarDividaAtivaAnuidadeCobrancaViewModel>>(_repository.ObterTodasCobrancasComSituacaoEncaminharParaDividaAtiva());
        }

        public List<int> ObterCobrancasAguardandoGeracaoDeProcesso()
        {
            return _repository.ObterCobrancasAguardandoGeracaoDeProcesso();
        }

        public GerarDocumentoAnuidadeCobrancaViewModel ObterParaGerarNotificacaoLancamento(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            var gerarNotificacaoLancamentoAnuidadeCobrancaPoco = _service.ObterParaGerarNotificacaoLancamento(anuidadeCobrancaID, usuarioLogado);

            var viewModel = Mapper.Map<GerarDocumentoAnuidadeCobrancaViewModel>(gerarNotificacaoLancamentoAnuidadeCobrancaPoco);
            viewModel.AdicionarMensagens(gerarNotificacaoLancamentoAnuidadeCobrancaPoco.ObterMensagens());
            return viewModel;
        }

        public GerarDocumentoAnuidadeCobrancaViewModel ObterParaGerarDespachoCancelamento(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            var gerarDespachoCancelamentoCobrancaPoco = _service.ObterParaGerarDespachoCancelamento(anuidadeCobrancaID, usuarioLogado);

            var viewModel = Mapper.Map<GerarDocumentoAnuidadeCobrancaViewModel>(gerarDespachoCancelamentoCobrancaPoco);
            viewModel.AdicionarMensagens(gerarDespachoCancelamentoCobrancaPoco.ObterMensagens());
            return viewModel;
        }

        public GerarDocumentoAnuidadeCobrancaViewModel GerarDespachoCancelamento(GerarDocumentoAnuidadeCobrancaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarDespachoCancelamento(Mapper.Map<GerarDocumentoAnuidadeCobrancaPoco>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerarDocumentoAnuidadeCobrancaViewModel GerarNotificacaoLancamento(GerarDocumentoAnuidadeCobrancaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarNotificacaoLancamento(Mapper.Map<GerarDocumentoAnuidadeCobrancaPoco>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarAnuidadeCobrancaViewModel Arquivar(ArquivarAnuidadeCobrancaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Arquivar(Mapper.Map<AnuidadeCobranca>(viewModel), usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarAnuidadeCobrancaViewModel>(Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }

        public VisualizarAnuidadeCobrancaViewModel EncaminharParaDivida(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EncaminharParaDivida(anuidadeCobrancaID, usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarAnuidadeCobrancaViewModel>(Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }

        public void AtualizarAndamento(Action<AnuidadeCobranca, int, int> atualizacaoAndamento, Action<string> fimAtualizacaoAndamento, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarAndamento(atualizacaoAndamento, fimAtualizacaoAndamento, usuarioLogado);
        }

        public void AtualizarCobrancasComSituacaoEncaminharParaDividaQueHouvePagamento(Action<int, int> atualizacaoAndamento, Action<string> fimAtualizacaoAndamento, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarCobrancasComSituacaoEncaminharParaDividaQueHouvePagamento(atualizacaoAndamento, fimAtualizacaoAndamento, usuarioLogado);
        }

        public GerarCobrancaIndividualAnuidadeViewModel GerarCobrancaIndividual(GerarCobrancaIndividualAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            if (viewModel.CpfCnpj.ValidarCPF())
            {
                var profissionalSistema = _service.GerarCobrancaIndividualProfissional(viewModel.CpfCnpj, usuarioLogado);

                viewModel.EhValido = profissionalSistema.EhValido;
                viewModel.AdicionarMensagens(profissionalSistema.ObterMensagens());
                return viewModel;
            }

            var empresaSistema = _service.GerarCobrancaIndividualEmpresa(viewModel.CpfCnpj, usuarioLogado);

            viewModel.EhValido = empresaSistema.EhValido;
            viewModel.AdicionarMensagens(empresaSistema.ObterMensagens());
            return viewModel;
        }
    }
}