namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.CADIN
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class EnviarParaCADINDividaAtivaServiceTest : BaseCADINDividaAtivaAdmServiceTest
    {
        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_E_O_Mesmo_Não_Estiver_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_Em_Que_A_Situação_Não_Permitir_O_Envio_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_Em_Que_A_Situação_Do_ProcessoADM_Não_For_Ativa_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_O_Mesmo_Não_Possuir_Interessado_Ativo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.Interessados.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_Em_Que_O_Interessado_Do_Processo_Administrativo_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComDataFinal(Today.AddYears(1))
                .ComDataInicio(Today.AddYears(-1))
                .ComRestricaoID(10)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            dividaAtiva.ProcessoAdministrativo.Interessados.Last().Pessoa.Restricoes.Add(restricao);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(dividaAtiva.DividaAtivaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_O_Mesmo_Possuir_Um_Boleto_Pendente_Nao_Vencido_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();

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
                .ComDataVencimento(Today.AddDays(-10))
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.Valor)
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

            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_O_Mesmo_Possuir_Um_Boleto_Com_Pagamento_Vencido_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();

            var boleto = BoletoBuilder
               .CriarUmNovoBoleto()
               .ComDataVencimento(Today.AddDays(-10))
               .ComValor(100)
               .ComBoletoID(1456)
               .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
               .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(Today.AddDays(-10))
                .ComExercicio(Today.Year)
                .ComPagamento(boleto.Valor)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(0)
                .ComPagamento(guia.Valor)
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

            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_O_Mesmo_Estiver_Pago_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();

            var boleto = BoletoBuilder
               .CriarUmNovoBoleto()
               .ComDataVencimento(Today.AddDays(-10))
               .ComValor(100)
               .ComBoletoID(1456)
               .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
               .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(Today.AddDays(-10))
                .ComExercicio(Today.Year)
                .ComPagamento(boleto.Valor)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(0)
                .ComPagamento(guia.Valor)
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

            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_O_Mesmo_Estiver_PAGO_EM_CARTÓRIO_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();

            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_O_Mesmo_Estiver_PAGO_EM_JUÍZO_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();

            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_O_Mesmo_Estiver_PARCELADO_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();

            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PARCELADO;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_Que_Satisfaça_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_O_Mesmo_Possuir_Um_Boleto_Pendente_Vencido_Retornar_Sucesso()
        {
            var dividaAtiva = DividaAtivaValida();

            var boleto = BoletoBuilder
               .CriarUmNovoBoleto()
               .ComDataVencimento(Today.AddDays(-10))
               .ComValor(100)
               .ComBoletoID(1456)
               .ComSituacao(ESituacaoBoleto.PENDENTE)
               .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(Today.AddDays(-10))
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.Valor)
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

            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_A_Situação_Do_Deve_Ser_AGUARDANDO_PRAZO_CADIN()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_A_Acao_Do_Último_Histórico_Deve_Ser_CADIN()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.CADIN, dividaAtiva.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_A_Ultima_Cobrança_Valida_Deve_Ser_CADIN()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoCobrancaDividaAtiva.CADIN, dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID);
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_A_Data_De_Envio_Deve_Ser_Hoje()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, dividaAtiva.DividaAtivaCobrancaValida.CADIN.DataEnvio.Value.Date);
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_Deve_Possuir_Vinculo_De_Postagem()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.CADIN.ProcessoAdmPostagem != null);
        }

        [Test]
        public void Ao_Enviar_Um_Processo_De_Dívida_Ativa_Para_O_CADIN_A_Cobrança_Deve_Possuir_Memoria_De_Calculo()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.Enviar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Any());
        }

        private DividaAtiva DividaAtivaValida()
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
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComDataEmissao(Today)
                .ComDataEnvioProtesto(Today.AddDays(-1))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComCertidaoDividaAtiva(cda)
                .ComValor(100)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var auto = DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .ComValorDevido(500)
                .ComValorOriginal(450)
                .ComDataAutuacao(Today.AddYears(-2))
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(cobranca)
                .ComDividaAtivaAI(auto)
                .AdicionarCobranca(cobranca)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
        }
    }
}