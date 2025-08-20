namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Confissao
{
    using Builders.Administracao;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Galera.Financeiro;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InformarQuitacaoParcelaConfissaoDividaTest : BaseProcessoAIServiceTest
    {
        public InformarQuitacaoParcelaConfissaoDividaTest()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Quitação_Da_Parcela()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>()));
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            var processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, ParcelaConfissaoDividaParaQuitacao(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Termo_De_Confissão_De_Dívida_Não_Esteja_Ativo_Não_Deve_Permitir_Informar_Quitação_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, ParcelaConfissaoDividaParaQuitacao(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Termo_De_Confissão_De_Dívida_Não_Possua_A_Parcela_Especificada_Não_Deve_Permitir_Informar_Quitação_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            parcelaQuitacao.Numero = 5;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Termo_De_Confissão_De_Dívida_Possua_A_Parcela_Especificada_E_Esta_Não_Esteja_Ativa_Não_Deve_Permitir_Informar_Quitação_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.ParcelasAtivas.ToList().ForEach(p => p.SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO));
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, ParcelaConfissaoDividaParaQuitacao(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_A_Parcela_Especificada_Já_Tenha_Sido_Baixada_Não_Deve_Permitir_Informar_Quitação_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.ParcelasAtivas.ToList().ForEach(p =>
            {
                p.DataPagamento = Today;
                p.ValorPago = p.Valor;
            }));
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, ParcelaConfissaoDividaParaQuitacao(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_A_Parcela_Especificada_Seja_Do_ECrea_E_Este_Não_Esteja_Com_A_Situação_Baixado_Automático_Não_Deve_Permitir_Informar_Quitação_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.ParcelasAtivas.ToList().ForEach(p => p.Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE));
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, ParcelaConfissaoDividaParaQuitacao(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_A_Parcela_Especificada_Seja_Do_Sistema_legado_E_Não_Tenha_Retorno_Bancário_Não_Deve_Permitir_Informar_Quitação_Da_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            parcelaQuitacao.NossoNumero = "123456";
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.ParcelasAtivas.ToList().ForEach(p =>
            {
                p.Boleto = null;
                p.BoletoID = null;
            }));
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, ParcelaConfissaoDividaParaQuitacao(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Realizada_O_Campo_DataPagamento_Da_Parcela_Deve_Possuir_Valor()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaQuitada.DataPagamento.HasValue);
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Realizada_O_Campo_ValorPago_Da_Parcela_Deve_Possuir_Valor()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaQuitada.ValorPago.HasValue);
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Do_Sistema_ECrea_Realizada_O_Campo_DataPagamento_Deve_Corresponder_A_Maior_Data_De_Pagamento_Do_Movimento_Das_Guias_Do_Boleto()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(parcelaQuitada.DataPagamento, parcelaQuitada.Boleto.Guias.Select(g => g.DataPagamentoArquivoDeRetorno).Max());
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Do_Sistema_ECrea_Realizada_O_Campo_ValorPago_Deve_Corresponder_A_Somatória_Do_Valor_Pago_Do_Movimento_Das_Guias_Do_Boleto()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(parcelaQuitada.ValorPago, parcelaQuitada.Boleto.Guias.Select(g => g.ValorPagoComArquivoDeRetornoSemDesconto).Sum());
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Do_Sistema_Legado_Realizada_O_Campo_DataPagamento_Deve_Corresponder_A_Data_De_Pagamento_Do_Retorno_Bancário_Do_Sistema_Legado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            parcelaQuitacao.NossoNumero = "123456";
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.ParcelasAtivas.ToList().ForEach(p =>
            {
                p.Boleto = null;
                p.BoletoID = null;
            }));
            var retornoBancario = RetornoBancarioSistemaLegado();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(retornoBancario);

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(parcelaQuitada.DataPagamento, retornoBancario.DataPagamento);
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Do_Sistema_Legado_Realizada_O_Campo_ValorPago_Deve_Corresponder_Ao_Valor_Pago_Do_Retorno_Bancário_Do_Sistema_Legado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            parcelaQuitacao.NossoNumero = "123456";
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.ParcelasAtivas.ToList().ForEach(p =>
            {
                p.Boleto = null;
                p.BoletoID = null;
            }));
            var retornoBancario = RetornoBancarioSistemaLegado();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(retornoBancario);

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(parcelaQuitada.ValorPago, retornoBancario.ValorPago);
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Realizada_O_Campo_TotalParcelaPaga_Do_Termo_De_Confissão_De_Dívida_Deve_Ser_O_Total_De_Parcelas_Pagas()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var termoConfissaoDivida = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(termoConfissaoDivida.TotalParcelaPaga, termoConfissaoDivida.ParcelasAtivas.Count(p => p.ParcelaEstaPaga));
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Realizada_O_Campo_DataAtualizacao_Da_Parcela_Alterada_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaQuitada.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Realizada_O_Campo_DataAtualizacao_Da_Parcela_Alterada_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaQuitada.DataAtualizacao.HasValue);
            Assert.AreEqual(parcelaQuitada.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Realizada_O_Campo_UsuarioAtualizacaoID_Da_Parcela_Alterada_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaQuitada.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Quitação_De_Parcela_Realizada_O_Campo_UsuarioAtualizacaoID_Da_Parcela_Alterada_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var parcelaQuitacao = ParcelaConfissaoDividaParaQuitacao();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRetornoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            processoAutoInfracao = _service.InformarQuitacaoParcelaConfissaoDivida(1, parcelaQuitacao, _usuarioLogado);
            var parcelaQuitada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == parcelaQuitacao.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(parcelaQuitada.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        private ProcessoAIConfissaoDividaParcela ParcelaConfissaoDividaParaQuitacao()
        {
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComProcessoAutoInfracaoID(1)
                .Criar();
            return ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComNossoNumero("1234567")
                .ComValor(100)
                .ComDataVencimento(Today.AddDays(30))
                .ComProcessoAIConfissaoDivida(confissaoDivida)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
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
                .ComBoletoID(1)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(200)
                .ComDataVencimento(Today)
                .BaixadoAutomatico()
                .Criar();
            var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComProcessoAIConfissaoDividaParcelaID(10)
                .ComNossoNumero("123456")
                .ComValor(200)
                .ComDataVencimento(Today)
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
        private BoletoRetornoGaleraPoco RetornoBancarioSistemaLegado()
        {
            return new BoletoRetornoGaleraPoco
            {
                DataPagamento = Today.AddDays(-10),
                ValorPago = 200
            };
        }
    }
}