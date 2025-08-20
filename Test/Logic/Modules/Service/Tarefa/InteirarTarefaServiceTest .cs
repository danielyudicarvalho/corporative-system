namespace Test.Logic.Modules.Service.Tarefa
{
    using System;
    using Moq;
    using NUnit.Framework;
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
    using System.Collections.Generic;
    using Commons.Util;
    public partial class TarefaServiceTest
    {
        private readonly UsuarioLogado usuarioInteirar = new UsuarioLogado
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
        public void Ao_Inteirar_Uma_Tarefa_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaInteirar();
            tarefaBD.SituacaoValorID = ESituacaoTarefa.ENCERRADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Inteirar(ApontamentoTela(),string.Empty,usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inteirar_Uma_Tarefa_E_O_Usuario_Logado_Nao_Esta_Na_Area_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaInteirar();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Inteirar(ApontamentoTela(), string.Empty, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }
        
        //[Test]
        //public void _Ao_Inteirar_Uma_Tarefa_E_O_Usuario_Logado_Nao_Esta_Na_Area_Retornar_Quebra_De_Regra()
        //{
        //    var tarefaBD = TarefaValidaParaInteirar();

        //    repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

        //    var tarefa = service.Inteirar(ApontamentoTela(), string.Empty, usuarioInteirar);

        //    Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Ao_Inteirar_Uma_Tarefa_O_Último_Apontamento_Deve_Ser_O_Informado()
        {
            var tarefaBD = TarefaValidaParaInteirar();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Inteirar(ApontamentoTela(), string.Empty, usuarioInteirar);

            var apontamentoTela = ApontamentoTela();

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(apontamentoTela.Descricao,tarefa.UltimoApontamento.Descricao);
            Assert.AreEqual(apontamentoTela.DataApontamento, tarefa.UltimoApontamento.DataApontamento);
            Assert.AreEqual(apontamentoTela.PrioridadeValorID, tarefa.UltimoApontamento.PrioridadeValorID);
            Assert.AreEqual(apontamentoTela.SituacaoValorAcaoID, tarefa.UltimoApontamento.SituacaoValorAcaoID);
            Assert.AreEqual(apontamentoTela.HoraGastaApontamento, tarefa.UltimoApontamento.HoraGastaApontamento);
        }

        [Test]
        public void Ao_Inteirar_Uma_Tarefa_O_Encerrando_A_Mesma_Deve_Ficar_Com_A_Situacao_Encerrada()
        {
            var tarefaBD = TarefaValidaParaInteirar();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);
            var apontamentoTela = ApontamentoTela();
            apontamentoTela.SituacaoValorAcaoID = ESituacaoAcaoApontamento.ENCERRADA;
            var tarefa = service.Inteirar(apontamentoTela, string.Empty, usuarioInteirar);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTarefa.ENCERRADA, tarefa.SituacaoValorID);

        }

        private Apontamento ApontamentoTela()
        {
            return ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComTarefaID(1)
                .ComDescricao("teste")
                .ComDataApontamento(Today)
                .ComPrioridade(EPrioridade.MÉDIA)
                .ComSituacaoAcao(ESituacaoAcaoApontamento.EM_ANDAMENTO)
                .ComHoraGastaApontamento(new TimeSpan(0,4,0))
                .Criar();
        }

        private Tarefa TarefaValidaParaInteirar()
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