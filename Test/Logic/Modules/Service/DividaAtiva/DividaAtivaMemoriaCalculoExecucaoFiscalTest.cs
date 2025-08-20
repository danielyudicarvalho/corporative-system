namespace Test.Logic.Modules.Service.DividaAtiva
{
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.DividaAtiva;
    using Test.Logic.Builders.DividaAtiva.Executiva;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Processo.Administrativo;
    using Test.Logic.Builders.DividaAtiva.Executiva.Acompanhamento;
    using static System.DateTime;
    public partial class DividaAtivaMemoriaCalculoTest
    {
        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Fiscal_E_A_Data_Da_Peticao_Inicial_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDataDistribuicao(Today.AddDays(-25))
                .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                            .ComValorDevido(10000)
                            .ComDataTermoInicial(Today.AddYears(-2))
                            .Criar())
                        .ComFase(EFaseDividaAtiva.Executiva)
                        .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                            .CriarUmNovoProcessoAdministrativo()
                            .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                .ComSituacao(ESituacao.ATIVO)
                                .ComCpfCnpj("11914238320")
                                .ComNome("Fulano de tal")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())
                .AdicionarMemoriaCalculoPagamento(DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                    .ComTermoDeConfissao(DividaAtivaTermoConfissaoBuilder.CriarUmaNovaDividaAtivaTermoConfissao()
                        .ComSituacao(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO)
                        .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                            .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                            .ComDataVencimento(DateTime.MinValue)
                            .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();


            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();


            var divida = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Fiscal_E_Nao_For_Possivel_Obter_O_Criterio_Cobranca_Retornar_Quebra_De_Regra()
        {
            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDataDistribuicao(Today.AddDays(-25))
                .ComDataPeticao(Today.AddDays(-25))
                .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                            .ComValorDevido(10000)
                            .ComDataTermoInicial(Today.AddYears(-2))
                            .Criar())
                        .ComFase(EFaseDividaAtiva.Executiva)
                        .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                            .CriarUmNovoProcessoAdministrativo()
                            .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                .ComSituacao(ESituacao.ATIVO)
                                .ComCpfCnpj("11914238320")
                                .ComNome("Fulano de tal")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();


            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));

            var divida = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Fiscal_E_O_INPC_Do_Periodo_Nao_For_Cadastrado_Retornar_Quebra_De_Regra()
        {
            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDataDistribuicao(Today.AddMonths(-3))
                .ComDataPeticao(Today.AddMonths(-3))
                .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                            .ComValorDevido(10000)
                            .ComDataTermoInicial(Today.AddYears(-2))
                            .Criar())
                        .ComFase(EFaseDividaAtiva.Executiva)
                        .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                            .CriarUmNovoProcessoAdministrativo()
                            .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                .ComSituacao(ESituacao.ATIVO)
                                .ComCpfCnpj("11914238320")
                                .ComNome("Fulano de tal")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();


            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(Enumerable.Empty<INPC>().ToList());
            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());

            var divida = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Fiscal_O_INPC_Deve_Ser_Calculado()
        {
            var dataInicio = Today.AddMonths(-3);

            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDataDistribuicao(dataInicio)
                .ComDataPeticao(dataInicio)
                .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                            .ComValorDevido(10000)
                            .ComDataTermoInicial(dataInicio)
                            .Criar())
                        .ComFase(EFaseDividaAtiva.Executiva)
                        .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                            .CriarUmNovoProcessoAdministrativo()
                            .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                .ComSituacao(ESituacao.ATIVO)
                                .ComCpfCnpj("11914238320")
                                .ComNome("Fulano de tal")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());

            var calculo = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.MemoriaCalculoAcao.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária));
        }

        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Fiscal_O_Jurus_Deve_Ser_Calculado()
        {
            var dataInicio = Today.AddMonths(-3);

            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDataDistribuicao(dataInicio)
                .ComDataPeticao(dataInicio)
                .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                            .ComValorDevido(10000)
                            .ComDataTermoInicial(dataInicio)
                            .Criar())
                        .ComFase(EFaseDividaAtiva.Executiva)
                        .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                            .CriarUmNovoProcessoAdministrativo()
                            .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                .ComSituacao(ESituacao.ATIVO)
                                .ComCpfCnpj("11914238320")
                                .ComNome("Fulano de tal")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());

            var calculo = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.MemoriaCalculoAcao.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros));
        }
        
        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Fiscal_E_Mesma_Possuir_Acompanhamento_Que_Deve_Gerar_Calculo_Os_Mesmos_Devem_Estar_Na_Memoria()
        {
            var dataInicio = Today.AddMonths(-3);

            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDataDistribuicao(dataInicio)
                .ComDataPeticao(dataInicio)
                .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                            .ComValorDevido(10000)
                            .ComDataTermoInicial(dataInicio)
                            .Criar())
                        .ComFase(EFaseDividaAtiva.Executiva)
                        .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                            .CriarUmNovoProcessoAdministrativo()
                            .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                .ComSituacao(ESituacao.ATIVO)
                                .ComCpfCnpj("11914238320")
                                .ComNome("Fulano de tal")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())

                .AdicionarAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                    .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                    .ComDividaAtivaExecucaoFiscalAcompanhamentoID(10)
                    .ComDataCadastro(Now.AddDays(-30))
                    .ComJustificativa("Teste")
                    .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                    .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                    .AdicionarItem(DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                        .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                        .ComDividaAtivaExecucaoFiscalAcompanhamentoItemID(20)
                        .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                        .ComDataCadastro(Now.AddDays(-30))
                        .ComTipo(ExecucaoFiscalAcompanhamentoTipoBuilder.CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                            .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                            .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                            .EntraNaGeracaoDaMemoriaCalculo()
                            .Criar())
                        .ComValor(100)
                        .Criar())
                    .Criar())
                .Criar();

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());

            var calculo = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.ItensAcompanhamento.Any());
            
        }

        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Fiscal_E_Mesma_Possuir_Acompanhamento_O_Valor_Original_Do_Acompanhamento_Deve_Estar_Na_Memoria_Final()
        {
            var dataInicio = Today.AddMonths(-3);

            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDataDistribuicao(dataInicio)
                .ComDataPeticao(dataInicio)
                .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                            .ComValorDevido(10000)
                            .ComDataTermoInicial(dataInicio)
                            .Criar())
                        .ComFase(EFaseDividaAtiva.Executiva)
                        .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                            .CriarUmNovoProcessoAdministrativo()
                            .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                .ComSituacao(ESituacao.ATIVO)
                                .ComCpfCnpj("11914238320")
                                .ComNome("Fulano de tal")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())

                .AdicionarAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                    .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                    .ComDividaAtivaExecucaoFiscalAcompanhamentoID(10)
                    .ComDataCadastro(Now.AddDays(-30))
                    .ComJustificativa("Teste")
                    .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                    .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                    .AdicionarItem(DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                        .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                        .ComDividaAtivaExecucaoFiscalAcompanhamentoItemID(20)
                        .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                        .ComDataCadastro(Now.AddDays(-30))
                        .ComTipo(ExecucaoFiscalAcompanhamentoTipoBuilder.CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                            .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                            .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                            .EntraNaGeracaoDaMemoriaCalculo()
                            .Criar())
                        .ComValor(100)
                        .Criar())
                    .Criar())
                .Criar();

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());

            var calculo = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.AreEqual(execucao.Acompanhamentos.Last().Itens.First(x => x.Decimal != null).Decimal, calculo.MemoriaCalculoFinal.ValorOriginalAcompanhamento);
            Assert.True(calculo.ItensAcompanhamento.Any());

        }

        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Fiscal_E_Mesma_Possuir_Acompanhamento_Que_Foi_Utlizado_Em_Um_Termo_De_Confissao_Rescindido_Os_Mesmos_Nao_Devem_Estar_Na_Memoria()
        {
            var dataInicio = Today.AddMonths(-3);

            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                    .ComDataDistribuicao(dataInicio)
                    .ComDataPeticao(dataInicio)
                    .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                    .ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                    .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                        .AdicionarDividaAtiva(DividaAtivaBuilder
                            .CriarUmaNovaDividaAtiva()
                            .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                            .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                            .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                                .ComValorDevido(10000)
                                .ComDataTermoInicial(dataInicio)
                                .Criar())
                            .ComFase(EFaseDividaAtiva.Executiva)
                            .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                                .CriarUmNovoProcessoAdministrativo()
                                .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                    .ComSituacao(ESituacao.ATIVO)
                                    .ComCpfCnpj("11914238320")
                                    .ComNome("Fulano de tal")
                                    .Criar())
                                .Criar())
                            .Criar())
                        .Criar())

                    .AdicionarAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                        .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                        .ComDividaAtivaExecucaoFiscalAcompanhamentoID(10)
                        .ComDataCadastro(Now.AddDays(-30))
                        .ComJustificativa("Teste")
                        .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                        .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                        .AdicionarItem(DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                            .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                            .ComDividaAtivaExecucaoFiscalAcompanhamentoItemID(20)
                            .AdicionarDividaAtivaCobrancaExecFiscMemoriaPagItem(DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder
                                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPagItem()
                                .ComExecucaoFiscalMemoriaPagamento(DividaAtivaCobrancaExecFiscMemoriaPagBuilder
                                    .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                                    .ComTermoDeConfissao(DividaAtivaTermoConfissaoBuilder
                                        .CriarUmaNovaDividaAtivaTermoConfissao()
                                        .ComSituacao(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO)
                                        .Criar())
                                    .Criar())
                                .Criar())
                            .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                            .ComDataCadastro(Now.AddDays(-30))
                            .ComTipo(ExecucaoFiscalAcompanhamentoTipoBuilder.CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                                .EntraNaGeracaoDaMemoriaCalculo()
                                .Criar())
                            .ComValor(100)
                            .Criar())
                        .Criar())
                    .Criar();

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());

            var calculo = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.False(calculo.ItensAcompanhamento.Any());

        }

        [Test]
        public void Ao_Gerar_Memoria_Calculo_Para_Pagamento_Execucao_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var execucao = DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDataDistribuicao(DateTime.Today.AddDays(-25))
                .ComDataPeticao(DateTime.Today.AddDays(-25))
                .ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculoBuilder.CriarUmaNovaDividaAtivaMemoriaCalculo().ComValorAtualizado(15484.5m).Criar())
                .ComDividaAtivaCobranca(DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarDividaAtiva(DividaAtivaBuilder
                        .CriarUmaNovaDividaAtiva()
                        .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                        .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                            .ComValorDevido(10000)
                            .ComDataTermoInicial(DateTime.Today.AddDays(-25))
                            .Criar())
                        .ComFase(EFaseDividaAtiva.Executiva)
                        .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                            .CriarUmNovoProcessoAdministrativo()
                            .AdicionarInteressado(ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                                .ComSituacao(ESituacao.ATIVO)
                                .ComCpfCnpj("11914238320")
                                .ComNome("Fulano de tal")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();

            var paga = DividaAtivaCobrancaExecFiscMemoriaPagBuilder.CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .Criar();


            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(Enumerable.Empty<INPC>().ToList());
            _criterioRepository.Setup(x =>
                x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());

            var divida = _service.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucao, paga, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

    }
}
