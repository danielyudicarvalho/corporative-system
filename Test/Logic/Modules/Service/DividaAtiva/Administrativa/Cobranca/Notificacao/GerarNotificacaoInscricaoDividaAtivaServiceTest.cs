using Test.Logic.Builders.Financeiro;
using Test.Logic.Builders.Financeiro.Boleto;

namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Notificacao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca;
    using Test.Logic.Builders.Cadastro.Endereco;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class NotificacaoInscricaoDividaAtivaServiceTest : BaseDividaAtivaAdmServiceTest
    {
        private const string BancoDeArquivo = "bdTeste";
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdmService;
        private readonly Mock<IDocumentoService> documentoService;
        private readonly INotificacaoInscricaoDividaAtivaService service;

        public NotificacaoInscricaoDividaAtivaServiceTest()
        {
            documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            documentoService = new Mock<IDocumentoService>();
            service = new NotificacaoInscricaoDividaAtivaService(_repository.Object, dividaAtivaMemoriaCalculoService.Object, documentoProcessoAdmService.Object, documentoService.Object);
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_Não_For_Possível_Obter_A_Dívida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var dividaAtiva = service.GerarNotificacaoInscricao(0, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_O_Processo_Adm_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_O_Interessado_Do_Processo_Adm_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComDataFinal(Today.AddYears(1))
                .ComDataInicio(Today.AddYears(-1))
                .ComRestricaoID(10)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            dividaAtiva.ProcessoAdministrativo.Interessados.Last().Pessoa.Restricoes.Add(restricao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_Situação_Da_Dívida_Não_For_Gerada_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CDA_GERADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_Ja_Possuir_CDA_Gerada_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CDA_GERADA;
            var cobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobrancaCDA);
            dividaAtiva.DividaAtivaCobrancaValida = cobrancaCDA;
            dividaAtiva.DividaAtivaCobrancaValidaID = cobrancaCDA.DividaAtivaCobrancaID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Em_Que_A_Notificacao_Já_Tenha_Sido_Gerada_Anteriormente_E_A_Mesma_Possuir_Controle_De_Postagem_Enviada_Ao_Correios_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(159654)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.ENVIADO_AOS_CORREIOS)
                .Criar();
            var notificacao = DividaAtivaNotificacaoInscricaoBuilder
                .CriarUmaNovaNotificacaoDeInscricao()
                .ComDividaAtivaNotificacaoInscricaoID(1)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobrancaNotificacao = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComNotificacaoInscricao(notificacao)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobrancaNotificacao);
            dividaAtiva.DividaAtivaCobrancaValida = cobrancaNotificacao;
            dividaAtiva.DividaAtivaCobrancaValidaID = cobrancaNotificacao.DividaAtivaCobrancaID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Em_Que_A_Notificacao_Já_Tenha_Sido_Gerada_Anteriormente_E_A_Mesma_Possuir_Controle_De_Postagem_Com_AR_Recebido_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(159654)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.RECEBIDO_AR)
                .Criar();
            var notificacao = DividaAtivaNotificacaoInscricaoBuilder
                .CriarUmaNovaNotificacaoDeInscricao()
                .ComDividaAtivaNotificacaoInscricaoID(1)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobrancaNotificacao = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComNotificacaoInscricao(notificacao)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobrancaNotificacao);
            dividaAtiva.DividaAtivaCobrancaValida = cobrancaNotificacao;
            dividaAtiva.DividaAtivaCobrancaValidaID = cobrancaNotificacao.DividaAtivaCobrancaID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Em_Que_A_Notificacao_Já_Tenha_Sido_Gerada_Anteriormente_E_A_Mesma_Possuir_Controle_De_Postagem_Com_Identificação_AR_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(159654)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR)
                .Criar();
            var notificacao = DividaAtivaNotificacaoInscricaoBuilder
                .CriarUmaNovaNotificacaoDeInscricao()
                .ComDividaAtivaNotificacaoInscricaoID(1)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobrancaNotificacao = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComNotificacaoInscricao(notificacao)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobrancaNotificacao);
            dividaAtiva.DividaAtivaCobrancaValida = cobrancaNotificacao;
            dividaAtiva.DividaAtivaCobrancaValidaID = cobrancaNotificacao.DividaAtivaCobrancaID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Em_Que_A_Notificacao_Já_Tenha_Sido_Gerada_Anteriormente_E_A_Mesma_Possuir_Controle_De_Postagem_Não_Postado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(159654)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.NÃO_POSTADO)
                .Criar();
            var notificacao = DividaAtivaNotificacaoInscricaoBuilder
                .CriarUmaNovaNotificacaoDeInscricao()
                .ComDividaAtivaNotificacaoInscricaoID(1)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobrancaNotificacao = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComNotificacaoInscricao(notificacao)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobrancaNotificacao);
            dividaAtiva.DividaAtivaCobrancaValida = cobrancaNotificacao;
            dividaAtiva.DividaAtivaCobrancaValidaID = cobrancaNotificacao.DividaAtivaCobrancaID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Em_Que_A_Notificacao_Já_Tenha_Sido_Gerada_Anteriormente_E_A_Mesma_Possuir_Controle_De_Postagem_Devolvido_Com_Motivo_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(159654)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO)
                .Criar();
            var notificacao = DividaAtivaNotificacaoInscricaoBuilder
                .CriarUmaNovaNotificacaoDeInscricao()
                .ComDividaAtivaNotificacaoInscricaoID(1)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobrancaNotificacao = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComNotificacaoInscricao(notificacao)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobrancaNotificacao);
            dividaAtiva.DividaAtivaCobrancaValida = cobrancaNotificacao;
            dividaAtiva.DividaAtivaCobrancaValidaID = cobrancaNotificacao.DividaAtivaCobrancaID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Ea_Fase_Não_For_Administrativa_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.FaseValorID = EFaseDividaAtiva.Executiva;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_Endereço_De_Correspondência_Não_For_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var cartaCobrancaTela = NotificacaoTela();
            cartaCobrancaTela.EnderecoCorrespondenciaID = 0;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, cartaCobrancaTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_A_Mesma_Estiver_Com_A_Situacao_De_Pagamento_Em_Parcelamento_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();

            dividaAtiva.DividaAtivaCobrancaValida = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)
                .Criar();
           
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_A_Mesma_Estiver_Em_Pagamento_E_Possuir_Boleto_Gerado_E_Nao_Vencido_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.SaldoGuia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_A_Mesma_Estiver_Paga_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .ComPagamento(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(0)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.PAGO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_E_A_Mesma_Estiver_Em_Pagamento_E_Possuir_Boleto_Gerado_E_Vencido_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-1))
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento.AddDays(-1))
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.SaldoGuia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_A_Ultima_Cobranca_Valida_Deve_Ser_Notificacao_De_Inscricao()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao != null);
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_A_Memoria_De_Calculo_Foi_Gerada()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Any());
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Verifica_Se_O_Se_Data_E_Usuario_De_Atualizacao_Foi_Gravado()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DataAtualizacao.HasValue);
            Assert.True(dividaAtiva.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtiva.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, dividaAtiva.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Informando_Um_Novo_Endereco_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();

            var notificacaoTela = NotificacaoTela();
            notificacaoTela.EnderecoCorrespondenciaID = 0;
            notificacaoTela.EnderecoCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComLogradouro("Rua Teste")
                .ComNumero("151")
                .ComBairro("Bairro Teste")
                .ComMunicipioID(15)
                .ComCep(" 79010480")
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .Criar();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID,notificacaoTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.EnderecoCorrespondencia != null);
        }


        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Verifica_Se_O_Se_Data_Emissao_E_Hoje()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.DataEmissao.Date);
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Verifica_Se_O_Histórico_Foi_Criado()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.Any(x => x.AcaoValorID == EAcaoDividaAtiva.Notificação_de_Inscrição_Gerada));
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_O_Valor_Da_Cobranca_Deve_Ser_Igual_A_Somatoria_Da_Memoria_De_Calculo_Gerada()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.DividaAtivaCobrancaValida.Valor, dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Sum(x => x.MemoriaCalculo.ValorAtualizado));
        }


        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_A_Mesma_Deve_Possuir_Um_Protocolo_Do_Tipo_Generico_Gerado()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProtocolo.Genérico, dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.Protocolo.TipoProtocoloValorID);
        }

        [Test]
        public void Ao_Gerar_Notificacao_De_Inscricao_Em_Que_A_Notificacao_Já_Tenha_Sido_Gerada_Anteriormente_A_Notificacao_Anterior_Deve_Ser_Cancelada()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(159654)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.NÃO_POSTADO)
                .Criar();
            var notificacao = DividaAtivaNotificacaoInscricaoBuilder
                .CriarUmaNovaNotificacaoDeInscricao()
                .ComDividaAtivaNotificacaoInscricaoID(1)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobrancaNotificacao = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComNotificacaoInscricao(notificacao)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobrancaNotificacao);
            dividaAtiva.DividaAtivaCobrancaValida = cobrancaNotificacao;
            dividaAtiva.DividaAtivaCobrancaValidaID = cobrancaNotificacao.DividaAtivaCobrancaID;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.GerarNotificacaoInscricao(dividaAtiva.DividaAtivaID, NotificacaoTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasCanceladas.Any());
        }

        private DividaAtivaNotificacaoInscricao NotificacaoTela()
        {
            return DividaAtivaNotificacaoInscricaoBuilder
                .CriarUmaNovaNotificacaoDeInscricao()
                .ComEnderecoCorrespondenciaID(1)
                .Criar();

        }
        private DividaAtivaMemoriaCalculo MemoriaTeste()
        {
            return DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComCalculo("Teste")
                .ComUsuarioCadastroID(5)
                .ComValorOriginal(900)
                .ComValorAtualizado(1000)
                .ComDataCadastro(Now)
                .Criar();
        }
        private ProcessoAdministrativo RetornoAnexo()
        {
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            return ProcessoAdministrativoBuilder
                 .CriarUmNovoProcessoAdministrativo()
                 .ComProcessoAdministrativoID(1)
                 .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                 .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                 .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                 .ComAssunto("Assunto")
                 .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                 .AdicionarDocumento(documento)
                 .Criar();
        }
        private DividaAtiva DividaTeste()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("65035520846")
                .ComPessoa(pessoaFisica)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .AdicionarInteressado(interessado)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            var auto = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .ComValorDevido(500)
                .ComValorOriginal(450)
                .ComDataAutuacao(Today.AddYears(-2))
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(Now.AddDays(-15))
                .ComDividaAtivaID(1)
                .ComDividaAtivaAI(auto)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();
        }
    }
}