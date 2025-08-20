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
    public class ClassificarTarefaTest
    {
        [Test]
        public void Ao_Classificar_Uma_Tarefa_E_Não_Informar_O_Tipo_Tarefa_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var classificacao = TarefaClassificacaoValida();
            classificacao.TarefaTipoValorID = 0;

            tarefa.AdicionarClassificacao(classificacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Classificar_Uma_Tarefa_E_Não_Informar_O_Sprint_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var classificacao = TarefaClassificacaoValida();
            classificacao.Sprint = 0;

            tarefa.AdicionarClassificacao(classificacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Classificar_Uma_Tarefa_E_Não_Informar_Situação_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var classificacao = TarefaClassificacaoValida();
            classificacao.SituacaoValorID = 0;

            tarefa.AdicionarClassificacao(classificacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Classificar_Uma_Tarefa_E_Não_Informar_Data_De_Cadastro_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var classificacao = TarefaClassificacaoValida();
            classificacao.DataCadastro = MinValue;

            tarefa.AdicionarClassificacao(classificacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Classificar_Uma_Tarefa_E_Não_Informar_Usuario_De_Cadastro_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var classificacao = TarefaClassificacaoValida();
            classificacao.UsuarioCadastroID = 0;

            tarefa.AdicionarClassificacao(classificacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Classificar_Uma_Tarefa_E_Não_Informar_Usuario_Responsavel_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaClassificar();

            var classificacao = TarefaClassificacaoValida();
            classificacao.UsuarioResponsavelID = 0;

            tarefa.AdicionarClassificacao(classificacao);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Classificar_Uma_Tarefa_Valida_Retornar_Sucesso()
        {
            var tarefa = TarefaValidaParaClassificar();
            var classificacao = TarefaClassificacaoValida();
            tarefa.AdicionarClassificacao(classificacao);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Classificar_Uma_Tarefa_A_Mesma_Deve_Ser_Adicionada_Na_Colecao()
        {
            var tarefa = TarefaValidaParaClassificar();
            var classificacao = TarefaClassificacaoValida();
            tarefa.AdicionarClassificacao(classificacao);

            Assert.True(tarefa.Classificacoes.Any(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Classificar_Uma_Tarefa_A_Mesma_Deve_Ser_A_Ultima_Valida()
        {
            var tarefa = TarefaValidaParaClassificar();
            var classificacao = TarefaClassificacaoValida();
            tarefa.AdicionarClassificacao(classificacao);

            Assert.True(tarefa.UltimaClassificacao != null, tarefa.ObterMensagensPorExtenso());
        }
        public TarefaClassificacao TarefaClassificacaoValida()
        {
            return TarefaClassificacaoBuilder
                .CriarUmaNovaTarefaClassificacao()
                .ComDataCadastro(Now)
                .ComSituacaoValorID(ESituacaoClassificacaoTarefa.EM_ANÁLISE)
                .ComTarefaTipoValorID(ETipoClassificacaoTarefa.Correção_de_Informação)
                .ComSprint(15)
                .ComUsuarioCadastroID(55)
                .ComUsuarioResponsavelID(99)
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