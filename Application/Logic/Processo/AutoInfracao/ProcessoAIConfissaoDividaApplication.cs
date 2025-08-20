namespace Application.Logic.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using ViewModel.Processo.AutoInfracao;
    using global::AutoMapper;
    using ViewModel.Financeiro.Boleto;
    using ViewModel.Processo.AutoInfracao.Confissao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;

    public partial class ProcessoAutoInfracaoApplication
    {
        public ConfissaoDividaProcessoAIViewModel ObterParaInformarConfissaoDivida(int processoAutoInfracaoID)
        {
            Entidade = _service.ObterParaInformarConfissaoDivida(processoAutoInfracaoID);

            var viewModel = Mapper.Map<ConfissaoDividaProcessoAIViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConfissaoDividaProcessoAIViewModel ObterParaSolicitarAssinaturaConfissaoDivida(int processoAutoInfracaoID)
        {
            Entidade = _service.ObterParaSolicitarAssinaturaConfissaoDivida(processoAutoInfracaoID);

            var viewModel = Mapper.Map<ConfissaoDividaProcessoAIViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public BoletoViewModel ObterBoletoAutuadoPorNossoNumero(int numeroParcela, string nossoNumero, int processoAutoInfracaoID)
        {
            var boleto = _service.ObterBoletoAutuadoPorNossoNumeroParaVincularAConfissaoDivida(numeroParcela, nossoNumero, _service.ObterParaInformarConfissaoDivida(processoAutoInfracaoID));

            var viewModel = new BoletoViewModel();
            if (boleto.EhValido) viewModel = Mapper.Map<BoletoViewModel>(boleto);

            viewModel.EhValido = boleto.EhValido;
            viewModel.AdicionarMensagens(boleto.ObterMensagens());
            return viewModel;
        }

        public ConfissaoDividaProcessoAIViewModel NovaConfissao(ConfissaoDividaProcessoAIViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.NovaConfissao(Mapper.Map<ProcessoAIConfissaoDivida>(viewModel), nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConfissaoDividaProcessoAIViewModel SolicitarAssinaturaConfissao(ConfissaoDividaProcessoAIViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SolicitarAssinaturaConfissao(viewModel.ProcessoAutoInfracaoID, viewModel.UsuarioRepresentanteCreaID, viewModel.UsuarioRepresentanteAutuadoID, Mapper.Map<Anexo>(viewModel.Anexo), nomeBanco, usuarioLogado);

            viewModel = Mapper.Map<ConfissaoDividaProcessoAIViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConfissaoDividaProcessoAIViewModel GerarTermoConfissao(ConfissaoDividaProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarTermoConfissao(Mapper.Map<ProcessoAIConfissaoDivida>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ParcelaConfissaoDividaProcessoAIViewModel AlterarNossoNumeroParcelaConfissaoDivida(ParcelaConfissaoDividaProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarNossoNumeroParcelaConfissaoDivida(viewModel.ProcessoAutoInfracaoID, Mapper.Map<ProcessoAIConfissaoDividaParcela>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ProcessoAutoInfracaoViewModel InformarQuitacaoParcelaConfissaoDivida(int processoAutoInfracaoID, ProcessoAIConfissaoDividaParcelaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarQuitacaoParcelaConfissaoDivida(processoAutoInfracaoID, Mapper.Map<ProcessoAIConfissaoDividaParcela>(viewModel), usuarioLogado);

            var viewModelRetorno = Mapper.Map<ProcessoAutoInfracaoViewModel>(Entidade);
            viewModelRetorno.EhValido = Entidade.EhValido;
            viewModelRetorno.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelRetorno;
        }

        public ParcelaConfissaoDividaProcessoAIViewModel GerarSegundaViaBoletoParcelaConfissaoDivida(int processoAutoInfracaoID, ParcelaConfissaoDividaProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracaoID, Mapper.Map<ProcessoAIConfissaoDividaParcela>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarProcessoAutoInfracaoViewModel CancelarConfissao(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarConfissao(processoAutoInfracaoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConfissaoDividaProcessoAIViewModel CalcularParcelamentoConfissaoDivida(int processoAutoInfracaoID, int quantidadeDeParcelas, UsuarioLogado usuarioLogado)
        {
            var confissao = _service.CalcularParcelamentoConfissaoDivida(processoAutoInfracaoID, quantidadeDeParcelas, usuarioLogado);
            var viewModel = new ConfissaoDividaProcessoAIViewModel();

            if (confissao.EhValido)
                viewModel = Mapper.Map<ConfissaoDividaProcessoAIViewModel>(confissao);
            else
            {
                viewModel.AdicionarMensagens(confissao.ObterMensagens());
                viewModel.EhValido = false;
            }
            return viewModel;
        }

        public decimal ObterValorTituloFinanceiroJulgamentoProcessoAI(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            return _service.ObterValorTituloFinanceiroJulgamentoProcessoAI(processoAutoInfracaoID, usuarioLogado);
        }

        public EmissorDeRelatorio EmitirRelatorioTermoConfissao(ConfissaoDividaProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "Processo/AutoInfracao/TermoConfissaoDivida"
            };
            relatorio.AdicionarParametro("ProcessoAutoInfracaoID", viewModel.ProcessoAutoInfracaoID.ToString());
            relatorio.AdicionarParametro("UsuarioRepresentanteAutuadoID", viewModel.UsuarioRepresentanteAutuadoID.HasValue ? viewModel.UsuarioRepresentanteAutuadoID.ToString() : null);
            relatorio.AdicionarParametro("UsuarioRepresentanteCreaID", viewModel.UsuarioRepresentanteCreaID.ToString());

            return relatorio;
        }
    }
}