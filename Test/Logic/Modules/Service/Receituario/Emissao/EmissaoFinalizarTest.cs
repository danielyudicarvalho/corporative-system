namespace Test.Logic.Modules.Service.Receituario.Emissao
{
    using Moq;
    using System;
    using Test.Logic.Builders.Receituario.ReceitaAgronomica;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    [TestFixture]
    public partial class EmissaoDeReceitaAgronomicaTest
    {
        [Test]
        public void Ao_Finalizar_Emissao_E_Nao_Encontar_A_Receita_Nao_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var ra = service.Finalizar(0,usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_A_Receita_Nao_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendenteParaFinalizar();
            raBD.SituacaoValorID = ESituacaoReceituario.ATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_O_Profissional_Do_Sistema_Nao_For_O_Usuario_Logado_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendenteParaFinalizar();
            raBD.ProfissionalID = 898989;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_O_Profissional_Do_Sistema_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendenteParaFinalizar();
            raBD.ProfissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_O_Profissional_Do_Sistema_Nao_Possuir_RNP_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendenteParaFinalizar();
            raBD.ProfissionalSistema.RegistroNacionalProfissional = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);


            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_O_Profissional_Do_Sistema_Nao_Estiver_Com_O_Cadastro_Completo_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendenteParaFinalizar();
            raBD.ProfissionalSistema.UFRG = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_O_Profissional_Do_Sistema_Nao_Possuir_Titulo_Que_Permite_Emissao_De_RA_E_Tb_Nao_Possuir_Restricao_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendenteParaFinalizar();
            raBD.ProfissionalSistema.TitulosValidos.ToList().ForEach(x => x.TituloProfissional.PodeEmitirRA = false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);


            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_O_Profissional_Do_Sistema_Nao_Possuir_ART_Ativa_Com_Saldo_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendenteParaFinalizar();
            raBD.ProfissionalSistema.Arts.ToList().ForEach(x => x.SaldoRA = 0);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_Nao_Estiver_Valido_O_Passo1_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendenteParaFinalizar();
            raBD.CulturaIDIAGRO = null;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_E_A_Receita_Ja_Possuir_Mais_Que_Tres_Recomendacoes_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendenteParaFinalizar();
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Finalizar(1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Finalizar_Emissao_E_A_Mesma_Nao_Possuir_Nenhuma_Recomendacao_Informada_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendenteParaFinalizar();
            raBD.RecomendacoesTecnicas.Clear();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Finalizar(1, usuarioLogado);


            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendenteParaFinalizar());

            var ra = service.Finalizar(1, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Emissao_A_Situacao_Do_RA_Deve_Ser_ATIVO()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendenteParaFinalizar());
            var ra = service.Finalizar(1, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceituario.ATIVO, ra.SituacaoValorID);
           
        }

        [Test]
        public void Ao_Finalizar_Emissao_A_Mesma_Deve_Possuir_Numero_Gerado()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendenteParaFinalizar());
            var ra = service.Finalizar(1, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrEmpty(ra.NumeroReceita));

        }

        [Test]
        public void Ao_Finalizar_Emissao_O_Campo_ArtID_Deve_Estar_Preenchido()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendenteParaFinalizar());
            var ra = service.Finalizar(1, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.True(ra.ArtID.HasValue);

        }

        [Test]
        public void Ao_Finalizar_Emissao_O_Saldo_Da_Art_Deve_Ser_Decrementado()
        {
            var saldora = ReceitaPendenteParaFinalizar().ProfissionalSistema.Arts.First().SaldoRA -1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendenteParaFinalizar());
            var ra = service.Finalizar(1, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(saldora, ra.ProfissionalSistema.Arts.First().SaldoRA);

        }

        [Test]
        public void Ao_Finalizar_Emissao_Um_Movimento_De_Debito_Deve_Ser_Lancado_Para_A_Receita()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendenteParaFinalizar());
            var ra = service.Finalizar(1, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.True(ra.ProfissionalSistema.MovimentosReceitasAgronomicas.Any(x=>x.ReceitaAgronomicaID ==ra.ReceitaAgronomicaID && x.Quantidade == -1));

        }

        private global::Domain.Logic.Entities.Receituario.ReceitaAgronomica ReceitaPendenteParaFinalizar()
        {
            return ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComReceitaAgronomicaID(1)
                .ComSituacao(ESituacaoReceituario.PENDENTE)
                .ComDataCadastro(DateTime.Now.AddDays(-1))
                .ComCulturaDescricao("Cultura BD")
                .ComCulturaIDIAGRO(6)
                .ComLocalDescarteEmbalagemID(6)
                .ComReceitaAgronomicaProdutor(ReceitaAgronomicaProdutorBuilder.CriarUmaNovaReceitaAgronomicaProdutorBuilder()
                    .ComCpfCnpj("44827621560")
                    .ComInscricaoEstadual("286226014")
                    .ComLocalizacao("Localização BD")
                    .ComMunicipioID(14)
                    .ComNome("Nome teste BD")
                    .ComPropriedade("Propriedade BD")
                    .Criar())
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .AdicionarRecomendacao(RecomendacaoValida())
                .Criar();
        }

    }
}
