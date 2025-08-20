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
    using Test.Logic.Builders.Administracao;
    using static System.DateTime;
    using Commons.Util;
    public partial class TarefaServiceTest
    {
        private readonly UsuarioLogado usuarioTransferir = new UsuarioLogado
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
        public void Ao_Transferir_Uma_Tarefa_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaTransferencia();
            tarefaBD.SituacaoValorID = ESituacaoTarefa.ENCERRADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Transferir(1,EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32(), EServico.Auto_de_Infração.ToInt32(),usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Transferir_Uma_Tarefa_E_O_Usuario_Logado_Nao_Esta_Na_Area_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaTransferencia();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Transferir(1, EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32(), EServico.Auto_de_Infração.ToInt32(), usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Transferir_Uma_Tarefa_E_A_Area_For_A_Mesma_Que_Atual_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaTransferencia();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Transferir(1, EArea.SECRETARIA_EXECUTIVA_DA_PRESIDÊNCIA.ToInt32(), EServico.Auto_de_Infração.ToInt32(), usuarioTransferir);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Transferir_Uma_Tarefa_O_Último_Apontamento_Deve_Ser_Para_Area_Informada()
        {
            var tarefaBD = TarefaValidaParaTransferencia();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Transferir(1, EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32(), EServico.Auto_de_Infração.ToInt32(), usuarioTransferir);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32(), tarefa.UltimoApontamento.AreaID);
            Assert.AreEqual(EServico.Auto_de_Infração.ToInt32(), tarefa.UltimoApontamento.ServicoID);
            Assert.AreEqual(ESituacaoAcaoApontamento.TRANSFERIDA, tarefa.UltimoApontamento.SituacaoValorAcaoID);
            Assert.AreEqual(ESituacao.PENDENTE, tarefa.UltimoApontamento.SituacaoValorApontamentoID);
        }

        private Tarefa TarefaValidaParaTransferencia()
        {
            var apontamento = ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComApontamentoID(100)
                .ComAreaID(6)
                .ComArea(AreaBuilder.CriarUmaNovaArea()
                    .ComSituacao(ESituacaoArea.ATIVA)
                    .ComAreaID(EArea.SECRETARIA_EXECUTIVA_DA_PRESIDÊNCIA.ToInt32())
                    .ComDescricao(EArea.SECRETARIA_EXECUTIVA_DA_PRESIDÊNCIA.Descricao())
                    .AdicionarPessoaArea(PessoaAreaBuilder
                        .CriarUmaNovaPessoaArea()
                        .ComPessoaID(usuarioTransferir.PessoaID)
                        .Criar())
                    .Criar())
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