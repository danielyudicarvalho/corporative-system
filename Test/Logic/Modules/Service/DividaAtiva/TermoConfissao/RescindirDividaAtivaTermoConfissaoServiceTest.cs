namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao
{
    using Builders.Administracao;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Services.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    using Test.Logic.Builders.DividaAtiva.Executiva;

    [TestFixture]
    public class RescindirDividaAtivaTermoConfissaoServiceTest
    {
        private readonly IRescindirDividaAtivaTermoConfissaoService _service;
        private readonly Mock<IDividaAtivaTermoConfissaoRepository> _repository;
        private readonly UsuarioLogado _usuarioLogado;

        public RescindirDividaAtivaTermoConfissaoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "74243246599", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 99, Nome = "Teste", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 10, Area = new Area { Descricao = "Área" } } } };
            _repository = new Mock<IDividaAtivaTermoConfissaoRepository>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtivaTermoConfissao>())).Returns(true);

            _service = new RescindirDividaAtivaTermoConfissaoService(_repository.Object);
        }

        [Test]
        public void Dada_Termo_De_Confissão_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Rescindir_Termo_De_Confissão()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtivaTermoConfissao = _service.Rescindir(1, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rescindir_Em_Que_O_Termo_De_Confissão_Não_Esteja_Com_A_Situação_Ativo_Não_Deve_Permitir_Rescindir_Termo_De_Confissão()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rescindir_Em_Que_O_Processo_Administrativo_Da_Dívida_Ativa_Não_Esteja_Ativo_Não_Deve_Permitir_Rescindir_Termo_De_Confissão()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rescindir_Em_Que_O_Termo_De_Confissão_Não_Possua_Parcela_Vencida_Não_Deve_Permitir_Rescindir_Termo_De_Confissão()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.ParcelasAtivas.ToList().ForEach(parcela =>
            {
                if (parcela.DataVencimento < Today) parcela.DataVencimento = Today.AddDays(1);
            });
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rescindir_Em_Que_O_Termo_De_Confissão_Não_Possua_Parcela_Vencida_Em_Aberto_Não_Deve_Permitir_Rescindir_Termo_De_Confissão()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.ParcelasAtivas.ToList().ForEach(parcela =>
            {
                if (parcela.DataVencimento >= Today) return;

                parcela.DataPagamento = parcela.DataVencimento;
                parcela.ValorPago = parcela.Valor;
            });
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Rescindir_Um_Termo_De_Confissão_E_Nao_Tiver_Nenhuma_Parcela_Paga_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var retorno = dividaAtivaTermoConfissao;
            foreach (var parcela in retorno.ParcelasAtivas)
            {
                parcela.DataPagamento = null;
                parcela.ValorPago = 0;
            }
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(retorno);
            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);
            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Rescindir_Um_Termo_De_Confissão_E_O_Mesmo_Possuir_Um_Boleto_Que_Nao_Esta_Vencido_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.ParcelasAtivas.First(x => x.ParcelaEstaAtrasada).Boleto.DataVencimento = Today;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Rescindir_Um_Termo_De_Confissão_A_Situacao_Do_Mesmo_Deve_Ficar_Como_Rescindida()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO,dividaAtivaTermoConfissao.SituacaoValorID);
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO, dividaAtivaTermoConfissao.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(EAcaoDividaAtivaTermoConfissao.Rescindido, dividaAtivaTermoConfissao.Historicos.Last().AcaoValorID);

        }

        [Test]
        public void Ao_Rescindir_Um_Termo_Digital_De_Execucao_Fiscal_Os_Campo_De_Cobranca_Valida_Na_Execucao_Devem_Ser_Limpos()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.MemoriasPagamentoExecucaoFiscal.Add(
                DividaAtivaCobrancaExecFiscMemoriaPagBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()                
                .ComDividaAtivaCobrancaExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscalBuilder
                    .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                    .ComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                    .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder
                                            .CriarUmaNovaDividaAtivaCobranca()
                                            .ComDividaAtivaCobrancaID(66)
                                            .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)
                                            .ComControlePagamento(DividaAtivaCobrancaControlePagamentoBuilder
                                                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                                                .ComDividaAtivaCobrancaControlePagamentoID(152)
                                                .Criar())
                                            .Criar())
                    .Criar())
                .Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(null, dividaAtivaTermoConfissao.MemoriasPagamentoExecucaoFiscal.First().ExecucaoFiscal.DividaAtivaCobranca.SituacaoPagamentoValorID);
            Assert.AreEqual(null, dividaAtivaTermoConfissao.MemoriasPagamentoExecucaoFiscal.First().ExecucaoFiscal.DividaAtivaCobranca.DividaAtivaCobrancaControlePagamentoValidoID);
            Assert.AreEqual(Today, dividaAtivaTermoConfissao.MemoriasPagamentoExecucaoFiscal.First().ExecucaoFiscal.DividaAtivaCobranca.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtivaTermoConfissao.MemoriasPagamentoExecucaoFiscal.First().ExecucaoFiscal.DividaAtivaCobranca.UsuarioAtualizacaoID);

        }


        [Test]
        public void Ao_Rescindir_Um_Termo_Fisico_De_Execucao_Fiscal_Os_Campo_De_Cobranca_Valida_Na_Execucao_Devem_Ser_Limpos()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();


            dividaAtivaTermoConfissao.Pagamentos.Add(DividaAtivaCobrancaPagamentoBuilder
                    .CriarUmaNovaDividaAtivaCobrancaPagamento()
                    .ComDividaAtivaCobrancaPagamentoID(23)
                    .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                    .AdicionarControlePagamento(DividaAtivaCobrancaControlePagamentoBuilder
                                                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                                                .ComDividaAtivaCobrancaControlePagamentoID(152)
                                                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                                                 .ComCobranca(DividaAtivaCobrancaBuilder
                                                        .CriarUmaNovaDividaAtivaCobranca()
                                                        .ComDividaAtivaCobrancaID(66)
                                                        .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)
                                                        .ComExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscalBuilder
                                                                            .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                                                                            .ComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                                                                            .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder
                                                                                                    .CriarUmaNovaDividaAtivaCobranca()
                                                                                                    .ComDividaAtivaCobrancaID(66)
                                                                                                    .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)
                                                                                                    .ComControlePagamento(DividaAtivaCobrancaControlePagamentoBuilder
                                                                                                        .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                                                                                                        .ComDividaAtivaCobrancaControlePagamentoID(152)
                                                                                                        .Criar())
                                                                                                    .Criar())
                                                                            .Criar())
                                                        .Criar())
                                                .Criar())                                        
                    .Criar());
           

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            dividaAtivaTermoConfissao = _service.Rescindir(dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(null, dividaAtivaTermoConfissao.Pagamentos.Last().ControlesDePagamentos.Last().Cobranca.ExecucaoFiscal.DividaAtivaCobranca.SituacaoPagamentoValorID);
            Assert.AreEqual(null, dividaAtivaTermoConfissao.Pagamentos.Last().ControlesDePagamentos.Last().Cobranca.ExecucaoFiscal.DividaAtivaCobranca.DividaAtivaCobrancaControlePagamentoValidoID);
            Assert.AreEqual(Today, dividaAtivaTermoConfissao.Pagamentos.Last().ControlesDePagamentos.Last().Cobranca.ExecucaoFiscal.DividaAtivaCobranca.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtivaTermoConfissao.Pagamentos.Last().ControlesDePagamentos.Last().Cobranca.ExecucaoFiscal.DividaAtivaCobranca.UsuarioAtualizacaoID);

        }


        private DividaAtivaTermoConfissao TermoConfissaoValido()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var boleto1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-60))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(147852)
                .Criar();
            var boleto2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-30))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(1596)
                .Criar();
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComBoleto(boleto1)
                .ComValor(boleto1.Valor)
                .ComDataVencimento(boleto1.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComBoleto(boleto2)
                .ComValor(boleto2.Valor)
                .ComDataVencimento(boleto2.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .Criar();
            boleto1.Guias.Add(guia1);
            boleto2.Guias.Add(guia2);
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(boleto2.DataVencimento)
                .ComTituloID(1478525)
                .ComValor(boleto1.Valor + boleto2.Valor)
                .ComSaldo(boleto1.Valor + boleto2.Valor)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia1)
                .AdicionarGuia(guia2)
                .Criar();
            guia1.Titulo = titulo;
            guia1.TituloID = titulo.TituloID;
            guia2.Titulo = titulo;
            guia2.TituloID = titulo.TituloID;
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .AdicionarDividaAtiva(dividaAtiva)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComCobranca(cobranca)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .AdicionarControlePagamento(controlePagamento)
                .Criar();
            var parcela1 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(1)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComBoleto(boleto1)
                .ComValor(boleto1.Valor)
                .ComDataVencimento(boleto1.DataVencimento)
                .ComDataPagamento(Today)
                .ComValorPago(boleto1.Valor)
                .Criar();
            var parcela2 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(2)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComBoleto(boleto2)
                .ComValor(boleto2.Valor)
                .ComDataVencimento(boleto2.DataVencimento)
                .Criar();
            var termoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar())
                .ComTotalParcelasPagas(2)
                .ComValor(parcela1.Valor + parcela2.Valor)
                .AdicionarCobrancaPagamento(cobrancaPagamento)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .Criar();

            cobrancaPagamento.DividaAtivaTermoConfissao = termoConfissao;
            cobrancaPagamento.DividaAtivaTermoConfissaoID = termoConfissao.DividaAtivaTermoConfissaoID;
            controlePagamento.Pagamento = cobrancaPagamento;
            controlePagamento.DividaAtivaCobrancaPagamentoID = cobrancaPagamento.DividaAtivaCobrancaPagamentoID;
            parcela1.TermoConfissao = termoConfissao;
            parcela1.DividaAtivaTermoConfissaoID = termoConfissao.DividaAtivaTermoConfissaoID;
            parcela2.TermoConfissao = termoConfissao;
            parcela2.DividaAtivaTermoConfissaoID = termoConfissao.DividaAtivaTermoConfissaoID;
            return termoConfissao;
        }
    }
}