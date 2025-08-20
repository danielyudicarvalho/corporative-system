namespace Test.Logic.Modules.Service.Anuidade.Empresa.Cancelamento
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Empresa;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeraAnuidadeCancelamentoRegistroEmpresaTest : AnuidadeTestBase
    {
        public GeraAnuidadeCancelamentoRegistroEmpresaTest()
        {
            renegociacaoAnuidadeService = new Mock<IRenegociacaoAnuidadeService>();

            GerarAnuidadeEmpresaService = new GeraAnuidadeEmpresaService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeEmpresaService, renegociacaoAnuidadeService.Object, RepositorioEmpresaSistema.Object);
            ConfigurarMok();
        }
        
        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Anuidade_Do_Exercício_Paga_Não_Gera_Anuidade_Cancelamento()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.EhValido);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Debito_Anuidade_De_Exercicios_Anteriores_Gera_Anuidade_Cancelamento_Sem_Boleto()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa1, ExercicioCorrente), ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(x => x.Boleto == null));
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Renegociacao_Da_Anuidade_Do_Exercicio_Sem_Pagamento_Gera_Anuidade()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(EmpresaSistemaFactory.EmpresaComRenegociacaoEmAberto, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(x => x.Boleto == null));
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Parcelamento_Da_Anuidade_Do_Exercicio_Em_Dezembro_Nao_Gera_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa3)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .AdicionarAnuidade(AnuidadeEmpresaBuilder
                    .CriarUmaNovaAnuidadeEmpresa()
                    .ComAno(ExercicioCorrente)
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComPagamentoIniciadoEmAberto(Today)
                    .SendoDeParcelamento()
                    .Criar())
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(empresa, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO));
        }


        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Renegociacao_Da_Anuidade_Do_Exercicio_Com_Pagamento_Iniciado_Nao_Gera_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa3)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .AdicionarAnuidade(AnuidadeEmpresaBuilder
                    .CriarUmaNovaAnuidadeEmpresa()
                    .ComAno(ExercicioCorrente)
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComPagamentoIniciadoEmAberto(Today)
                    .DeRenegociacaoCargaInicial(ExercicioCorrente, ValorAnuidadeFaixa3)
                    .Criar())
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(empresa, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO));
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Sem_Anuidade_Do_Exercício_Solicita_Cancelamento_Em_Dezembro_Gerar_Anuidade_Cancelamento_Valor_Integral_Mais_Multa_De_Vinte_Por_Cento()
        {
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa1), ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa1, PorcentagemMulta), titulo.Valor, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Proporcional_de_Interrupção, titulo.AnuidadesEmpresa.First().TipoAnuidadeValorID);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Uma_Parcela_Do_Exercício_Paga_Solicita_Cancelamento_Em_Dezembro_Gerar_Anuidade_Cancelamento_Valor_Integral_Mais_Multa_De_Vinte_Por_Cento()
        {
            var umTercoDaAnuidade = decimal.Round(ValorAnuidadeFaixa1 / 3, 2);
            var doisTercosAnuidade = decimal.Round(umTercoDaAnuidade * 2, 2);
            var guia1 = GuiaBuilder.CriarUmaGuia().ComDataVencimento(Today).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComValor(umTercoDaAnuidade).ComSituacao(ESituacaoGuia.ATIVO).ComNumeroDeParcela(1).ComExercicio(Today.Year).ComPagamento(umTercoDaAnuidade).Criar();
            var guia2 = GuiaBuilder.CriarUmaGuia().ComDataVencimento(Today).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComValor(umTercoDaAnuidade).ComSituacao(ESituacaoGuia.ATIVO).ComNumeroDeParcela(2).ComExercicio(Today.Year).Criar();
            var guia3 = GuiaBuilder.CriarUmaGuia().ComDataVencimento(Today).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComValor(umTercoDaAnuidade).ComSituacao(ESituacaoGuia.ATIVO).ComNumeroDeParcela(3).ComExercicio(Today.Year).Criar();
            var tituloParcelamento = TituloBuilder.CriarUmTitulo().ComPessoaID(1).ComTotalDeParcelas(3).ComValor(ValorAnuidadeFaixa1).ComSaldo(doisTercosAnuidade).ComPagamento(umTercoDaAnuidade).AdicionarGuia(guia1).AdicionarGuia(guia2).AdicionarGuia(guia3).Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(tituloParcelamento);
            var valorEsperado = decimal.Round(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa1, PorcentagemMulta) - umTercoDaAnuidade, 2);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(EmpresaSistemaFactory.EmpresaComParcelamentoEmDia, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorEsperado, titulo.Saldo, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Proporcional_de_Interrupção, titulo.AnuidadesEmpresa.First().TipoAnuidadeValorID);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Duas_Parcelas_Do_Exercício_Paga_Solicita_Cancelamento_Em_Marco_Não_Gerar_Anuidade_Cancelamento_Pois_Ja_Esta_Paga()
        {
            var umTercoDaAnuidade = decimal.Round(ValorAnuidadeFaixa1 / 3, 2);
            var doisTercosAnuidade = decimal.Round(umTercoDaAnuidade * 2, 2);
            var guia1 = GuiaBuilder.CriarUmaGuia().ComDataVencimento(Today).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComValor(umTercoDaAnuidade).ComSituacao(ESituacaoGuia.ATIVO).ComNumeroDeParcela(1).ComPagamento(umTercoDaAnuidade).ComExercicio(Today.Year).Criar();
            var guia2 = GuiaBuilder.CriarUmaGuia().ComDataVencimento(Today).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComValor(umTercoDaAnuidade).ComSituacao(ESituacaoGuia.ATIVO).ComNumeroDeParcela(2).ComPagamento(umTercoDaAnuidade).ComExercicio(Today.Year).Criar();
            var guia3 = GuiaBuilder.CriarUmaGuia().ComDataVencimento(Today).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComValor(umTercoDaAnuidade).ComSituacao(ESituacaoGuia.ATIVO).ComNumeroDeParcela(3).ComExercicio(Today.Year).Criar();
            var tituloParcelamento = TituloBuilder.CriarUmTitulo().ComTituloID(1).ComPessoaID(1).ComTotalDeParcelas(3).ComValor(ValorAnuidadeFaixa1).ComSaldo(umTercoDaAnuidade).ComPagamento(doisTercosAnuidade).AdicionarGuia(guia1).AdicionarGuia(guia2).AdicionarGuia(guia3).Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(tituloParcelamento);
            var empresa = EmpresaSistemaFactory.EmpresaComParcelamentoEmDia;
            empresa.AnuidadesEmpresaValidas.Last().TituloID = tituloParcelamento.TituloID;
            tituloParcelamento.AnuidadesEmpresa.Add(empresa.AnuidadesEmpresaValidas.Last());

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(empresa, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(0, titulo.Saldo, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Proporcional_de_Interrupção, titulo.AnuidadesEmpresa.First().TipoAnuidadeValorID);
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Tenha_Junta_Comercial_Fora_MS_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Matriz_Com_Junta_Comercial_Fora_Do_MS()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente - 1, ValorAnuidadeFaixa7)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.ES)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<ETipoCriterioCobranca>>()));

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && g.Descricao == ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Seja_Filial_Com_Capital_Social_Da_Matriz_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Filial_Com_Capital_Social_Informado_Na_Matriz()
        {
            var matriz = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente - 1, ValorAnuidadeFaixa7)
                .ComMatriz(matriz)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocialInformadoNaMatriz()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<ETipoCriterioCobranca>>()));

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && g.Descricao == ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Possua_Dívida_Integral_Gerada_Para_O_Exercício_A_Dívida_Do_Exercício_Deve_Ser_Cancelada()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComAnuidadeDoExercicioEmAberto(500, ExercicioCorrente)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.ES)
                .Criar();
            empresa.AnuidadesEmpresaValidas.Last(a => a.Ano == ExercicioCorrente).Parcelas.ToList().ForEach(p => p.Boleto = null);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<ETipoCriterioCobranca>>()));

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.False(empresa.AnuidadesEmpresaValidas.Any(a => a.Ano == ExercicioGeracaoAnuidade && a.TipoAnuidadeValorID == ETipoAnuidade.Integral));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_O_Campo_AcrescimoDecrescimoID_Das_Guias_De_Multa_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Multa()
        {
            var acrescimoMulta = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7).ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa1), ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoMulta.AcrescimoDecrescimoID));
        }

        [Test]
        public void Ao_Gerar_Anuidade_De_Cancelamento_Em_Novembro_Com_Anuidade_Parcelada_E_Somente_Uma_Parcela_Paga_A_Mesma_Deve_Ter_Seu_Saldo_Zerado_E_Tipo_Complementar()
        {

            var acrescimoMulta = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7).ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);

            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ComEnderecoDeCorrespondencia()
                .ComCnpj("24875646000180")
                .ComNome("Empresa teste")
                .ComRazaoSocial("Razão Empresa teste")
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente)
                .ÉMatriz()
                .ComPessoaID(665)
                .Criar();

            RepositorioTituloFinanceiro.Setup(_ =>
                _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(empresa.AnuidadesEmpresa.First().Titulo);


            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(empresa, ExercicioCorrente, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesEmpresaAtivas.All(x => x.Parcelas.All(p => p.Guias.Any())));
            Assert.AreEqual(ETipoAnuidade.Proporcional_de_Interrupção, titulo.AnuidadesEmpresaAtivas.First().TipoAnuidadeValorID);
            Assert.AreEqual(ETipoAnuidade.Complementar, empresa.AnuidadesEmpresaValidas.First().TipoAnuidadeValorID);
            Assert.AreEqual(0, empresa.AnuidadesEmpresaValidas.First().Titulo.Saldo);
            Assert.True(titulo.GuiasAtivas.All(x => x.Boleto == null));
        }

        [Test]
        public void Ao_Gerar_Anuidade_De_Cancelamento_A_Mesme_Deve_Ter_Suas_Guias_Vinculadas_A_Parcela_Sem_Boleto()
        {
            var acrescimoMulta = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7).ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeCancelamento(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa1), ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesEmpresaAtivas.All(x=>x.Parcelas.All(p=>p.Guias.Any())));
            Assert.True(titulo.GuiasAtivas.All(x => x.Boleto == null));
        }

        private void ConfigurarMok()
        {
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioCriterio.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa1));
        }
    }
}