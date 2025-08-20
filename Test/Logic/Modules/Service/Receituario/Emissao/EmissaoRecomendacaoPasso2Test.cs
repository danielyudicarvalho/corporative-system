namespace Test.Logic.Modules.Service.Receituario.Emissao
{
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class EmissaoDeReceitaAgronomicaTest
    {

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_Nao_Encontar_A_Receita_Nao_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var ra = service.Passo2RecomendacaoTecnica(0, 1,usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_A_Receita_Nao_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.SituacaoValorID = ESituacaoReceituario.ATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_For_O_Usuario_Logado_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalID = 898989;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Possuir_RNP_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.RegistroNacionalProfissional = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);


            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Estiver_Com_O_Cadastro_Completo_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.UFRG = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Possuir_Titulo_Que_Permite_Emissao_De_RA_E_Tb_Nao_Possuir_Restricao_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.TitulosValidos.ToList().ForEach(x => x.TituloProfissional.PodeEmitirRA = false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);


            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Possuir_ART_Ativa_Com_Saldo_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.Arts.ToList().ForEach(x => x.SaldoRA = 0);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_Nao_Estiver_Valido_O_Passo1_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.CulturaIDIAGRO = null;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_A_Receita_Ja_Possuir_Mais_Que_Tres_Recomendacoes_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_A_Mesma_Nao_Possuir_Nenhuma_Recomendacao_Informada_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.RecomendacoesTecnicas.Clear();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);


            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_E_Nao_Informar_O_Local_De_Descarte_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 0, usuarioLogado);


            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var raBD = ReceitaPendente();
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

     

        [Test]
        public void Ao_Salvar_Recomendacao_Tecnica_A_Situacao_Do_RA_Deve_Ser_Pendente()
        {

            var raBD = ReceitaPendente();
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.Passo2RecomendacaoTecnica(1, 1, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceituario.PENDENTE, ra.SituacaoValorID);
           
        }

    }
}
