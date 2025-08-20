namespace Test.Logic.Modules.Service.Tarefa
{
    using Moq;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    public partial class TarefaServiceTest
    {
        [Test]
        public void Ao_Cancelar_Uma_Tarefa_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaInteirar();
            tarefaBD.SituacaoValorID = ESituacaoTarefa.ENCERRADA;
            tarefaBD.UsuarioCadastroID = usuarioLogado.UsuarioID;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Cancelar(1,usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Uma_Tarefa_E_O_Usuario_Logado_Nao_For_O_Mesmo_Que_Cadastrou_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaInteirar();
            tarefaBD.UsuarioCadastroID = 128998;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Cancelar(1, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Cancelar_Uma_Tarefa_E_A_Mesma_Possuir_Mais_De_Um_Apontamento_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaInteirar();
            tarefaBD.UsuarioCadastroID = usuarioLogado.UsuarioID;
            tarefaBD.Apontamentos.Add(ApontamentoTela());

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Cancelar(1, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Uma_Tarefa_E_A_Mesma_Deve_Ficar_Com_A_Situacao_Cancelada()
        {
            var tarefaBD = TarefaValidaParaInteirar();
            tarefaBD.UsuarioCadastroID = usuarioLogado.UsuarioID;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Cancelar(1, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTarefa.CANCELADA, tarefa.SituacaoValorID);

        }




    }
}