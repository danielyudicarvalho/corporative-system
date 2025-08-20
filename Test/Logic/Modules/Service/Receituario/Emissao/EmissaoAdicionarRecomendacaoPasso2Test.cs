using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Receituario.ReceitaAgronomica;

namespace Test.Logic.Modules.Service.Receituario.Emissao
{
    [TestFixture]
    public partial class EmissaoDeReceitaAgronomicaTest
    {

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_Nao_Encontar_A_Receita_Nao_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_A_Receita_Nao_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.SituacaoValorID = ESituacaoReceituario.ATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_For_O_Usuario_Logado_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalID = 898989;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Possuir_RNP_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.RegistroNacionalProfissional = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);


            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Estiver_Com_O_Cadastro_Completo_Retornar_Quebra_De_Regra()
        {

            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.UFRG = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Possuir_Titulo_Que_Permite_Emissao_De_RA_E_Tb_Nao_Possuir_Restricao_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.TitulosValidos.ToList().ForEach(x => x.TituloProfissional.PodeEmitirRA = false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);


            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_O_Profissional_Do_Sistema_Nao_Possuir_ART_Ativa_Com_Saldo_Para_Emissao_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.ProfissionalSistema.Arts.ToList().ForEach(x => x.SaldoRA = 0);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_Nao_Estiver_Valido_O_Passo1_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.CulturaIDIAGRO = null;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_A_Receita_Ja_Possuir_Mais_Que_Duas_Recomendacoes_Retornar_Quebra_De_Regra()
        {
            var raBD = ReceitaPendente();
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());
            raBD.RecomendacoesTecnicas.Add(RecomendacaoValida());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(raBD);

            var ra = service.AdicionarRecomendacaoTecnica(RecomendacaoValida(), usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_E_O_Estado_Nao_For_Valido_Da_Recomendacao_Retornar_Quebra_De_Regra()
        {

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());
            var recomendacaoview = RecomendacaoValida();
            recomendacaoview.ProdutoIDIAGRO = 0;

            var ra = service.AdicionarRecomendacaoTecnica(recomendacaoview, usuarioLogado);

            Assert.False(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());
            var recomendacaoview = RecomendacaoValida();

            var ra = service.AdicionarRecomendacaoTecnica(recomendacaoview, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_A_Ultima_Recomendacao_Deve_Ser_A_Informada()
        {

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());
            var recomendacaoview = RecomendacaoValida();

            var ra = service.AdicionarRecomendacaoTecnica(recomendacaoview, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(recomendacaoview.ProdutoIDIAGRO,ra.RecomendacoesTecnicas.Last().ProdutoIDIAGRO);
            Assert.AreEqual(recomendacaoview.UnidadeMedidaTotalID, ra.RecomendacoesTecnicas.Last().UnidadeMedidaTotalID);
            Assert.AreEqual(recomendacaoview.UnidadeMedidaDoseID, ra.RecomendacoesTecnicas.Last().UnidadeMedidaDoseID);
            Assert.AreEqual(recomendacaoview.UnidadeMedidaVolumeCaladaID, ra.RecomendacoesTecnicas.Last().UnidadeMedidaVolumeCaladaID);
            Assert.AreEqual(recomendacaoview.ModalidadeIDIAGRO, ra.RecomendacoesTecnicas.Last().ModalidadeIDIAGRO);
            Assert.AreEqual(recomendacaoview.ModalidadeDescricao, ra.RecomendacoesTecnicas.Last().ModalidadeDescricao);
            Assert.AreEqual(recomendacaoview.QuantidadeTotal, ra.RecomendacoesTecnicas.Last().QuantidadeTotal);
            Assert.AreEqual(recomendacaoview.AreaTratar, ra.RecomendacoesTecnicas.Last().AreaTratar);
            Assert.AreEqual(recomendacaoview.IntervaloSeguranca, ra.RecomendacoesTecnicas.Last().IntervaloSeguranca);
            Assert.AreEqual(recomendacaoview.VolumeCalda, ra.RecomendacoesTecnicas.Last().VolumeCalda);
            Assert.AreEqual(recomendacaoview.ClasseAgronomicaDescricao, ra.RecomendacoesTecnicas.Last().ClasseAgronomicaDescricao);
            Assert.AreEqual(recomendacaoview.ClasseAgronomicaIDIAGRO, ra.RecomendacoesTecnicas.Last().ClasseAgronomicaIDIAGRO);
            Assert.AreEqual(recomendacaoview.ClasseToxicologicaDescricao, ra.RecomendacoesTecnicas.Last().ClasseToxicologicaDescricao);
            Assert.AreEqual(recomendacaoview.ClasseToxicologicaIDIAGRO, ra.RecomendacoesTecnicas.Last().ClasseToxicologicaIDIAGRO);
            Assert.AreEqual(recomendacaoview.DiagnosticoDescricao, ra.RecomendacoesTecnicas.Last().DiagnosticoDescricao);
            Assert.AreEqual(recomendacaoview.DiagnosticoIDIAGRO, ra.RecomendacoesTecnicas.Last().DiagnosticoIDIAGRO);
            Assert.AreEqual(recomendacaoview.Dose, ra.RecomendacoesTecnicas.Last().Dose);
            Assert.AreEqual(recomendacaoview.EpocaAplicacao, ra.RecomendacoesTecnicas.Last().EpocaAplicacao);
            Assert.AreEqual(recomendacaoview.InstrucoesAplicacaoAerea, ra.RecomendacoesTecnicas.Last().InstrucoesAplicacaoAerea);
            Assert.AreEqual(recomendacaoview.Observacao, ra.RecomendacoesTecnicas.Last().Observacao);
        }

        [Test]
        public void Ao_Adicionar_Uma_Recomendacao_Tecnica_A_Situacao_Do_RA_Deve_Ser_Pendente()
        {

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ReceitaPendente());
            var recomendacaoview = RecomendacaoValida();

            var ra = service.AdicionarRecomendacaoTecnica(recomendacaoview, usuarioLogado);

            Assert.True(ra.EhValido, ra.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceituario.PENDENTE, ra.SituacaoValorID);
           
        }

        private ReceitaAgronomicaRecomendacaoTecnica RecomendacaoValida()
        {
            return ReceitaAgronomicaRecomendacaoTecnicaBuilder
                .CriarUmaNovaReceitaAgronomicaRecomendacaoTecnicaBuilder()
                .ComReceitaAgronomicaID(1)
                .ComProdutoIDIAGRO(88)
                .ComUnidadeMedidaTotalID(5)
                .ComUnidadeMedidaDoseID(5)
                .ComUnidadeMedidaVolumeCaladaID(8)
                .ComModalidadeIDIAGRO(55)
                .ComModalidadeDescricao("Modalidade")
                .ComQuantidadeTotal(55)
                .ComAreaTratar(54545)
                .ComIntervaloSeguranca(55)
                .ComVolumeCalda(151)
                .ComClasseAgronomicaDescricao("Classe agronomica")
                .ComClasseAgronomicaIDIAGRO(656)
                .ComClasseToxicologicaDescricao("Toxico")
                .ComClasseToxicologicaIDIAGRO(55)
                .ComDiagnosticoDescricao("Diagnóstico")
                .ComDiagnosticoIDIAGRO(555)
                .ComDose(5)
                .ComEpocaAplicacao("epoca")
                .ComInstrucoesAplicacaoAerea("Instrucao")
                .ComObservacao("Observação")
                .Criar();

        }
    }
}
