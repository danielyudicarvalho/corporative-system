namespace Application.Logic.Financeiro.Boleto
{
    using Commons.Util;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa;
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Poco;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::AutoMapper;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Interfaces.Modules.Financeiro.Boleto;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Financeiro.Boleto;
    using ViewModel.Financeiro.Boleto.WbsBancos;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro;
    using Domain.Logic.ConstantTypes.Financeiro;

    public class TransmitirBoletoApplication : BaseApplication<Boleto>, ITransmitirBoletoApplication
    {
        private readonly ITransmitirBoletoService _service;
        private readonly IBoletoRepository _repository;

        public TransmitirBoletoApplication(ITransmitirBoletoService service, IBoletoRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public List<RegistroBoletoBB> ObterBoletosAguardandoTransmissaoBancoDoBrasil(TransmissaoBoletoBancoViewModel viewModel)
        {
            var consultaBoletoTransmissao = _service.ObterEValidarBoletosAguardandoTransmissao(Mapper.Map<ConsultaBoletoTransmissao>(viewModel));

            return consultaBoletoTransmissao.Boletos.Select(boleto => new RegistroBoletoBB(boleto)).ToList();
        }

        public BoletoViewModel Transmitir(Envelope boletoRetornoCaixa, UsuarioLogado usuarioLogado, EOperacao operacao, int boletoID)
        {
            var boletoRetorno = Mapper.Map<BoletoRetornoCaixa>(boletoRetornoCaixa);
            boletoRetorno.OperacaoTransmissaoBoletoCaixa = operacao;
            boletoRetorno.BoletoID = boletoID;
            var boleto = _service.Transmitir(boletoRetorno, usuarioLogado);

            var viewModel = Mapper.Map<BoletoViewModel>(boleto);
            viewModel.EhValido = boleto.EhValido;
            viewModel.AdicionarMensagens(boleto.ObterMensagens());
            return viewModel;
        }

        public BoletoViewModel Transmitir(RetornoRegistroBoletoBB boletoRetornoBB, int boletoID, UsuarioLogado usuarioLogado)
        {
            boletoRetornoBB.BoletoID = boletoID;
            Entidade = _service.Transmitir(boletoRetornoBB, usuarioLogado);

            var viewModel = Mapper.Map<BoletoViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public BoletoViewModel Baixar(RetornoBaixaBoletoBB baixa, int boletoID, UsuarioLogado usuarioLogado)
        {
            baixa.BoletoID = boletoID;
            Entidade = _service.Baixar(baixa, usuarioLogado);

            var viewModel = Mapper.Map<BoletoViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public bool MarcarParaEmTransmissao(List<int> boletosIDs)
        {
            return _service.MarcarParaEmTransmissao(boletosIDs);
        }

        public bool DesmarcarEmTransmissao(List<int> boletosIDs)
        {
            return _service.DesmarcarEmTransmissao(boletosIDs);
        }

        public bool MarcarParaEmTransmissao(List<BoletoWbsBancoViewModel> boletos)
        {
            return _service.MarcarParaEmTransmissao(boletos.Select(x => x.BoletoID).ToList());
        }

        public bool DesmarcarEmTransmissao(List<BoletoWbsBancoViewModel> boletos)
        {
            return _service.DesmarcarEmTransmissao(boletos.Select(x => x.BoletoID).ToList());
        }

        public bool DesmarcarBoletosTravadosEmTransmissao(EBanco banco)
        {
            return _service.DesmarcarBoletosTravadosEmTransmissao(banco);
        }

        public List<BoletoWbsBancoViewModel> ObterBoletosAguardandoTransmissao(TransmissaoBoletoBancoViewModel viewModel)
        {
            var consultaBoletoTransmissaoCaixa = _service.ObterEValidarBoletosAguardandoTransmissao(Mapper.Map<ConsultaBoletoTransmissao>(viewModel));

            return Mapper.Map<List<BoletoWbsBancoViewModel>>(consultaBoletoTransmissaoCaixa.Boletos.Where(b => b.EhValido));
        }

        public BoletoWbsBancoViewModel ObterBoletoPendenteAguardandoTransmissao(int boletoID,EBanco banco)
        {
            var boleto = _service.ObterBoletoPendenteAguardandoInclusao(boletoID,banco);

            var viewModel = Mapper.Map<BoletoWbsBancoViewModel>(boleto);
            viewModel.EhValido = boleto.EhValido;
            viewModel.AdicionarMensagens(boleto.ObterMensagens());
            return viewModel;
        }

        public RegistroBoletoBB ObterBoletoPendenteAguardandoTransmissaoDoBancoDoBrasil(int boletoID)
        {
            var boleto = _service.ObterBoletoPendenteAguardandoInclusao(boletoID, EBanco.BANCO_DO_BRASIL_S__________A__________);
            
            var registro =  boleto.EhValido ? new RegistroBoletoBB(boleto) : new RegistroBoletoBB{EhValido = false};
            registro.AdicionarMensagens(boleto.ObterMensagens());
            registro.EstadoValido();
            return registro;
        }

        public BoletoWbsBancoViewModel ObterBoletoPorNossoNumero(string nossoNumero)
        {
            return Mapper.Map<BoletoWbsBancoViewModel>(_repository.ObterPorNossoNumero(nossoNumero));
        }

        public TransmissaoBoletoBancoViewModel ObterBoletosAguardandoTransmissaoParaIndex(TransmissaoBoletoBancoViewModel viewModel)
        {
            if (viewModel.OperacaoTransmissaoBoleto == EOperacaoTransmissaoBoletoBanco.Alterar)
            {
                viewModel.AdicionarQuebraDeRegra($"Esta operação {viewModel.OperacaoTransmissaoBoleto.Descricao()} não está disponível no eCrea!");
                return viewModel;
            }

            var consultaBoletoTransmissaoCaixa = _service.ObterEValidarBoletosAguardandoTransmissao(Mapper.Map<ConsultaBoletoTransmissao>(viewModel));

            viewModel.QtdItens = consultaBoletoTransmissaoCaixa.Boletos.Count(x => x.EhValido);
            foreach (var boleto in consultaBoletoTransmissaoCaixa.Boletos.Where(x => !x.EhValido))
            {
                var boletoWbsCaixaViewModel = Mapper.Map<BoletoWbsBancoViewModel>(boleto);
                boletoWbsCaixaViewModel.AdicionarMensagens(boleto.ObterMensagens());
                viewModel.BoletosComErros.Add(boletoWbsCaixaViewModel);
            }
            return viewModel;
        }

        public void GravarLogBoleto(BoletoWbsBancoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var boletoRetornoCaixa = new BoletoRetornoCaixa
            {
                OperacaoTransmissaoBoletoCaixa = viewModel.ObterOperacao(),
                CodigoTransmissaoBoletoCaixa = ECodigoTransmissaoBoletoCaixa.Sistema_Indisponível,
                Mensagem = viewModel.ObterMensagensPorExtenso()
            };
            _service.GravarLogBoleto(viewModel.BoletoID, boletoRetornoCaixa, usuarioLogado);
        }
    }
}