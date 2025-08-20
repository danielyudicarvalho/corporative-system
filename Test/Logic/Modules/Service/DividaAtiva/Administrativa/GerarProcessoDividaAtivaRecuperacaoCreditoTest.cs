namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public class GerarProcessoDividaAtivaRecuperacaoCreditoTest : BaseServiceTest
    {
        private readonly IGerarProcessoDividaAtivaRecuperacaoCreditoService service;
        private readonly Mock<IDividaAtivaRepository> repository;
        private readonly Mock<IRecuperacaoCreditoRepository> recuperacaoCreditoRepository;
        private readonly Mock<IReceberProcessoAdministrativoService> receberProcessoAdmService;
        private readonly Mock<IINPCService> inpcService;
        private readonly Mock<ICriterioCobrancaRepository> criterioCobrancaRepository;

        public GerarProcessoDividaAtivaRecuperacaoCreditoTest()
        {
            _usuarioLogado.PessoaAreas.Clear();
            _usuarioLogado.PessoaAreas.Add(new PessoaArea { AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA, PessoaID = _usuarioLogado.PessoaID });

            repository = new Mock<IDividaAtivaRepository>();
            recuperacaoCreditoRepository = new Mock<IRecuperacaoCreditoRepository>();
            receberProcessoAdmService = new Mock<IReceberProcessoAdministrativoService>();
            inpcService = new Mock<IINPCService>();
            criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();

            repository.Setup(x => x.Inserir(It.IsAny<DividaAtiva>())).Returns(true);
            receberProcessoAdmService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo());

            service = new GerarProcessoDividaAtivaRecuperacaoCreditoService(recuperacaoCreditoRepository.Object, repository.Object, receberProcessoAdmService.Object, inpcService.Object, criterioCobrancaRepository.Object);
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_Não_For_Possível_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_A_Situação_Do_Processo_ADM_Não_For_ATIVA_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_O_Usuario_Não_Pertencer_A_Area_Atual_Do_Processo_ADM_Não_For_ATIVA_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.ProcessoAdministrativo.AreaAtualID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_A_Situação_Não_For_ENCAMINHAR_PARA_DÍVIDA_ATIVA_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.SituacaoValorID = ESituacaoRecuperacaoCredito.ATIVA;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_O_ProcessoADM_ID_For_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.ProcessoAdministrativoID = 0;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_Não_Possuir_Numero_Do_Termo_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.ProcessoAdministrativo.Protocolo = null;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_Não_Possuir_O_Valor_Original_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.ValorTotalDevido = 0;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_Não_Possuir_O_Valor_Devido_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.Parcelas.First().Valor = 0;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_Não_Possuir_Data_Do_Termo_Inicial_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.ObterParcelasAtivasSemPagamento().First().DataVencimento = DateTime.MinValue;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_Não_Possuir_Data_Prescricao_Inicial_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.ObterParcelasAtivasSemPagamento().First().DataVencimento = DateTime.MinValue;

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_E_Não_Possuir_Parcelas_Sem_Pagamento_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            foreach (var parcela in dividaBD.Parcelas)
            {
                parcela.DataPagamento = DateTime.Now;
                parcela.ValorPago = 2000;
            }

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_De_Dívida_Ativa_Na_Fase_Executiva_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterRCValida();
            dividaBD.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Dívida_Ativa;

            var dividaRC = RecuperacaoCreditoDividaAtivaBuilder.CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComFaseDividaAtiva(EFaseDividaAtiva.Executiva)
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();
            dividaBD.DividasAtivas.Add(dividaRC);


            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Profissional_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = ObterRCValida();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRestricaoValida(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            recuperacaoCredito.Pessoa = profissional;
            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoCredito);

            var divida = service.Gerar(recuperacaoCredito.RecuperacaoCreditoID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_A_Empresa_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = ObterRCValida();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComRestricaoValida(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            recuperacaoCredito.Pessoa = empresa;
            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoCredito);

            var divida = service.Gerar(recuperacaoCredito.RecuperacaoCreditoID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_De_Dívida_Ativa_Na_Fase_Administrativa_Retornar_Sucesso()
        {
            var dividaBD = ObterRCValida();
            dividaBD.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Dívida_Ativa;

            var dividaRC = RecuperacaoCreditoDividaAtivaBuilder.CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();
            dividaBD.DividasAtivas.Add(dividaRC);


            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_Que_Satisfaca_Todas_Regras_do_Negocio_Retornar_Sucesso()
        {
            var dividaBD = ObterRCValida();

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_O_Tipo_Da_Dívida_Deve_Ser_Termo_de_Confissão()
        {
            var dividaBD = ObterRCValida();

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProcessoDividaAtiva.Termo_de_Confissão, divida.TipoProcessoValorID);
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_O_Objeto_DividaAtivaTCRescindido_Deve_EstarPreenchido()
        {
            var dividaBD = ObterRCValida();

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.TermoConfissaoRescindido != null);
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_O_Objeto_DividaAtivaTCRescindido_Deve_Possuir_Parcela_Ativa()
        {
            var dividaBD = ObterRCValida();

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.TermoConfissaoRescindido.ParcelasAtivas.Any());
        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_A_Data_Inicial_Deve_Ser_A_Menor_Data_Da_Parcela_Nao_Paga()
        {
            var dividaBD = ObterRCValida();

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(divida.TermoConfissaoRescindido.ParcelasAtivas.Min(x=>x.DataVencimento),divida.TermoConfissaoRescindido.DataTermoInicial);

        }

        [Test]
        public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_O_Valor_Devido_Deve_Corresponder_A_Somatoria_Das_Parcelas_Nao_Pagas()
        {
            var dividaBD = ObterRCValida();

            recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(divida.TermoConfissaoRescindido.ParcelasAtivas.Sum(x => x.Valor), divida.TermoConfissaoRescindido.ValorDevido);

        }
        //[Test]
        //public void Ao_Gerar_Uma_Dívida_Recuperação_Crédito_Que_Satisfaca_Todas_Regras_do_Negocio_Nao_Deve_Possuir_O_ValorMulta_E_TermoConfissao()
        //{
        //    var dividaBD = ObterRCValida();

        //    recuperacaoCreditoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

        //    var divida = service.Gerar(1, _usuarioLogado);

        //    Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        //    Assert.IsNull(divida.TermoConfissaoRescindido.DividaAtivaTermoConfissaoID);
        //    Assert.IsNull(divida.TermoConfissaoRescindido.ValorMulta);
        //}

        private RecuperacaoCredito ObterRCValida()
        {
            var vencimento = DateTime.Today.AddDays(-20);
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(2000)
                .ComDataVencimento(vencimento)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(2000)
                .ComBoleto(boleto)
                .ComDataVencimento(vencimento)
                .ComNumeroDeParcela(1)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(2000)
                .ComDataVencimento(vencimento)
                .AdicionarGuia(guia)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo("123456")
                .ComTipoProtocolo(ETipoProtocolo.Processo_Administrativo)
                .Criar();
            var processoADM = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(5)
                .ComProtocolo(protocolo)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(EArea.ÁREA_DE_DÍVIDA_ATIVA)
                .Criar();
            var processoAdmDoc = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComDataAssinatura(DateTime.Today.AddDays(-180))
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComNumeroParcela(1)
                .ComValor(2000)
                .ComBoleto(boleto)
                .ComDataVencimento(vencimento)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .Criar();

            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComValorDevido(2000)
                .ComValorTotalDevido(2000)
                .ComTotalParcelas(1)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComProcessoAdministrativo(processoADM)
                .ComSituacao(ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoAdmDocumento(processoAdmDoc)
                .AdicionarParcela(parcela)
                .ComTitulo(titulo)
                .ComPessoa(pessoa)
                .Criar();
        }
    }
}