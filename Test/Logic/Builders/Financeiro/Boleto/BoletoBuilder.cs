namespace Test.Logic.Builders.Financeiro.Boleto
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    internal class BoletoBuilder
    {
        private int _boletoID;
        private int _beneficiarioContaBancariaID;
        private string _nossoNumero;
        private string _nossoNumeroSegundaVia;
        private decimal _valor;
        private DateTime _dataVencimento;
        private DateTime _dataDocumento;
        private int _pagadorPessoaID;
        private int? _pessoaCorresponsavelID;
        private ECarteiraCobranca _carteiraCobrancaValorID;
        private ESituacaoBoleto _situacaoValorID;
        private string _mensagem;
        private string _mensagemCriteriosCobranca;
        private bool _geradoManual;
        private bool _permiteCancelar;
        private bool _bloqueiaImpressaoManutencao;
        private int? _remessaID;
        private int? _boletoOrigemResidualID;
        private bool _emTransmissao;
        private bool _executouRotinaAposBaixa;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataTransmissaoCaixa;
        private DateTime? _dataAlteracaoCaixa;
        private DateTime? _dataCancelamentoCaixa;
        private int? _usuarioTransmissaoCaixaID;
        private int? _usuarioAlteracaoCaixaID;
        private int? _usuarioCancelamentoCaixaID;
        private Pessoa _pagadorPessoa;
        private Pessoa _corresponsavel;
        private ContaBancaria _beneficiarioContaBancaria;
        private Remessa _remessa;
        private Boleto _boletoOrigemResidual;
        private Usuario _usuarioAtualizacao;
        private Usuario _usuarioTransmissaoCaixa;
        private Usuario _usuarioAlteracaoCaixa;
        private Usuario _usuarioCancelamentoCaixa;
        private readonly List<Guia> _guias = new List<Guia>();
        private readonly List<Boleto> _boletosResiduais = new List<Boleto>();
        private readonly List<BoletoLogTransmissao> _logsTransmissao = new List<BoletoLogTransmissao>();
        private readonly List<BoletoHistorico> _historicos = new List<BoletoHistorico>();
        private readonly List<ProcessoAIConfissaoDividaParcela> _parcelasProcessoAIConfissao = new List<ProcessoAIConfissaoDividaParcela>();
        private readonly List<AnuidadeProfissionalParcela> _parcelasAnuidadeProfissional = new List<AnuidadeProfissionalParcela>();
        private readonly List<AnuidadeEmpresaParcela> _parcelasAnuidadeEmpresa = new List<AnuidadeEmpresaParcela>();

        internal static BoletoBuilder CriarUmNovoBoleto()
        {
            return new BoletoBuilder();
        }

        internal BoletoBuilder TendoExecutadoRotinaAposBaixa()
        {
            _executouRotinaAposBaixa = true;
            return this;
        }

        internal BoletoBuilder ComBoletoOrigemResidualID(int boletoOrigemResidualID)
        {
            _boletoOrigemResidualID = boletoOrigemResidualID;
            return this;
        }

        internal BoletoBuilder ComBoletoOrigemResidual(Boleto boletoOrigemResidual)
        {
            _boletoOrigemResidual = boletoOrigemResidual;
            _boletoOrigemResidualID = boletoOrigemResidual.BoletoID;
            return this;
        }

        internal BoletoBuilder ComRemessaID(int remessaID)
        {
            _remessaID = remessaID;
            return this;
        }

        internal BoletoBuilder ComRemessa(Remessa remessa)
        {
            _remessa = remessa;
            _remessaID = remessa.RemessaID;
            return this;
        }

        internal BoletoBuilder BloqueandoImpressaoManutencao()
        {
            _bloqueiaImpressaoManutencao = true;
            return this;
        }

        internal BoletoBuilder PermitindoCancelar()
        {
            _permiteCancelar = true;
            return this;
        }

        internal BoletoBuilder ComMensagem(string mensagem)
        {
            _mensagem = mensagem;
            return this;
        }

        internal BoletoBuilder ComMensagemCriteriosCobranca(string mensagemCriteriosCobranca)
        {
            _mensagemCriteriosCobranca = mensagemCriteriosCobranca;
            return this;
        }

        internal BoletoBuilder ComCarteiraCobranca(ECarteiraCobranca carteiraCobrancaValorID)
        {
            _carteiraCobrancaValorID = carteiraCobrancaValorID;
            return this;
        }

        internal BoletoBuilder ComSituacao(ESituacaoBoleto situacaoBoleto)
        {
            _situacaoValorID = situacaoBoleto;
            return this;
        }

        internal BoletoBuilder ComNossoNumero(string nossoNumero)
        {
            _nossoNumero = nossoNumero;
            return this;
        }

        internal BoletoBuilder ComNossoNumeroSegundaVia(string nossoNumeroSegundaVia)
        {
            _nossoNumeroSegundaVia = nossoNumeroSegundaVia;
            return this;
        }

        internal BoletoBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal BoletoBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal BoletoBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal BoletoBuilder ComDataDocumento(DateTime dataDocumento)
        {
            _dataDocumento = dataDocumento;
            return this;
        }

        internal BoletoBuilder ComUsuarioAtualizacaoID(Usuario usuario)
        {
            _usuarioAtualizacao = usuario;
            _usuarioAtualizacaoID = usuario.UsuarioID;
            return this;
        }

        internal BoletoBuilder ComDataAtualizacao(DateTime data)
        {
            _dataAtualizacao = data;
            return this;
        }

        internal BoletoBuilder ComUsuarioTransmissaoCaixaID(int usuarioTransmissaoCaixaID)
        {
            _usuarioTransmissaoCaixaID = usuarioTransmissaoCaixaID;
            return this;
        }

        internal BoletoBuilder ComUsuarioTransmissaoCaixa(Usuario usuario)
        {
            _usuarioTransmissaoCaixaID = usuario.UsuarioID;
            _usuarioTransmissaoCaixa = usuario;
            return this;
        }

        internal BoletoBuilder ComDataTransmissaoCaixa(DateTime dataTransmissaoCaixa)
        {
            _dataTransmissaoCaixa = dataTransmissaoCaixa;
            return this;
        }

        internal BoletoBuilder ComUsuarioAlteracaoCaixaID(int usuarioAlteracaoCaixaID)
        {
            _usuarioAlteracaoCaixaID = usuarioAlteracaoCaixaID;
            return this;
        }

        internal BoletoBuilder ComUsuarioAlteracaoCaixa(Usuario usuario)
        {
            _usuarioAlteracaoCaixaID = usuario.UsuarioID;
            _usuarioAlteracaoCaixa = usuario;
            return this;
        }

        internal BoletoBuilder ComDataAlteracaoCaixa(DateTime dataAlteracaoCaixa)
        {
            _dataAlteracaoCaixa = dataAlteracaoCaixa;
            return this;
        }

        internal BoletoBuilder ComUsuarioCancelamentoCaixaID(int usuarioCancelamentoCaixaID)
        {
            _usuarioCancelamentoCaixaID = usuarioCancelamentoCaixaID;
            return this;
        }

        internal BoletoBuilder ComUsuarioCancelamentoCaixa(Usuario usuario)
        {
            _usuarioCancelamentoCaixaID = usuario.UsuarioID;
            _usuarioCancelamentoCaixa = usuario;
            return this;
        }

        internal BoletoBuilder ComDataCancelamentoCaixa(DateTime dataCancelamentoCaixa)
        {
            _dataCancelamentoCaixa = dataCancelamentoCaixa;
            return this;
        }

        internal BoletoBuilder ComPagadorPessoaID(int pagadorPessoaID)
        {
            _pagadorPessoaID = pagadorPessoaID;
            return this;
        }

        internal BoletoBuilder ComPagadorPessoa(Pessoa pagadorPessoa)
        {
            _pagadorPessoa = pagadorPessoa;
            _pagadorPessoaID = pagadorPessoa.PessoaID;
            return this;
        }

        internal BoletoBuilder ComPessoaCorresponsavelID(int pessoaCorresponsavelID)
        {
            _pessoaCorresponsavelID = pessoaCorresponsavelID;
            return this;
        }

        internal BoletoBuilder ComCorresponsavel(Pessoa corresponsavel)
        {
            _corresponsavel = corresponsavel;
            _pessoaCorresponsavelID = corresponsavel.PessoaID;
            return this;
        }

        internal BoletoBuilder AdicionarHistoricoTransmissao(BoletoLogTransmissao boletoHistoricoTransmissao)
        {
            _logsTransmissao.Add(boletoHistoricoTransmissao);
            return this;
        }

        internal BoletoBuilder EmTransmissao()
        {
            _emTransmissao = true;
            return this;
        }

        internal BoletoBuilder BaixadoAutomatico()
        {
            ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO);
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComDataVencimento(Today)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(100)
                .ComPagamento(100)
                .ComExercicio(Today.Year)
                .Criar();
            _guias.Add(guia);
            return this;
        }

        internal BoletoBuilder AdicionarGuia(Guia guia)
        {
            _guias.Add(guia);
            return this;
        }

        internal BoletoBuilder SendoGeradoManual()
        {
            _geradoManual = true;
            return this;
        }

        internal BoletoBuilder ComBeneficiarioContaBancariaID(int beneficiarioContaBancariaID)
        {
            _beneficiarioContaBancariaID = beneficiarioContaBancariaID;
            return this;
        }

        internal BoletoBuilder ComBeneficiarioContaBancaria(ContaBancaria beneficiarioContaBancaria)
        {
            _beneficiarioContaBancaria = beneficiarioContaBancaria;
            _beneficiarioContaBancariaID = beneficiarioContaBancaria.ContaBancariaID;
            return this;
        }

        internal Boleto Criar()
        {
            return new Boleto
            {
                BoletoID = _boletoID,
                EmTransmissao = _emTransmissao,
                NossoNumero = _nossoNumero,
                Valor = _valor,
                SituacaoValorID = _situacaoValorID,
                DataVencimento = _dataVencimento,
                DataDocumento = _dataDocumento,
                DataAtualizacao = _dataAtualizacao,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioAtualizacao = _usuarioAtualizacao,
                DataTransmissaoCaixa = _dataTransmissaoCaixa,
                UsuarioTransmissaoCaixaID = _usuarioTransmissaoCaixaID,
                UsuarioTransmissaoCaixa = _usuarioTransmissaoCaixa,
                LogsTransmissao = _logsTransmissao,
                PagadorPessoa = _pagadorPessoa,
                PagadorPessoaID = _pagadorPessoaID,
                Guias = _guias,
                GeradoManual = _geradoManual,
                BeneficiarioContaBancaria = _beneficiarioContaBancaria,
                BeneficiarioContaBancariaID = _beneficiarioContaBancariaID,
                BloqueiaImpressaoManutencao = _bloqueiaImpressaoManutencao,
                BoletoOrigemResidual = _boletoOrigemResidual,
                BoletoOrigemResidualID = _boletoOrigemResidualID,
                BoletosResiduais = _boletosResiduais,
                CarteiraCobrancaValorID = _carteiraCobrancaValorID,
                Corresponsavel = _corresponsavel,
                DataAlteracaoCaixa = _dataAlteracaoCaixa,
                DataCancelamentoCaixa = _dataCancelamentoCaixa,
                ExecutouRotinaAposBaixa = _executouRotinaAposBaixa,
                Historicos = _historicos,
                Mensagem = _mensagem,
                MensagemCriteriosCobranca = _mensagemCriteriosCobranca,
                ParcelasAnuidadeEmpresa = _parcelasAnuidadeEmpresa,
                ParcelasAnuidadeProfissional = _parcelasAnuidadeProfissional,
                ParcelasProcessoAiConfissao = _parcelasProcessoAIConfissao,
                PermiteCancelar = _permiteCancelar,
                PessoaCorresponsavelID = _pessoaCorresponsavelID,
                Remessa = _remessa,
                RemessaID = _remessaID,
                UsuarioAlteracaoCaixa = _usuarioAlteracaoCaixa,
                UsuarioAlteracaoCaixaID = _usuarioAlteracaoCaixaID,
                UsuarioCancelamentoCaixa = _usuarioCancelamentoCaixa,
                UsuarioCancelamentoCaixaID = _usuarioCancelamentoCaixaID
            };
        }
    }
}