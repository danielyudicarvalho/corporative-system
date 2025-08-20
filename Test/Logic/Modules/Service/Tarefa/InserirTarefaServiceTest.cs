namespace Test.Logic.Modules.Service.Tarefa
{
    using System;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Tarefa;
    using global::Domain.Logic.Entities.Tarefa;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Test.Logic.Builders.Administracao;
    using System.Collections.Generic;
    using System.Linq;
    using Commons.Util;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using static System.DateTime;
    public partial class TarefaServiceTest
    {
        private readonly string nomeBanco = "BDteste";

        [Test]
        public void Ao_Inserir_Uma_Nova_Tarefa_E_Nao_Encontrar_O_Servico_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {

            servicoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var tarefa = service.Inserir(TarefaValidaParaInserir(), nomeBanco, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Inserir_Uma_Nova_Tarefa_E_Nao_Encontrar_O_Usuario_Autorizador_Retornar_Quebra_De_Regra()
        {
            servicoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ServicoValido());

            usuarioRepository.Setup(x =>
                x.ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(It.IsAny<int>(), It.IsAny<int>()));

            var tarefa = service.Inserir(TarefaValidaParaInserir(), nomeBanco, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Tarefa_Retornar_Sucesso()
        {
            servicoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ServicoValido());
            usuarioRepository.Setup(x =>
                x.ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<Usuario> {
                UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(99)
                .AdicionarPessoaArea(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                    .ComDataInicio(Today)
                    .ComAreaID(6)
                    .ComCargoID(ECargo.GERENTE.ToInt32())
                    .Criar()).Criar()}.AsQueryable());

            feriadoRepository.Setup(x => x.ObterTodasDatasSemExpedienteRestantesDoAnoAtual()).Returns(new List<DateTime>());

            var tarefa = service.Inserir(TarefaValidaParaInserir(), nomeBanco, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Tarefa_A_Siutuacao_Da_Mesma_Deve_Estar_Ativa()
        {
            servicoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ServicoValido());
            usuarioRepository.Setup(x =>
                x.ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<Usuario> {
                UsuarioBuilder.CriarUmNovoUsuario()
                    .ComUsuarioID(99)
                    .AdicionarPessoaArea(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                        .ComDataInicio(Today)
                        .ComAreaID(6)
                        .ComCargoID(ECargo.GERENTE.ToInt32())
                        .Criar()).Criar()}.AsQueryable());

            feriadoRepository.Setup(x => x.ObterTodasDatasSemExpedienteRestantesDoAnoAtual()).Returns(new List<DateTime>());

            var tarefa = service.Inserir(TarefaValidaParaInserir(), nomeBanco, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTarefa.ATIVA,tarefa.SituacaoValorID);
        }
        
        [Test]
        public void Ao_Inserir_Uma_Nova_Tarefa_E_Possuir_Autorizacao_Deve_Possuir_Dois_Apontamentos()
        {
            servicoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ServicoValido());
            usuarioRepository.Setup(x =>
                x.ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<Usuario> {
                UsuarioBuilder.CriarUmNovoUsuario()
                    .ComUsuarioID(99)
                    .AdicionarPessoaArea(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                        .ComDataInicio(Today)
                        .ComAreaID(6)
                        .ComCargoID(ECargo.GERENTE.ToInt32())
                        .Criar()).Criar()}.AsQueryable());

            feriadoRepository.Setup(x => x.ObterTodasDatasSemExpedienteRestantesDoAnoAtual()).Returns(new List<DateTime>());

            var tarefa = service.Inserir(TarefaValidaParaInserir(), nomeBanco, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.True(tarefa.Apontamentos.Count ==2);
            Assert.True(tarefa.Apontamentos.Any(x=>x.SituacaoValorAcaoID == ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO));
            Assert.True(tarefa.Apontamentos.Any(x => x.SituacaoValorApontamentoID == ESituacao.AGUARDANDO_RESPOSTA));
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Tarefa_A_E_Nao_Possuir_Autorizacao_Deve_Um_Apontamento()
        {

            var servico = ServicoValido();
            servico.Aprovadores.Clear();

            servicoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(servico);
            usuarioRepository.Setup(x =>
                x.ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(It.IsAny<int>(), It.IsAny<int>()));

            feriadoRepository.Setup(x => x.ObterTodasDatasSemExpedienteRestantesDoAnoAtual()).Returns(new List<DateTime>());

            var tarefa = service.Inserir(TarefaValidaParaInserir(), nomeBanco, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.True(tarefa.Apontamentos.Count == 1);
            Assert.True(tarefa.Apontamentos.Any(x => x.SituacaoValorAcaoID == ESituacaoAcaoApontamento.PENDENTE));
            Assert.True(tarefa.Apontamentos.Any(x => x.SituacaoValorApontamentoID == ESituacao.PENDENTE));
        }

        private Servico ServicoValido()
        {
            return ServicoBuilder.CriarUmNovoServico()
                .ComArprovador(6,ECargo.GERENTE.ToInt32(),1)
                .ComSituacao(ESituacao.ATIVO)
                .ComServicoID(45)
                .ComHoraPrevistaAtendimento(12)
                .Criar();
        }

        private Tarefa TarefaValidaParaInserir()
        {
            return TarefaBuilder
                .CriarUmaNovaTarefa()
                .ComServicoID(45)
                .ComAreaOrigemID(5)
                .ComAreaDestinoID(6)
                .ComDescricao("Teste")
                .ComPrioridade(EPrioridade.BAIXA)
                .ComDataAbertura(Today)
                .ComDataPrevisaoAtendimento(Today.AddDays(2))
                .ComUsuarioCadastroID(9)
                .Criar();
        }
    }
}