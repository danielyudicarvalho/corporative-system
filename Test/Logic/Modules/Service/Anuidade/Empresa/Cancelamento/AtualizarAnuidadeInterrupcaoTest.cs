namespace Test.Logic.Modules.Service.Anuidade.Empresa.Cancelamento
{
    using Test.Logic.Builders.Cadastro.PessoaJuridica;
    using Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Test.Logic.Builders.Financeiro.Anuidade.Empresa;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using Builders.Financeiro;
    using Test.Logic.Builders.Anuidade.Cobranca;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class GeraAnuidadeCancelamentoRegistroEmpresaTest
    {

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_Nao_For_Possivel_Obter_O_Titulo_Financeiro_Retornar_Quebra_De_Regra()
        {

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Titulo_Financeiro_Nao_For_De_Anuidade_De_Interrupcao_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.AnuidadesEmpresa.Clear();

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Titulo_Financeiro_Possuir_Guias_Ativas_Nao_Vencidas_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.Guias.Add(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComDataVencimento(DateTime.Today.AddDays(5)).ComValor(100).Criar());

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_Nao_For_Possivel_Obter_O_Profissional_Do_Titulo_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.Pessoa = PessoaJuridicaBuilder.CriarUmaNovaPessoaJuridica().Criar();

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_A_Mesma_Estiver_Em_Cobranca_Com_Situacao_Encaminhar_Para_Divida_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((EmpresaSistema)tituloBD.Pessoa).AnuidadeCobrancas.Add(AnuidadeCobrancaBuilder.CriarUmaNovaAnuidadeCobranca()
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .AdicionarExercicio(AnuidadeCobrancaExercicioBuilder.CriarUmaNovaAnuidadeCobrancaExercicio()
                    .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                    .ComExercicio(ExercicioCorrente)
                    .Criar())
                .Criar());

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_A_Mesma_Estiver_Em_Cobranca_Na_Divida_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((EmpresaSistema)tituloBD.Pessoa).AnuidadesEmpresaValidas.First().DividasAtiva.Add(DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDividaAtiva(DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                    .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA).Criar())
                .Criar());

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Nao_Possuir_Endereco_De_Correspondencia_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.Pessoa.Enderecos.First().TipoEnderecoValorID = ETipoEndereco.RESIDENCIAL;

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Restricao_Que_Impede_Geracao_De_Anuidade_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.Pessoa.Restricoes.Add(RestricaoBuilder.CriarUmaNovaRestricao().ComSituacao(ESituacaoRestricao.ATIVO).ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade).Criar());

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Uma_Anuidade_Integral_Para_O_Exercicio_Quite_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((EmpresaSistema)tituloBD.Pessoa).AnuidadesEmpresa.Add(AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                      .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Quite(600)
                .Criar());


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Uma_Anuidade_Do_Exercicio_Anterior_Em_Aberto_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((EmpresaSistema)tituloBD.Pessoa).AnuidadesEmpresa.Add(AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioCorrente - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(ValorAnuidadeFaixa7, ExercicioCorrente - 1)
                .Criar());


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_A_Empresa_Possuir_Uma_Anuidade_Do_Exercicio_Anterior_Em_Aberto_Na_Divida_Retornar_Sucesso()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((EmpresaSistema)tituloBD.Pessoa).AnuidadesEmpresa.Add(AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioCorrente - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(ValorAnuidadeFaixa7, ExercicioCorrente - 1)
                .AdicionarDividaAtivaAnuidade(DividaAtivaAnuidadeBuilder
                        .CriarUmaNovaDividaAtivaAnuidade()
                        .ComExercicio(ExercicioCorrente -1)
                        .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                        .ComDividaAtiva(DividaAtivaBuilder
                                .CriarUmaNovaDividaAtiva()
                                .ComSituacao(ESituacaoDividaAtiva.EM_PROTESTO)
                                .Criar())
                        .Criar())
                .Criar());


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_A_Mesma_Deve_Possuir_Guias_Ativas_Sem_Boleto()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any());

        }


        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Quando_A_Mesma_Nao_For_Do_Exrcicio_Atual_Deve_Possuir_Uma_Guia_Com_20_Por_Cento_De_Multa()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente - 1, 5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(x => x.AcrescimoDecrescimo == null));
            Assert.True(titulo.GuiasAtivas.Any(x => x.AcrescimoDecrescimo != null && x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa));

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_A_Guia_Anterior_Deve_Ser_Cancelada()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente - 1, 5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any());
            Assert.True(titulo.Guias.Any(x => x.SituacaoValorID == ESituacaoGuia.CANCELADO));

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_A_Guia_Gerada_Deve_Ser_Vinculada_Na_Parcela()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente - 1, 5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = GerarAnuidadeEmpresaService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesEmpresaAtivas.Any(x => x.ParcelasAtivas.Any(p => p.GuiasAtivas.Any())));

        }


        private Titulo TituloAnuidadeDeInterrupcao(int exercicio, int qtdDuodecimo)
        {

            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(300, exercicio)
                .Criar();

            empresa.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;
            empresa.AnuidadesEmpresa.First().QuantidadeDuodecimo = qtdDuodecimo;
            empresa.AnuidadesEmpresa.First().DataSolicitacao = new DateTime(exercicio, qtdDuodecimo, 1);


            var titulo = TituloBuilder.CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComPessoa(empresa)
                .AdicionarGuia(
                    GuiaBuilder
                        .CriarUmaGuia()
                        .ComSituacao(ESituacaoGuia.ATIVO)
                        .ComValor(300)
                        .ComNumeroDeParcela(1)
                        .ComExercicio(exercicio)
                        .Criar()
                    )
                .Criar();

            titulo.AnuidadesEmpresa = empresa.AnuidadesEmpresa;

            return titulo;
        }
    }
}