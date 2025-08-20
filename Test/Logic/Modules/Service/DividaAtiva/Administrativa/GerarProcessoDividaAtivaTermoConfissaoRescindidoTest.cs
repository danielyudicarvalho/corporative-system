namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public class GerarProcessoDividaAtivaTermoConfissaoRescindidoTest : BaseServiceTest
    {
        private readonly IGerarProcessoDividaAtivaTermoConfissaoService service;
        private readonly Mock<IDividaAtivaRepository> repository;
        private readonly Mock<IDividaAtivaTermoConfissaoRepository> termoConfissaoRepository;
        private readonly Mock<IReceberProcessoAdministrativoService> receberProcessoAdmService;
        private readonly Mock<IINPCService> inpcService;
        private readonly Mock<ICriterioCobrancaRepository> criterioCobrancaRepository;

        public GerarProcessoDividaAtivaTermoConfissaoRescindidoTest()
        {
            _usuarioLogado.PessoaAreas.Clear();
            _usuarioLogado.PessoaAreas.Add(new PessoaArea { AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA, PessoaID = _usuarioLogado.PessoaID });

            repository = new Mock<IDividaAtivaRepository>();
            termoConfissaoRepository = new Mock<IDividaAtivaTermoConfissaoRepository>();
            receberProcessoAdmService = new Mock<IReceberProcessoAdministrativoService>();
            inpcService = new Mock<IINPCService>();
            criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();

            receberProcessoAdmService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo());
            repository.Setup(x => x.Inserir(It.IsAny<DividaAtiva>())).Returns(true);

            service = new GerarProcessoDividaAtivaTermoConfissaoService(repository.Object, receberProcessoAdmService.Object, inpcService.Object, criterioCobrancaRepository.Object, termoConfissaoRepository.Object);
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_Não_For_Possível_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_A_Situação_Do_Processo_ADM_Não_For_ATIVA_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_O_Usuario_Não_Pertencer_A_Area_Atual_Do_Processo_ADM_Não_For_ATIVA_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.ProcessoAdministrativo.AreaAtualID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_A_Situação_Não_For_RESCINDIDO_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_O_ProcessoADM_ID_For_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.ProcessoAdministrativoID = 0;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_Não_Possuir_Numero_Do_Termo_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.Numero = null;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_Não_Possuir_O_Valor_Original_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.Valor = 0;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_Não_Possuir_O_Valor_Devido_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.Parcelas.Last().Valor = 0;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_Não_Possuir_Data_Do_Termo_Inicial_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
             dividaBD.ObterParcelasAtivasSemPagamento().First().DataVencimento = DateTime.MinValue;

             termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_Não_Possuir_Data_Prescricao_Inicial_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.ObterParcelasAtivasSemPagamento().First().DataVencimento = DateTime.MinValue;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_E_Não_Possuir_Parcelas_Sem_Pagamento_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            foreach (var parcela in dividaBD.Parcelas)
            {
                parcela.DataPagamento = DateTime.Now;
                parcela.ValorPago = 2000;
                parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
            }

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_De_Divida_Ativa_Na_Fase_Executiva_Retornar_Quebra_De_Regra()
        {
            var dividaBD = ObterTermoValido();
            dividaBD.PagamentosAtivos.First().ControlesDePagamentos.First().Cobranca.Dividas.First().FaseValorID = EFaseDividaAtiva.Executiva;

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Profissional_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var termoConfissao = ObterTermoValido();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRestricaoValida(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            termoConfissao.PessoaInteressado = profissional;
            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoConfissao);

            var divida = service.Gerar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_A_Empresa_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var termoConfissao = ObterTermoValido();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComRestricaoValida(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            termoConfissao.PessoaInteressado = empresa;
            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoConfissao);

            var divida = service.Gerar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_De_Divida_Ativa_Na_Fase_Administrativa_Retornar_Sucesso()
        {
            var dividaBD = ObterTermoValido();

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_Que_Satisfaca_Todas_Regras_do_Negócio_Retornar_Sucesso()
        {
            var dividaBD = ObterTermoValido();

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_O_Tipo_Da_Divida_Deve_Ser_Termo_de_Confissão()
        {
            var dividaBD = ObterTermoValido();

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProcessoDividaAtiva.Termo_de_Confissão, divida.TipoProcessoValorID);
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_O_Objeto_DividaAtivaTCRescindido_Deve_EstarPreenchido()
        {
            var dividaBD = ObterTermoValido();

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.TermoConfissaoRescindido != null);
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_O_Objeto_DividaAtivaTCRescindido_Deve_Possuir_Parcela_Ativa()
        {
            var dividaBD = ObterTermoValido();

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.TermoConfissaoRescindido.ParcelasAtivas.Any());
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_A_Data_Do_Termo_Inicial_Deve_Corresponder_A_Menor_Data_De_Vencimento_Da_Parcela_Nao_Paga()
        {
            var dividaBD = ObterTermoValido();

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.TermoConfissaoRescindido.ParcelasAtivas.Any());
            Assert.AreEqual(divida.TermoConfissaoRescindido.DataTermoInicial,divida.TermoConfissaoRescindido.ParcelasAtivas.Min(x=>x.DataVencimento));
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_O_Valor_Devido_Deve_Corresponder_A_Somatoria_Das_Parcelas_Nao_Pagas()
        {
            var dividaBD = ObterTermoValido();

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.TermoConfissaoRescindido.ParcelasAtivas.Any());
            Assert.AreEqual(divida.TermoConfissaoRescindido.ValorDevido, divida.TermoConfissaoRescindido.ParcelasAtivas.Sum(x => x.Valor));
        }

        [Test]
        public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_O_Financeiro_Nao_Pago_Deve_Ser_Cancelado()
        {
            var dividaBD = ObterTermoValido();

            termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.Gerar(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(dividaBD.PagamentosAtivos.First().Titulo.Guias.Any(x => x.SituacaoValorID == ESituacaoGuia.CANCELADO));
        }

        //[Test]
        //public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_De_Divida_Ativa_Na_Fase_Administrativa_Com_PercentualMultaDescumprimento_Sem_Calendario_Retornar_Quebra_De_Regra()
        //{
        //    var dividaBD = ObterTermoValido();
        //    dividaBD.PagamentosAtivos.First().ControlesDePagamentos.First().Cobranca.Dividas.First().FaseValorID = EFaseDividaAtiva.Administrativa;
        //    dividaBD.PercentualMultaDescumprimento = 5;
        //    dividaBD.CalendarioID = null;

        //    termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

        //    var divida = service.Gerar(1, _usuarioLogado);

        //    Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Gerar_Uma_Divida_Termo_Confissao_Rescindido_De_Divida_Ativa_Na_Fase_Administrativa_Com_Calendario_E_Sem_PercentualMultaDescumprimento_Retornar_Quebra_De_Regra()
        //{
        //    var dividaBD = ObterTermoValido();
        //    dividaBD.PagamentosAtivos.First().ControlesDePagamentos.First().Cobranca.Dividas.First().FaseValorID = EFaseDividaAtiva.Administrativa;
        //    dividaBD.PercentualMultaDescumprimento = null;
        //    dividaBD.CalendarioID = 1;

        //    termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

        //    var divida = service.Gerar(1, _usuarioLogado);

        //    Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Gerar_Uma_Divida_Termo_Confissao_Rescindido_De_Divida_Ativa_Na_Fase_Administrativa_Com_PercentualMultaDescumprimento_E_Calendario_O_Valor_Devido_Deve_Corresponder_A_Somatoria_Das_Parcelas_Nao_Pagas_Mais_O_ValorMulta()
        //{
        //    var dividaBD = ObterTermoValido();
        //    dividaBD.PagamentosAtivos.First().ControlesDePagamentos.First().Cobranca.Dividas.First().FaseValorID = EFaseDividaAtiva.Administrativa;
        //    dividaBD.PercentualMultaDescumprimento = 5;
        //    dividaBD.CalendarioID = 1;

        //    termoConfissaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

        //    var divida = service.Gerar(1, _usuarioLogado);

        //    var valorDevido = divida.TermoConfissaoRescindido.ParcelasAtivas.Sum(x => x.Valor);
        //    valorDevido += (decimal)divida.TermoConfissaoRescindido.ValorMulta;

        //    Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        //    Assert.True(divida.TermoConfissaoRescindido.ParcelasAtivas.Any());
        //    Assert.AreEqual(divida.TermoConfissaoRescindido.ValorDevido, valorDevido);
        //}

        private DividaAtivaTermoConfissao ObterTermoValido()
        {
            var interessado = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj(_usuarioLogado.CPF)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var termo = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(100)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO)
                .ComNumero("T25015587")
                .ComDataEmissao(DateTime.Today.AddYears(-1))
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(5)
                    .ComProtocolo(ProtocoloBuilder
                        .CriarUmNovoProtocolo()
                        .ComNumeroProtocolo("123456")
                        .ComTipoProtocolo(ETipoProtocolo.Processo_Administrativo)
                        .Criar())
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComAreaAtualID(EArea.ÁREA_DE_DÍVIDA_ATIVA)
                    .Criar())
                .ComDocumentoTermoConfissao(ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .ComDataAssinatura(DateTime.Today.AddDays(-180))
                    .Criar())
                .AdicionarCobrancaPagamento(DividaAtivaCobrancaPagamentoBuilder
                    .CriarUmaNovaDividaAtivaCobrancaPagamento()
                    .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                    .AdicionarControlePagamento(DividaAtivaCobrancaControlePagamentoBuilder
                        .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                        .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                        .ComCobranca(
                   DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .Criar())
                    .Criar()).Criar())
                    .ComUsuarioCadastroID(15)
                    .ComDataCadastro(DateTime.Today)
                    .Criar())
                .AdicionarParcela(ObterParcelaPorNumero(1))
                .AdicionarParcela(ObterParcelaPorNumero(2))
                .AdicionarParcela(ObterParcelaPorNumero(3))
                .AdicionarParcela(ObterParcelaPorNumero(4))
                .AdicionarParcela(ObterParcelaPorNumero(5))
                .ComQuantidadeParcela(5)
                .ComPessoaInteressado(interessado)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            termo.Pagamentos.First().Titulo = titulo;


            foreach (var parcela in termo.Parcelas)
            {
                if (parcela.Numero == 1)
                {
                    parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                    parcela.ValorPago = parcela.Valor;
                    parcela.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                    titulo.DataVencimento = parcela.DataVencimento;
                }

                foreach (var parcelaGuia in parcela.Guias)
                    titulo.Guias.Add(parcelaGuia);
            }

            titulo.TotalParcelas = termo.Parcelas.Count;
            titulo.Valor = termo.Parcelas.Sum(x => x.Valor);
            termo.Valor = titulo.Valor;

            return termo;
        }
        private DividaAtivaTermoConfissaoParcela ObterParcelaPorNumero(int numero)
        {

            var vencimento = DateTime.Today.AddMonths(-numero);

            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComGuiaID(numero)
                .ComValor(150)
                .ComBoleto(BoletoBuilder
                    .CriarUmNovoBoleto()
                    .ComBoletoID(numero)
                    .ComValor(150)
                    .ComDataVencimento(vencimento)
                    .ComSituacao(ESituacaoBoleto.PENDENTE)
                    .Criar())
                .ComDataVencimento(vencimento)
                .ComNumeroDeParcela(numero)
                .Criar();

            return DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComDividaAtivaTermoConfissaoParcelaID(numero)
                .ComNumero(numero)
                .ComValor(150)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComDataVencimento(vencimento)
                .ComDataCadastro(vencimento.AddMonths(-numero))
                .ComUsuarioCadastroID(numero)
                .ComBoleto(guia.Boleto)
                .AdicionarGuia(guia)
                .Criar();

        }
    }
}