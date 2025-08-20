namespace Test.Logic.Modules.Service.Receituario.Emissao
{
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Receituario.ReceitaAgronomica;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using static System.DateTime;
    public partial class EmissaoDeReceitaAgronomicaTest
    {
        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_Nao_Encontar_A_Receita_Nao_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var ra = service.Passo1Produtor(1,
                ReceitaAgronomicaProdutorBuilder.CriarUmaNovaReceitaAgronomicaProdutorBuilder().Criar(), 0, "teste",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_A_Receita_Nao_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.SituacaoValorID = ESituacaoReceituario.ATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo1Produtor(1,
                ReceitaAgronomicaProdutorBuilder.CriarUmaNovaReceitaAgronomicaProdutorBuilder().Criar(), 0, "teste",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_For_O_Usuario_Logado_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalID = 898989;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Possuir_RNP_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.RegistroNacionalProfissional = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);


            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Estiver_Com_O_Cadastro_Completo_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.UFRG = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Possuir_Debito_De_Pirmeira_Anuidade_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            var primeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(88)
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(500, Today.Year)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);
            raBD.ProfissionalSistema.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Possuir_Debito_De_Anuidade_Proporcional_de_Reabilitação_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            var primeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(88)
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Reabilitação)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(500, Today.Year)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);
            raBD.ProfissionalSistema.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Possuir_Debito_De_Anuidade_Integral_Retornar_Sucesso()
        {

            var raBD = ReceitaPendente();
            var primeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(88)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(500, Today.Year)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);
            raBD.ProfissionalSistema.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
        }




        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Possuir_Titulo_Que_Permite_Emissao_De_RA_E_Tb_Nao_Possuir_Restricao_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.TitulosValidos.ToList().ForEach(x => x.TituloProfissional.PodeEmitirRA = false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);


            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Possuir_ART_Ativa_Com_Saldo_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.Arts.ToList().ForEach(x => x.SaldoRA = 0);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Nao_Informar_O_Produtor_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var ra = service.Passo1Produtor(1,
                ReceitaAgronomicaProdutorBuilder.CriarUmaNovaReceitaAgronomicaProdutorBuilder().Criar(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Nao_Informar_O_Cpf_Ou_Cnpj_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var produtorView = ProdutorValidoEmissao();
            produtorView.CpfCnpj = null;

            var ra = service.Passo1Produtor(1,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Nao_Informar_A_Localizacao_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var produtorView = ProdutorValidoEmissao();
            produtorView.Localizacao = null;

            var ra = service.Passo1Produtor(1,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Nao_Informar_O_Municipio_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var produtorView = ProdutorValidoEmissao();
            produtorView.MunicipioID = 0;

            var ra = service.Passo1Produtor(1,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Nao_Informar_O_Nome_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var produtorView = ProdutorValidoEmissao();
            produtorView.Nome = null;

            var ra = service.Passo1Produtor(1,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Nao_Informar_A_Propriedade_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var produtorView = ProdutorValidoEmissao();
            produtorView.Propriedade = null;

            var ra = service.Passo1Produtor(1,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Nao_Informar_A_CulturaIagroID_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 0, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Nao_Informar_A_CulturaDescricao_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 2, null,
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_A_Situacao_Da_Mesma_Deve_Ser_Pendente()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceituario.PENDENTE, ra.SituacaoValorID);
        }

        [Test]
        public void Ao_Editar_Uma_Receita_Passo_1_As_Informacoes_Do_Produtor_Devem_Ser_Igual_As_Informadas()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(ProdutorValidoEmissao().CpfCnpj, ra.ReceitaAgronomicaProdutor.CpfCnpj);
            Assert.AreEqual(ProdutorValidoEmissao().InscricaoEstadual, ra.ReceitaAgronomicaProdutor.InscricaoEstadual);
            Assert.AreEqual(ProdutorValidoEmissao().Localizacao, ra.ReceitaAgronomicaProdutor.Localizacao);
            Assert.AreEqual(ProdutorValidoEmissao().MunicipioID, ra.ReceitaAgronomicaProdutor.MunicipioID);
            Assert.AreEqual(ProdutorValidoEmissao().Nome, ra.ReceitaAgronomicaProdutor.Nome);
            Assert.AreEqual(ProdutorValidoEmissao().Propriedade, ra.ReceitaAgronomicaProdutor.Propriedade);
        }

        [Test]
        public void Ao_Editar_Uma_Receita_A_Cultura_Deve_Ser_Igual_A_Informada()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());

            var ra = service.Passo1Produtor(1,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(1, ra.CulturaIDIAGRO);
            Assert.AreEqual("Cultura", ra.CulturaDescricao);
           
        }

        private global::Domain.Logic.Entities.Receituario.ReceitaAgronomica ReceitaPendente()
        {
            return ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComReceitaAgronomicaID(1)
                .ComSituacao(ESituacaoReceituario.PENDENTE)
                .ComDataCadastro(DateTime.Now.AddDays(-1))
                .ComCulturaDescricao("Cultura BD")
                .ComCulturaIDIAGRO(6)
                .ComReceitaAgronomicaProdutor(ReceitaAgronomicaProdutorBuilder.CriarUmaNovaReceitaAgronomicaProdutorBuilder()
                    .ComCpfCnpj("44827621560")
                    .ComInscricaoEstadual("286226014")
                    .ComLocalizacao("Localização BD")
                    .ComMunicipioID(14)
                    .ComNome("Nome teste BD")
                    .ComPropriedade("Propriedade BD")
                    .Criar())
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();
        }
    }
}
