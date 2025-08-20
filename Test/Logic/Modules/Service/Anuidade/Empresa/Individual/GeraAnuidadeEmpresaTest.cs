namespace Test.Logic.Modules.Service.Anuidade.Empresa.Individual
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Empresa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class GeraAnuidadeEmpresaTest : AnuidadeTestBase
    {
        public GeraAnuidadeEmpresaTest()
        {
            renegociacaoAnuidadeService = new Mock<IRenegociacaoAnuidadeService>();

            GerarAnuidadeEmpresaService = new GeraAnuidadeEmpresaService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeEmpresaService, renegociacaoAnuidadeService.Object, RepositorioEmpresaSistema.Object);
            ConfigurarMok();
        }

        [Test]
        public void Dada_Empresa_Com_Capital_Social_Faixa1_Gerar_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa1)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa1, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Capital_Social_Faixa2_Gerar_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa2)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa2)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa2, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Capital_Social_Faixa3_Gerar_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa3)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa3)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa3, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Capital_Social_Faixa4_Gerar_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa4)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa4)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa4, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Capital_Social_Faixa5_Gerar_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa5)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa5)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa5, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Capital_Social_Faixa6_Gerar_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa6)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa6)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa6, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Capital_Social_Faixa7_Gerar_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa7)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa7, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Gerar_Anuidade_Em_Dezembro_Para_Janeiro()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa2)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa2)
                .ComEnderecoDeCorrespondencia()
                .ÉMatriz()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa2, PorcentagemDescontoJaneiro), titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Gerar_Anuidade_Em_Janeiro()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa2)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa2)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa2, PorcentagemDescontoJaneiro), titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gear_Anuidade_No_Ultimo_Dia_De_Janeiro_A_Data_De_Vencimento_Deve_Ser_A_Informada()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa2)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa2)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa2, PorcentagemDescontoJaneiro), titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(DataUltimoDiaJaneiro,titulo.Guias.First().DataVencimento);
        }

        [Test]
        public void Ao_Gear_Anuidade_No_Penultimo_Dia_De_Janeiro_A_Data_De_Vencimento_Deve_Ser_Ultimo_Dia()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa2)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa2)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var dataVencimento = DataUltimoDiaJaneiro.AddDays(-1);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade,dataVencimento, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa2, PorcentagemDescontoJaneiro), titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(DataUltimoDiaJaneiro, titulo.Guias.First().DataVencimento.Date);
        }

        [Test]
        public void Dada_Empresa_Gerar_Anuidade_Em_Fevereiro()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa2)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa2)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa2, PorcentagemDescontoFevereiro), titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Gerar_Anuidade_Em_Março()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa3)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa3)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa3, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Gerar_Anuidade_Após_Março()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa4)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa4)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa4, PorcentagemMulta), titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Especial_Com_Data_De_Vencimento_Vencida_Não_Deve_Gerar_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_ESPECIAL)
                .ComEnderecoDeCorrespondencia()
                .ComDataValidadeVisto(DateTime.Today.AddDays(-1))
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ÉMatriz()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();

            var anuidade = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Gerada_Todas_As_Parcelas_Nao_Devem_Ter_Boleto()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);
            var anuidadeEmpresa = titulo.AnuidadesEmpresa.Last();

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(anuidadeEmpresa.ParcelasAtivas.All(x => x.Boleto == null));
            Assert.True(anuidadeEmpresa.ParcelasAtivas.All(x => x.Guias.Any()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Da_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.Exercicio == ExercicioGeracaoAnuidade));
        }

        [Test]
        public void Dada_Anuidade_Sem_Boleto_Deve_Cancelar_Anuidade_E_Gerar_Uma_Nova_Anuidade_Sem_Boleto_Para_O_Mesmo_Exercício()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .ComAnuidadeDoExercicioSemBoleto(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);
            var anuidadeEmpresa = titulo.AnuidadesEmpresa.Last(ap => ap.Ano == ExercicioGeracaoAnuidade);
            empresa.AnuidadesEmpresa.Last(ap => ap.Ano == ExercicioGeracaoAnuidade).EstaComSituacao(ESituacaoAnuidade.CANCELADA);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(empresa.AnuidadesEmpresa.First().EhValido, empresa.AnuidadesEmpresa.First().ObterMensagensPorExtenso());
            Assert.True(anuidadeEmpresa.ParcelasAtivas.All(x => x.Boleto == null));
            Assert.True(anuidadeEmpresa.ParcelasAtivas.All(x => x.Guias.Any()));
        }

        [Test]
        public void Dada_Anuidade_Sem_Boleto_Deve_Cancelar_As_Parcelas_Da_Anuidade_E_Gerar_Uma_Nova_Anuidade_Sem_Boleto_Para_O_Mesmo_Exercício()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .ComAnuidadeDoExercicioSemBoleto(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);
            var anuidadeEmpresa = titulo.AnuidadesEmpresa.Last(ap => ap.Ano == ExercicioGeracaoAnuidade);
            empresa.AnuidadesEmpresa.Last(ap => ap.Ano == ExercicioGeracaoAnuidade).Parcelas.ToList().ForEach(p => p.EstaComSituacao(ESituacaoAnuidade.CANCELADA));
            var todasForamCanceladas = empresa.AnuidadesEmpresa.Last(ap => ap.Ano == ExercicioGeracaoAnuidade).Parcelas.All(p => p.SituacaoValorID == ESituacaoAnuidade.CANCELADA);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(todasForamCanceladas);
            Assert.True(anuidadeEmpresa.ParcelasAtivas.All(x => x.Boleto == null));
            Assert.True(anuidadeEmpresa.ParcelasAtivas.All(x => x.Guias.Any()));

        }

        [Test]
        public void Dada_Anuidade_Sem_Boleto_Deve_Cancelar_O_Título_E_Gerar_Uma_Nova_Anuidade_Sem_Boleto_Para_O_Mesmo_Exercício()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .ComAnuidadeDoExercicioSemBoleto(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var anuidadeEmpresaCancelar = empresa.AnuidadesEmpresaValidas.First(a => a.Ano == ExercicioGeracaoAnuidade).AnuidadeEmpresaID;

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.False(empresa.AnuidadesEmpresaValidas.Any(a => a.AnuidadeEmpresaID == anuidadeEmpresaCancelar));
            Assert.True(titulo.AnuidadesEmpresa.Last(ap => ap.Ano == ExercicioGeracaoAnuidade).ParcelasAtivas.All(x => x.Boleto == null));
            Assert.True(titulo.AnuidadesEmpresa.Last(ap => ap.Ano == ExercicioGeracaoAnuidade).ParcelasAtivas.All(x => x.Guias.Any()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_Após_Março_O_Campo_AcrescimoDecrescimoID_Das_Guias_De_Multa_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Multa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa4)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa4)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var acrescimoMulta = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7).ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);

            var anuidade = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoMulta.AcrescimoDecrescimoID));
        }


        [Test]
        public void Ao_Gerar_Anuidae_Individual_Da_Empresa_A_Mesma_Nao_Deve_Possuir_Boleto_E_A_Parcela_Deve_Possuir_O_Vinculo_Com_As_Guias()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa4)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa4)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var acrescimoMulta = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7).ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);

            var anuidade = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoMulta.AcrescimoDecrescimoID));
            Assert.True(anuidade.GuiasAtivas.All(x=>x.Boleto == null));
            Assert.True(anuidade.AnuidadesEmpresaAtivas.All(x => x.ParcelasAtivas.All(c=>c.Guias.Any())));

        }

        [Test]
        public void Empresa_GeraAnuidadeSePossuiParcelamentoEmDia()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaComParcelamentoEmDia, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        private void ConfigurarMok()
        {
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioCriterio.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa1));
        }
    }
}