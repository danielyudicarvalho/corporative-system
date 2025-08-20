namespace Test.Logic.Modules.Service.Receituario.Emissao
{
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Receituario.ReceitaAgronomica;
    using static System.DateTime;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    public partial class EmissaoDeReceitaAgronomicaTest
    {
        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_Nao_Encontar_O_Profissional_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var ra = service.Passo1Produtor(0,
                ReceitaAgronomicaProdutorBuilder.CriarUmaNovaReceitaAgronomicaProdutorBuilder().Criar(), 0, "teste",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            var profissional = ProfissionalValidoParaEmissao();
            profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Possuir_RNP_Retornar_Quebra_De_Regra()
        {

            var profissional = ProfissionalValidoParaEmissao();
            profissional.RegistroNacionalProfissional = null;

            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Estiver_Com_O_Cadastro_Completo_Retornar_Quebra_De_Regra()
        {

            var profissional = ProfissionalValidoParaEmissao();
            profissional.UFRG = null;

            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_O_Profissional_Do_Sistema_Possuir_Debito_De_Pirmeira_Anuidade_Retornar_Quebra_De_Regra()
        {

            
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
            var profissional = ProfissionalValidoParaEmissao();
            profissional.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_O_Profissional_Do_Sistema_Possuir_Debito_De_Anuidade_Proporcional_de_Reabilitação_Retornar_Quebra_De_Regra()
        {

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
            var profissional = ProfissionalValidoParaEmissao();
            profissional.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_O_Profissional_Do_Sistema_Possuir_Debito_De_Anuidade_Integral_Retornar_Sucesso()
        {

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
            var profissional = ProfissionalValidoParaEmissao();
            profissional.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
        }




        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Possuir_Titulo_Que_Permite_Emissao_De_RA_E_Tb_Nao_Possuir_Restricao_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalValidoParaEmissao();
            profissional.TitulosValidos.ToList().ForEach(x => x.TituloProfissional.PodeEmitirRA = false);

            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_E_O_Profissional_Do_Sistema_Nao_Possuir_ART_Ativa_Com_Saldo_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalValidoParaEmissao();
            profissional.Arts.ToList().ForEach(x => x.SaldoRA = 0);

            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Nao_Informar_O_Produtor_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var ra = service.Passo1Produtor(0,
                null, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Nao_Informar_O_Cpf_Ou_Cnpj_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var produtorView = ProdutorValidoEmissao();
            produtorView.CpfCnpj = null;

            var ra = service.Passo1Produtor(0,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Nao_Informar_A_Localizacao_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var produtorView = ProdutorValidoEmissao();
            produtorView.Localizacao = null;

            var ra = service.Passo1Produtor(0,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Nao_Informar_O_Municipio_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var produtorView = ProdutorValidoEmissao();
            produtorView.MunicipioID = 0;

            var ra = service.Passo1Produtor(0,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Nao_Informar_O_Nome_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var produtorView = ProdutorValidoEmissao();
            produtorView.Nome = null;

            var ra = service.Passo1Produtor(0,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Nao_Informar_A_Propriedade_Do_Produtor_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var produtorView = ProdutorValidoEmissao();
            produtorView.Propriedade = null;

            var ra = service.Passo1Produtor(0,
                produtorView, 1, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Nao_Informar_A_CulturaIagroID_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 0, "Cultura",
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Nao_Informar_A_CulturaDescricao_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, null,
                usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_A_Situacao_Da_Mesma_Deve_Ser_Pendente()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceituario.PENDENTE, ra.SituacaoValorID);
        }

        [Test]
        public void Ao_Iniciar_Uma_Nova_Receita_Passo_1_As_Informacoes_Do_Produtor_Devem_Ser_Igual_As_Informadas()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var ra = service.Passo1Produtor(0,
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
        public void Ao_Iniciar_Uma_Nova_Receita_A_Cultura_Deve_Ser_Igual_A_Informada()
        {
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaEmissao());

            var ra = service.Passo1Produtor(0,
                ProdutorValidoEmissao(), 1, "Cultura",
                usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(1, ra.CulturaIDIAGRO);
            Assert.AreEqual("Cultura", ra.CulturaDescricao);

        }
    }
}
