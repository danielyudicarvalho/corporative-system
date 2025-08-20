namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using System.Collections.Generic;
    using static System.DateTime;

    internal class DividaAtivaCobrancaBuilder
    {
        private int _dividaAtivaCobrancaID;
        private int? _dividaAtivaCertidaoID;
        private int? _dividaAtivaCartaCobrancaID;
        private int? _dividaAtivaCADINID;
        private EFaseDividaAtiva _faseValorID;
        private int? _dividaAtivaCobrancaControlePagamentoValidoID;
        private decimal _valor;
        private int _ordem;
        private ETipoCobrancaDividaAtiva _tipoCobrancaValorID;
        private ESituacaoPagamentoDividaAtivaCobranca? _situacaoPagamentoValorID;
        private ESituacaoDividaAtivaCobranca _situacaoValorID;
        private DividaAtivaCobrancaExecucaoFiscal _dividaAtivaCobrancaExecucaoFiscal;
        private DividaAtivaCertidao _certidao;
        private DividaAtivaCartaCobranca _cartaCobranca;
        private DividaAtivaNotificacaoInscricao notificacaoInscricao;
        private DividaAtivaTermoInscricao termoInscricao;
        private DividaAtivaCADIN _cadin;
        private DividaAtivaCobrancaControlePagamento _controlePagamento;
        private int _usuarioCadastroID;
        private readonly List<DividaAtiva> _dividasAtiva = new List<DividaAtiva>();
        private readonly List<DividaAtivaCobrancaMemoriaCalculo> _memoriasDeCalculo = new List<DividaAtivaCobrancaMemoriaCalculo>();
        private readonly List<DividaAtivaCobrancaControlePagamento> _controlesDePagamentos = new List<DividaAtivaCobrancaControlePagamento>();

        internal static DividaAtivaCobrancaBuilder CriarUmaNovaDividaAtivaCobranca()
        {
            return new DividaAtivaCobrancaBuilder();
        }

        internal DividaAtivaCobrancaBuilder ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca situacaoPagamentoValorID)
        {
            _situacaoPagamentoValorID = situacaoPagamentoValorID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder AdicionarMemoriaCalculo(DividaAtivaCobrancaMemoriaCalculo memoriaCalculo)
        {
            _memoriasDeCalculo.Add(memoriaCalculo);
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComDividaAtivaCobrancaID(int dividaAtivaCobrancaID)
        {
            _dividaAtivaCobrancaID = dividaAtivaCobrancaID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComOrdem(int ordem)
        {
            _ordem = ordem;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComCertidaoDividaAtivaID(int certidaoDividaAtivaID)
        {
            _dividaAtivaCertidaoID = certidaoDividaAtivaID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComCertidaoDividaAtiva(DividaAtivaCertidao certidaoDividaAtiva)
        {
            _certidao = certidaoDividaAtiva;
            _dividaAtivaCertidaoID = certidaoDividaAtiva.DividaAtivaCertidaoID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComCartaCobrancaID(int dividaAtivaCartaCobrancaID)
        {
            _dividaAtivaCartaCobrancaID = dividaAtivaCartaCobrancaID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComCartaCobranca(DividaAtivaCartaCobranca dividaAtivaCartaCobranca)
        {
            _cartaCobranca = dividaAtivaCartaCobranca;
            _dividaAtivaCartaCobrancaID = dividaAtivaCartaCobranca.DividaAtivaCartaCobrancaID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComNotificacaoInscricao(DividaAtivaNotificacaoInscricao notificacaoInscricao)
        {
            this.notificacaoInscricao = notificacaoInscricao;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComTemoInscricao(DividaAtivaTermoInscricao termoInscricao)
        {
            this.termoInscricao = termoInscricao;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComDividaAtivaCADINID(int dividaAtivaCADINID)
        {
            _dividaAtivaCADINID = dividaAtivaCADINID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComCADIN(DividaAtivaCADIN dividaAtivaCADIN)
        {
            _cadin = dividaAtivaCADIN;
            _dividaAtivaCADINID = dividaAtivaCADIN.DividaAtivaCADINID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComFase(EFaseDividaAtiva faseValorID)
        {
            _faseValorID = faseValorID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComDividaAtivaCobrancaControlePagamentoValidoID(int dividaAtivaCobrancaControlePagamentoValidoID)
        {
            _dividaAtivaCobrancaControlePagamentoValidoID = dividaAtivaCobrancaControlePagamentoValidoID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComControlePagamento(DividaAtivaCobrancaControlePagamento dividaAtivaControlePagamento)
        {
            _controlePagamento = dividaAtivaControlePagamento;
            _dividaAtivaCobrancaControlePagamentoValidoID = dividaAtivaControlePagamento.DividaAtivaCobrancaControlePagamentoID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComTipoCobranca(ETipoCobrancaDividaAtiva tipoCobrancaValorID)
        {
            _tipoCobrancaValorID = tipoCobrancaValorID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComSituacao(ESituacaoDividaAtivaCobranca situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaCobrancaBuilder ComExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal)
        {
            _dividaAtivaCobrancaExecucaoFiscal = dividaAtivaCobrancaExecucaoFiscal;
            return this;
        }

        internal DividaAtivaCobrancaBuilder AdicionarDividaAtiva(DividaAtiva dividaAtiva)
        {
            _dividasAtiva.Add(dividaAtiva);
            return this;
        }

        internal DividaAtivaCobrancaBuilder AdicionarControleDePagamento(DividaAtivaCobrancaControlePagamento controlePagamento)
        {
            _controlesDePagamentos.Add(controlePagamento);
            return this;
        }

        internal DividaAtivaCobranca Criar()
        {
            return new DividaAtivaCobranca
            {
                CertidaoDividaAtiva = _certidao,
                CADIN = _cadin,
                ControlePagamentoValido = _controlePagamento,
                DividaAtivaCertidaoID = _dividaAtivaCertidaoID,
                DividaAtivaCADINID = _dividaAtivaCADINID,
                CartaCobranca = _cartaCobranca,
                DividaAtivaCartaCobrancaID = _dividaAtivaCartaCobrancaID,
                ExecucaoFiscal = _dividaAtivaCobrancaExecucaoFiscal,
                DividaAtivaCobrancaID = _dividaAtivaCobrancaID,
                DividaAtivaCobrancaControlePagamentoValidoID = _dividaAtivaCobrancaControlePagamentoValidoID,
                FaseValorID = _faseValorID,
                Valor = _valor,
                SituacaoValorID = _situacaoValorID,
                TipoCobrancaValorID = _tipoCobrancaValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                SituacaoPagamentoValorID = _situacaoPagamentoValorID,
                DataCadastro = Today,
                Dividas = _dividasAtiva,
                MemoriasDeCalculos = _memoriasDeCalculo,
                ControlesDePagamentos = _controlesDePagamentos,
                Ordem = _ordem,
                NotificacaoInscricao = notificacaoInscricao,
                TermoInscricao = termoInscricao
            };
        }
    }
}