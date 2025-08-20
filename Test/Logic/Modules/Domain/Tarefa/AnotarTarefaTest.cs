namespace Test.Logic.Modules.Domain.Tarefa
{
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Tarefa;
    using global::Domain.Logic.Entities.Tarefa;
    using NUnit.Framework;
    using Test.Logic.Builders.Tarefa;
    using static System.DateTime;

    [TestFixture]
    public class AnotarTarefaTest
    {
        [Test]
        public void Ao_Anotar_Uma_Tarefa_E_Não_Informar_Situação_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var anotacao = TarefaAnotacaoValida();
            anotacao.SituacaoValorID = 0;

            tarefa.AdicionarAnotacao(anotacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anotar_Uma_Tarefa_Com_A_Situação_PUBLICADO_E_Não_Informar_A_Versao_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var anotacao = TarefaAnotacaoValida();
            anotacao.SituacaoValorID = ESituacaoAnotacaoTarefa.PUBLICADO;
            anotacao.VersaoID = null;

            tarefa.AdicionarAnotacao(anotacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anotar_Uma_Tarefa_Com_A_Situação_AGUARDANDO_TESTE_E_Não_Informar_O_Ambiente_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var anotacao = TarefaAnotacaoValida();
            anotacao.SituacaoValorID = ESituacaoAnotacaoTarefa.AGUARDANDO_TESTE;
            anotacao.AmbienteTesteValorID = null;

            tarefa.AdicionarAnotacao(anotacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Anotar_Uma_Tarefa_E_Não_Informar_A_Data_da_Anotacao_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var anotacao = TarefaAnotacaoValida();
            anotacao.DataAnotacao = MinValue;
            tarefa.AdicionarAnotacao(anotacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Anotar_Uma_Tarefa_E_Não_Informar_O_Usuario_da_Anotacao_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var anotacao = TarefaAnotacaoValida();
            anotacao.UsuarioResponsavelID = 0;
            tarefa.AdicionarAnotacao(anotacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anotar_Uma_Tarefa_E_Não_Informar_O_Usuario_de_Cadastro_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var anotacao = TarefaAnotacaoValida();
            anotacao.UsuarioCadastroID = 0;
            tarefa.AdicionarAnotacao(anotacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Anotar_Uma_Tarefa_Valida_Retornar_Sucesso()
        {
            var tarefa = TarefaValidaParaClassificar();
            var anotacao = TarefaAnotacaoValida();
            tarefa.AdicionarAnotacao(anotacao);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Anotar_Uma_Tarefa_A_Mesma_Deve_Ser_Adicionada_Na_Colecao()
        {
            var tarefa = TarefaValidaParaClassificar();
            var anotacao = TarefaAnotacaoValida();
            tarefa.AdicionarAnotacao(anotacao);

            Assert.True(tarefa.Anotacoes.Any(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anotar_Uma_Tarefa_A_Mesma_Deve_Ser_A_Ultima_Valida()
        {
            var tarefa = TarefaValidaParaClassificar();
            var anotacao = TarefaAnotacaoValida();
            tarefa.AdicionarAnotacao(anotacao);

            Assert.True(tarefa.UltimaAnotacao != null, tarefa.ObterMensagensPorExtenso());
        }
        public TarefaAnotacao TarefaAnotacaoValida()
        {
            return TarefaAnotacaoBuilder
                .CriarUmaNovaTarefaAnotacao()
                .ComDataAnotacao(Now)
                .ComSituacaoValorID(ESituacaoAnotacaoTarefa.AGENDADO)
                .ComAmbienteTesteValorID(EAmbienteTeste.Homologação)
                .ComVersaoID(15)
                .ComUsuarioCadastroID(55)
                .ComUsuarioResponsavelID(33)
                .ComDescricao("teste")
                .Criar();
        }

        private Tarefa TarefaValidaParaClassificar()
        {
            return TarefaBuilder
                .CriarUmaNovaTarefa()
                .ComSituacao(ESituacaoTarefa.ATIVA)
                .Criar();
        }
    }
}