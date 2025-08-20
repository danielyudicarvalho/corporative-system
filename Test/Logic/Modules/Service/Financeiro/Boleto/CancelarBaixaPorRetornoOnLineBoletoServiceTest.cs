namespace Test.Logic.Modules.Service.Financeiro.Boleto
{
    using System.Linq;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaJuridica;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Financeiro.Boleto;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using static System.DateTime;

    [TestFixture]
    public  class CancelarBaixaPorRetornoOnLineBoletoServiceTest
    {

        private readonly IBoletoService service;
        private readonly Mock<IBoletoRepository> repository;
        private readonly Mock<IFeriadoRepository> feriadoRepository;
        private readonly Mock<ICaixaRepository> caixaRepository;
        private readonly Mock<IINPCService> inpcService;
        private readonly Mock<ICriterioCobrancaRepository> criterioRepository;
        private readonly Mock<ITituloFinanceiroRepository> tituloRepository;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado{UsuarioID =  99};
        private const int  boletoID = 10;

        public CancelarBaixaPorRetornoOnLineBoletoServiceTest()
        {
            repository = new Mock<IBoletoRepository>();
            feriadoRepository = new Mock<IFeriadoRepository>();
            caixaRepository = new Mock<ICaixaRepository>();
            inpcService = new Mock<IINPCService>();
            criterioRepository = new Mock<ICriterioCobrancaRepository>();
            tituloRepository = new Mock<ITituloFinanceiroRepository>();

            repository.Setup(x => x.Atualizar(It.IsAny<Boleto>())).Returns(true);

            service = new BoletoService(repository.Object,caixaRepository.Object,feriadoRepository.Object,inpcService.Object,tituloRepository.Object,criterioRepository.Object);
        }

        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_E_Nao_Encontrar_O_Boleto_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.False(boleto.EhValido,boleto.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_E_O_Boleto_Nao_Estiver_Com_A_Situacao_BAIXADO_POR_RETORNO_ONLINE_Retornar_Quebra_De_Regra()
        {
            var boletoBD = BoletoValido();
            boletoBD.SituacaoValorID = ESituacaoBoleto.PENDENTE;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(boletoBD);

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_E_O_Boleto_Ja_Possuir_Baixa_Por_Retorno_Automatico_Retornar_Quebra_De_Regra()
        {
            var boletoBD = BoletoValido();
            boletoBD.GuiasAtivas.First().Movimentos.Add(TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComTipoMovimentoTitulo(ETipoMovimentoTitulo.Crédito)
                .ComValor(100)
                .ComTarifa(2)
                .ComGuiaID(10)
                .ComValorParticionadoCrea(75)
                .ComCaixaID(1)
                .ComCreditoPlanoContasContabilID(1)
                .ComDebitoPlanoContasContabilID(2)
                .ComDataCadastro(Now.AddDays(-3))
                .ComDataCredito(Today.AddDays(-1))
                .ComDataPagamento(Today.AddDays(-1))
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComUsuarioCadastroID(5)
                .Criar());


            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(boletoBD);

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_E_O_Boleto_Nao_Possuir_Movimento_De_Baixa_Retornar_Quebra_De_Regra()
        {
            var boletoBD = BoletoValido();
            boletoBD.GuiasAtivas.ToList().ForEach(g=>g.Movimentos.Clear());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(boletoBD);

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_E_A__Data_Da_Baixa_Nao_For_Memor_Que_Dois_Dias_Retornar_Quebra_De_Regra()
        {
            var boletoBD = BoletoValido();
            boletoBD.GuiasAtivas.ToList().ForEach(g => g.Movimentos.First().DataCadastro = Today.AddDays(-1));

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(boletoBD);

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var boletoBD = BoletoValido();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(boletoBD);

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_A_Situacao_Do_Boleto_Deve_Ser_Pendente()
        {
            var boletoBD = BoletoValido();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(boletoBD);

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.PENDENTE,boleto.SituacaoValorID);
        }

        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_A_O_Saldo_Do_Titulo_Deve_Ser_Estornado()
        {
            var boletoBD = BoletoValido();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(boletoBD);

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.GuiasAtivas.First().Titulo.Saldo > 0);
        }


        [Test]
        public void Ao_Cancelar_A_Baixa_Por_Retoron_On_Line_As_Guias_Ativas_Devem_Possuir_Movimento_De_Estorno()
        {
            var boletoBD = BoletoValido();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(boletoBD);

            var boleto = service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.GuiasAtivas.All(t=>t.Titulo.Movimentos.Any(x=>x.TipoMovimentoTituloValorID== ETipoMovimentoTitulo.Débito 
                                                                             && x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)));
        }

        private Boleto BoletoValido()
        {
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComNome("Pagador")
                .ComCpfCnpj("15786315479")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(boletoID)
                .ComDataVencimento(Today.AddMonths(1))
                .ComDataDocumento(Today.AddDays(-10))
                .ComValor(157.58M)
                .ComSituacao(ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE)
                .ComNossoNumero("140000000005180282")
                .ComPagadorPessoa(pagador)
                .Criar();
            var pessoaJuridicaCrea = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComPessoaID((int)EPessoaJuridicaGrupoParticionamento.CREA_MS)
                .ComNome(EPessoaJuridicaGrupoParticionamento.CREA_MS.Descricao())
                .Criar();
            var itemGrupoParticionamento = ItemGrupoParticionamentoBuilder
                .CriarUmNovoItemGrupoParticionamento()
                .ComPorcentagem(85)
                .ComSituacao(ESituacao.ATIVO)
                .ComItemGrupoParticionamentoID(157)
                .ComPessoaJuridica(pessoaJuridicaCrea)
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComGrupoParticionamentoID(159)
                .ComNome("Grupo")
                .AdicionarItemGrupoParticionamento(itemGrupoParticionamento)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComGrupoParticionamento(grupoParticionamento)
                .ComNaturezaFinanceiraID(1574)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(10)
                .ComBoleto(boleto)
                .ComNumeroDeParcela(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComValor(100)
                .AdicionarMovimento(TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComTipoMovimentoTitulo(ETipoMovimentoTitulo.Crédito)
                    .ComValor(100)
                    .ComTarifa(2)
                    .ComGuiaID(10)
                    .ComValorParticionadoCrea(75)
                    .ComCaixaID(1)
                    .ComCreditoPlanoContasContabilID(1)
                    .ComDebitoPlanoContasContabilID(2)
                    .ComDataCadastro(Now.AddDays(-3))
                    .ComDataCredito(Today.AddDays(-1))
                    .ComDataPagamento(Today.AddDays(-1))
                    .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                    .ComUsuarioCadastroID(5)
                    .Criar()
                )
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(20)
                .ComBoleto(boleto)
                .ComNumeroDeParcela(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(57.58M)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .AdicionarMovimento(TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComTipoMovimentoTitulo(ETipoMovimentoTitulo.Crédito)
                    .ComValor(57.58M)
                    .ComTarifa(2)
                    .ComGuiaID(20)
                    .ComValorParticionadoCrea(47)
                    .ComCaixaID(1)
                    .ComCreditoPlanoContasContabilID(1)
                    .ComDebitoPlanoContasContabilID(2)
                    .ComDataCadastro(Now.AddDays(-3))
                    .ComDataCredito(Today.AddDays(-1))
                    .ComDataPagamento(Today.AddDays(-1))
                    .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                    .ComUsuarioCadastroID(5)
                    .Criar()
                )
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComPessoa(pagador)
                .ComTotalDeParcelas(1)
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                
                .Criar();
            guia1.Titulo = titulo;
            guia1.TituloID = titulo.TituloID;
            boleto.Guias.Add(guia1);
            titulo.Guias.Add(guia1);
            guia2.Titulo = titulo;
            guia2.TituloID = titulo.TituloID;
            boleto.Guias.Add(guia2);
            titulo.Guias.Add(guia2);
            return boleto;
        }

    }
}
