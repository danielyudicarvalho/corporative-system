namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Confissao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarSegundaViaBoletoParcelaConfissaoDividaTest : BaseProcessoAIServiceTest
    {
        public GerarSegundaViaBoletoParcelaConfissaoDividaTest()
        {

            ConfigurarMock(_boletoService);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_2ª_Via_Do_Boleto_Da_Parcela()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(1, null, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Termo_De_Confissão_De_Dívida_Do_Processo_De_Auto_De_Infração_Não_Esteja_Ativo_Não_Deve_Permitir_Gerar_2ª_Via_Do_Boleto_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, BoletoParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Número_Da_Parcela_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Gerar_2ª_Via_Do_Boleto_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            boletoGerarSegundaVia.Numero = 0;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Número_Da_Parcela_Não_Exista_No_Termo_De_Confissão_De_Dívida_Não_Deve_Permitir_Gerar_2ª_Via_Do_Boleto_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            boletoGerarSegundaVia.Numero = 2;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Número_Da_Parcela_Exista_No_Termo_De_Confissão_De_Dívida_Mas_Não_Esteja_Ativa_Não_Deve_Permitir_Gerar_2ª_Via_Do_Boleto_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.Parcelas.ToList().ForEach(p => p.SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO));
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            boletoGerarSegundaVia.Numero = 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_A_Parcela_Já_Tenha_Pagamento_Não_Deve_Permitir_Gerar_2ª_Via_Do_Boleto_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(x => x.Parcelas.ToList().ForEach(p =>
            {
                p.DataPagamento = p.DataVencimento;
                p.ValorPago = p.Valor;
            }));
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, BoletoParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_SituaçãoValorID_Da_Parcela_Alterada_Deve_Estar_Com_A_Situação_De_Substituída()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var parcelaFicouSubstituida = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Any(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == boletoGerarSegundaVia.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaFicouSubstituida);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_DataVencimento_Da_Nova_Parcela_Deve_Corresponder_A_Data_Vencimento_Da_Parcela_Alterada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == boletoGerarSegundaVia.Numero && p.NossoNumero == boletoGerarSegundaVia.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novaParcela.DataVencimento, novaParcela.ParcelaSubstituta.DataVencimento);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_Numero_Da_Nova_Parcela_Deve_Corresponder_Ao_Numero_Da_Parcela_Alterada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == boletoGerarSegundaVia.Numero && p.NossoNumero == boletoGerarSegundaVia.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novaParcela.Numero, novaParcela.ParcelaSubstituta.Numero);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_DataAtualizacao_Da_Parcela_Alterada_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var parcelaAlterada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Last(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == boletoGerarSegundaVia.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaAlterada.DataAtualizacao.HasValue);
            Assert.AreEqual(parcelaAlterada.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_UsuarioAtualizacaoID_Da_Parcela_Alterada_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var parcelaAlterada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Last(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == boletoGerarSegundaVia.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaAlterada.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(parcelaAlterada.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Termo_De_Confissão_Deve_Possuir_A_Nova_Parcela_Ativa()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Any(p => p.Numero == boletoGerarSegundaVia.Numero && p.NossoNumero == boletoGerarSegundaVia.NossoNumero));
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_ParcelaSubstitutaID_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Estar_Preenchida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == boletoGerarSegundaVia.Numero && p.NossoNumero == boletoGerarSegundaVia.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaParcela.ParcelaSubstitutaID.HasValue);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_ParcelaSubstitutaID_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Ser_O_ProcessoAIConfissaoDividaParcelaID_Da_Parcela_Alterada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var parcelaAlterada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Last(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == boletoGerarSegundaVia.Numero);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == boletoGerarSegundaVia.Numero && p.NossoNumero == boletoGerarSegundaVia.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novaParcela.ParcelaSubstitutaID, parcelaAlterada.ProcessoAIConfissaoDividaParcelaID);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_BoletoID_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == boletoGerarSegundaVia.Numero && p.NossoNumero == boletoGerarSegundaVia.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaParcela.BoletoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_DataCadastro_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == boletoGerarSegundaVia.Numero && p.NossoNumero == boletoGerarSegundaVia.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novaParcela.DataCadastro.Date, Today);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_UsuarioDataCadastroID_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == boletoGerarSegundaVia.Numero && p.NossoNumero == boletoGerarSegundaVia.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novaParcela.UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Realizada_O_Campo_Valor_Do_Termo_De_Confissão_Deve_Corresponder_A_Somatório_Das_Parcelas_Ativas()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoGerarSegundaVia = BoletoParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, boletoGerarSegundaVia, _usuarioLogado);
            var termoConfissaoDivida = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(termoConfissaoDivida.Valor, termoConfissaoDivida.ParcelasAtivas.Sum(t => t.Valor));
        }

        private ProcessoAIConfissaoDividaParcela BoletoParcelaConfissaoDividaValido()
        {
            return ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var enderecoCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(1)
                .ComPessoaID(1)
                .ComBairro("Bairro")
                .ComCaixaPostal("123456")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456")
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComNome("Pessoa")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComCpfCnpj("99999999999")
                .ComPessoaID(1)
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Cópias_PF)
                .ComDescricao("Tipo Critério Cobrança")
                .ComTipoFormacaoCriterio(ETipoFormacaoCriterio.GRADUAÇÃO)
                .ComTipoPessoa(ETipoPessoa.FÍSICA)
                .PodendoGerarSegundaViaBoleto()
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(200)
                .ComSaldo(200)
                .ComDataVencimento(Today.AddDays(-10))
                .ComPessoa(pessoa)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComQuantidadeDiasAVencer(10)
                .ComQuantidadeMaximaParcelamento(10)
                .ComValor(100)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("99999999999")
                .ComEmail("interessado@gmail.com")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComAreaAtual(areaAtual)
                .ComNumeroProtocolo("123456")
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarDocumento(documento)
                .AdicionarInteressado(interessado)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComProcessoAIConfissaoDividaID(1)
                .ComProcessoAutoInfracaoID(1)
                .ComValor(200)
                .ComQuantidadeParcela(1)
                .ComDataGeracao(Today.AddDays(-30))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(10)
                .ComPagadorPessoa(pessoa)
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(-10))
                .Criar();
            var contaCredito = PlanoContasContabilBuilder
               .CriarUmNovoPlanoContasContabil()
               .ComSituacao(ESituacao.ATIVO)
               .ComCodigo("123456")
               .ComPlanoContasContabilID(1)
               .ComCodigoResumido("123")
               .ComNomeConta("Conta Crédito")
               .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(100)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(100)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            boleto.Guias.Add(guia);
            boleto.Guias.Add(guia2);
            var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComProcessoAIConfissaoDividaParcelaID(10)
                .ComNossoNumero("123456")
                .ComValor(200)
                .ComDataVencimento(boleto.DataVencimento)
                .ComBoleto(boleto)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComNumero(1)
                .Criar();
            confissaoDividaParcela.ConfissaoDivida = confissaoDivida;
            confissaoDivida.Parcelas.Add(confissaoDividaParcela);
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissaoDivida)
                .Criar();
        }
        private void ConfigurarMock(Mock<IBoletoService> boletoService)
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(100)
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();

            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            boletoService.Setup(_ => _.GerarSegundaVia(It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(boleto);
            boletoService.Setup(_ => _.GerarSegundaVia(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(boleto);
        }
    }
}