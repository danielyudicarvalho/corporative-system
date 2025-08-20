using System;
using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Financeiro;
using NUnit.Framework;
using Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema;

namespace Test.Logic.Modules.Service.Anuidade.Empresa.Individual
{
    [TestFixture]
    partial class GeraAnuidadeEmpresaTest
    {
        [Test]
        public void Empresa_NaoGeraAnuidadeQuandoPrimeiraAnuidadeEstaEmAberto()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaComPrimeiraAnuidadeEmAberto, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Não_Gera_Anuidade_Quando_Tiver_Anuidade_Complementar_Esta_Em_Aberto()
        {
            var empresa = EmpresaSistemaFactory.EmpresaComPrimeiraAnuidadeEmAberto;
            empresa.AnuidadesEmpresaValidas.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Não_Gera_Anuidade_Quando_Tiver_Anuidade_Proporcional_de_Interrupção_Esta_Em_Aberto()
        {
            var empresa = EmpresaSistemaFactory.EmpresaComPrimeiraAnuidadeEmAberto;
            empresa.AnuidadesEmpresaValidas.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Não_Gera_Anuidade_Quando_Tiver_Anuidade_Proporcional_de_Reabilitação_Esta_Em_Aberto()
        {
            var empresa = EmpresaSistemaFactory.EmpresaComPrimeiraAnuidadeEmAberto;
            empresa.AnuidadesEmpresaValidas.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Anuidade_Do_Exercício_Atual_Ativa_E_Com_Boleto_Não_Deve_Gerar_Anuidade_Individual()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeFaixa1, ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComEnderecoDeCorrespondencia()
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa1)
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DateTime.Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Sem_Anuidade_Do_Exercício_Anterior_Não_E_Permitido_Gerar_Anuidade_Do_Exercício_Anterior()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente -2, ValorAnuidadeSuperior)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComEnderecoDeCorrespondencia()
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa1)
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioCorrente -1, DateTime.Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeSePossuiMaisDeTresExerciciosEmAberto()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaComMaisTresAnuidadeEmAberto, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeSePossuiRenegociacaoEmAberto()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaComRenegociacaoEmAberto, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeSePossuiParcelamentoEmAberto()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaComParcelamentoIniciadoEComParcelasEmAberto, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaComTipoDiferenteResgistroOuEspecial()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaVistoObraServico, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaInativa()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaInativa, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaComRestricaoDeAnuidadeAtiva()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaComRestricaoDeAnuidade, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaSemEnderecoCorrespondencia()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaSemEnderecoCorrespondencia, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaComTipoJuridicaDiferentePrivadaOuEspecial()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaTipoBanco, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaMatrizSemCapitalSocial()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaMatrizSemCapitalSocial, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaFilialQueUtilizaCapitalSocialDaMatrizENaoTemMatrizCadastrada()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaFilialSemMatriz, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaFilialQueUtilizaCapitalSocialDaMatrizENaoMatrizNaoTemCapitalSocial()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaFilialMatrizSemCapitalSocial, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_NaoGeraAnuidadeParaEmpresaFilialSemCapitalSocialENaoUtilizaDaMatriz()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.EmpresaFilialSemCapitalSocial, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }
    }
}