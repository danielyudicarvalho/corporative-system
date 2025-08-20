namespace Test.Logic.Modules.Service.Anuidade.Profissional.Reabilitacao
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Profissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarAnuidadeReabilitacaoRegistroTest : AnuidadeTestBase
    {
        private readonly decimal _duodecimoSuperior = ValorAnuidadeSuperior / 12;

        public GerarAnuidadeReabilitacaoRegistroTest()
        {
            var profissionalRepository = new Mock<IProfissionalSistemaRepository>();
            var renegociacaoService = new Mock<IRenegociacaoAnuidadeService>();

            GerarAnuidadeProfissionalService = new GeraAnuidadeProfissionalService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeProfissionalService, renegociacaoService.Object, profissionalRepository.Object, configuracaoModuloRepository.Object);

            ConfigurarMok();
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Que_A_Anuidade_A_Ser_Gerada_Não_Seja_Do_Exercício_Atual_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente - 1, EMes.JANEIRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Janeiro_E_Tem_Debito_De_Anuidade_Não_Gera_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioCorrente - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Janeiro_E_Ja_Possui_Anuidade_Paga()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Corrente()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.Exercicio == ExercicioCorrente));
        }

        [Test]
        public void Ao_Gerar_Anuidade_A_Mesma_Nao_Deve_Possuir_Boleto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.Exercicio == ExercicioCorrente));
            Assert.True(titulo.Guias.All(g => g.Exercicio == ExercicioCorrente && g.Boleto == null));
            Assert.True(titulo.AnuidadesProfissionalAtivas.Any(p => p.ParcelasValidas.All(t => t.Guias.Any(b => b.Boleto == null))));
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Marco_E_Tinha_Solicitado_Interrupcao_Em_Janeiro_Gera_Anuidade_Valor_De_10_Duodecimos_Menos_O_Duodecimo_Pago_Na_Interrupcao()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Complementar)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComDataDePagamento(DateTime.Today.AddMonths(-2))
                .Quite(_duodecimoSuperior, ExercicioCorrente)
                .ComAno(ExercicioCorrente)
                .Criar();
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            profissional.AnuidadesProfissional.Add(anuidade);
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 10);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Janeiro_Gera_Anuidade_Valor_Integral_Com_20_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Fevereiro_Gera_Anuidade_Valor_De_11_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 11);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Marco_Gera_Anuidade_Valor_De_10_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 10);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Abril_Gera_Anuidade_Valor_De_9_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 9);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Maio_Gera_Anuidade_Valor_De_8_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 8);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Junho_Gera_Anuidade_Valor_De_7_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 7);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Julho_Gera_Anuidade_Valor_De_6_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 6);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Agosto_Gera_Anuidade_Valor_De_5_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 5);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Setembro_Gera_Anuidade_Valor_De_4_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 4);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Outubro_Gera_Anuidade_Valor_De_3_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 3);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Novembro_Gera_Anuidade_Valor_De_2_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 2);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Dezembro_Gera_Anuidade_Valor_De_1_Duodecimo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Que_Colou_Grau_Em_Ate_180_Dias_Da_Solicitação_Gera_Anuidade_Valor_Integral_Sem_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-20), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-10))
                .TendoDescontoPrimeiroRegistro()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Ativo_Não_Deve_Gerar_Anuidade_De_Reabilitacao()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Janeiro_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_12()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(12, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Fevereiro_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_11()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.FEVEREIRO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(11, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Março_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_10()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(10, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Abril_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_9()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.ABRIL, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(9, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Maio_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_8()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.MAIO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.MAIO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(8, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Junho_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_7()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.JUNHO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(7, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Julho_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_6()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JULHO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.JULHO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(6, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Agosto_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_5()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.AGOSTO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(5, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Setembro_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_4()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.SETEMBRO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.SETEMBRO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(4, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Outubro_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_3()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.OUTUBRO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.OUTUBRO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(3, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Novembro_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_2()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.NOVEMBRO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.NOVEMBRO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(2, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_De_Reabilitação_De_Registro_Em_Dezembro_A_Data_Da_Solicitação_Na_Anuidade_Deve_Estar_Preenchida_E_Deve_Ser_Valida_E_A_Quantidade_De_Duodécimos_Deve_Ser_1()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == ExercicioCorrente && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(1, anuidade.QuantidadeDuodecimo);
        }

        private void ConfigurarMok()
        {
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));
        }
    }
}