namespace Test.Logic.Modules.Service.Tarefa
{
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using Test.Logic.Builders.Tarefa;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Tarefa;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using static System.DateTime;
    using Commons.Util;
    public partial class TarefaServiceTest
    {

        private readonly UsuarioLogado usuarioAtribuir = new UsuarioLogado
        {
            UsuarioID = 99,
            PessoaID = 12,
            Nome = "Usuário",
            CPF = "99999999999",
            GrupoAcessoID = (int)EGrupoAcesso.CREA,
            GrupoAcessoPerfilID = (int)EGrupoPerfil.ADM,
            PerfilID = (int)EPerfil.ADMINISTRADOR,
            PessoaAreas = new List<PessoaArea>
            {
                new PessoaArea { PessoaID = 12, AreaID = (int)EArea.SECRETARIA_EXECUTIVA_DA_PRESIDÊNCIA,CargoID = ECargo.GERENTE.ToInt32(), DataInicio = Today }
            }
        };


        [Test]
        public void Ao_Atribuir_Uma_Tarefa_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaAtribuir();
            tarefaBD.SituacaoValorID = ESituacaoTarefa.ENCERRADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Atribuir(1, 5,usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atribuir_Uma_Tarefa_E_O_Usuario_Logado_Nao_Esta_Na_Area_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaAtribuir();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Atribuir(1, 5, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atribuir_Uma_Tarefa_O_Último_Apontamento_Deve_Ser_Atribuido_Para_O_Usuario()
        {
            var tarefaBD = TarefaValidaParaAtribuir();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Atribuir(1, 5, usuarioAtribuir);
            
            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(5, tarefa.UltimoApontamento.UsuarioID);
            Assert.AreEqual(ESituacaoAcaoApontamento.PENDENTE, tarefa.UltimoApontamento.SituacaoValorAcaoID);
            Assert.AreEqual(ESituacao.PENDENTE, tarefa.UltimoApontamento.SituacaoValorApontamentoID);
        }

       

        private Tarefa TarefaValidaParaAtribuir()
        {
            var apontamento = ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComApontamentoID(100)
                .ComAreaID(6)
                .ComSituacaoAcao(ESituacaoAcaoApontamento.PENDENTE)
                .ComSituacaoApontamento(ESituacao.PENDENTE)
                .Criar();

            return TarefaBuilder
                .CriarUmaNovaTarefa()
                .ComTarefaID(200000)
                .ComServicoID(45)
                .ComSituacao(ESituacaoTarefa.ATIVA)
                .ComAreaOrigemID(5)
                .ComAreaDestinoID(6)
                .ComDescricao("Teste")
                .ComPrioridade(EPrioridade.BAIXA)
                .ComDataAbertura(Today)
                .ComDataPrevisaoAtendimento(Today.AddDays(2))
                .AdicionarApontamento(apontamento)
                .ComUltimoApontamento(apontamento)
                .ComUsuarioCadastroID(9)
                .Criar();
        }
    }
}