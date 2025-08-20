using Test.Logic.Builders.Autenticacao.Usuario;

namespace Test.Logic.Modules.Service.Tarefa
{
    using System.Linq;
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

        private readonly UsuarioLogado usuarioAutorizador = new UsuarioLogado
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
        public void Ao_Autorizar_Uma_Tarefa_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaAutorizar();
            tarefaBD.SituacaoValorID = ESituacaoTarefa.ENCERRADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Autorizar(1, ESituacaoAcaoApontamento.AUTORIZADA, string.Empty, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Uma_Tarefa_E_A_SituacaoValorApontamentoID_Do_Último_Apontamento_Valido_Nao_For_Pendente_Ou_Aguardando_Resposta_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaAutorizar();
            tarefaBD.UltimoApontamento.SituacaoValorApontamentoID = ESituacao.ATIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Autorizar(1, ESituacaoAcaoApontamento.AUTORIZADA, string.Empty, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Uma_Tarefa_E_O_Último_Apontamento_Valido_Nao_Estiver_Atribuido_Para_Usuario_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaAutorizar();
            tarefaBD.UltimoApontamento.UsuarioID = 96;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Autorizar(1, ESituacaoAcaoApontamento.AUTORIZADA, string.Empty, usuarioAutorizador);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Uma_Tarefa_E_O_Usuario_Nao_Estiver_Na_Area_Do_Último_Apontamento_Valido_Retornar_Quebra_De_Regra()
        {
            var tarefaBD = TarefaValidaParaAutorizar();
            tarefaBD.UltimoApontamento.UsuarioID = usuarioLogado.UsuarioID;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Autorizar(1, ESituacaoAcaoApontamento.AUTORIZADA, string.Empty, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Uma_Tarefa_E_O_Último_Apontamento_Deve_Ser_Encerrado_E_Um_Aontamento_Com_A_Situacao_Autorizado_Deve_Ser_Vinculado_Ao_Ultimo()
        {
            var tarefaBD = TarefaValidaParaAutorizar();

            var apontamentoID = tarefaBD.UltimoApontamento.ApontamentoID;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Autorizar(1, ESituacaoAcaoApontamento.AUTORIZADA, string.Empty, usuarioAutorizador);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());

            Assert.True(tarefa.Apontamentos.Any(x => x.ApontamentoID == apontamentoID &&
                                                     x.SituacaoValorApontamentoID == ESituacao.ENCERRADA &&
                                                   x.ApontamentosFilhos.Any(f=>f.SituacaoValorAcaoID == ESituacaoAcaoApontamento.AUTORIZADA)));
        }

        [Test]
        public void Ao_Autorizar_Uma_Tarefa_O_Apontamento_Que_Estiver_Aguardando_Aprovacao_Deve_Ficar_Pendente()
        {
            var tarefaBD = TarefaValidaParaAutorizar();

            var apontamentoID = tarefaBD.Apontamentos
                .First(x => x.SituacaoValorAcaoID == ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO).ApontamentoID;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Autorizar(1, ESituacaoAcaoApontamento.AUTORIZADA, string.Empty, usuarioAutorizador);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());

            Assert.True(tarefa.Apontamentos.Any(x => x.ApontamentoID == apontamentoID &&
                                                     x.SituacaoValorApontamentoID == ESituacao.PENDENTE));

        }

        [Test]
        public void Ao_Autorizar_Uma_Tarefa_Que_Possua_Mais_Um_Autorizador_A_SituacaoValorAcaoID_Do_Último_Apontamento_Valido_Deve_Ser_Aguardando_Aprovacao()
        {
            var tarefaBD = TarefaValidaParaAutorizar();

            var pessoaArea = PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComDataInicio(Today)
                .ComAreaID(EArea.SUPERINTENDÊNCIA.ToInt32())
                .ComPessoaID(22)
                .ComCargoID(ECargo.SUPERINTENDENTE.ToInt32())
                .Criar();

            var apontamentoAutorizacao = ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComApontamentoID(101)
                .ComArea(AreaBuilder
                    .CriarUmaNovaArea()
                    .ComAreaID(EArea.SUPERINTENDÊNCIA.ToInt32())
                    .AdicionarPessoaArea(pessoaArea)
                    .ComSituacao(ESituacaoArea.ATIVA)
                    .Criar())
                .ComSituacaoAcao(ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO)
                .ComSituacaoApontamento(ESituacao.AGUARDANDO_RESPOSTA)
                .ComUsuario(UsuarioBuilder.CriarUmNovoUsuario()
                    .ComUsuarioID(100)
                    .AdicionarPessoaArea(pessoaArea)
                    .Criar()).Criar();

            tarefaBD.Apontamentos.Add(apontamentoAutorizacao);

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Autorizar(1, ESituacaoAcaoApontamento.AUTORIZADA, string.Empty, usuarioAutorizador);

            var ultimoApontamento = tarefa.Apontamentos.First(x => x.ApontamentoID == tarefa.UltimoApontamentoID);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());

            Assert.AreEqual(ESituacao.PENDENTE, ultimoApontamento.SituacaoValorApontamentoID);
            Assert.AreEqual(ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO, ultimoApontamento.SituacaoValorAcaoID);

        }

        [Test]
        public void Ao_Nao_Autorizar_Uma_Tarefa_A_Mesma_Deve_Ficar_Com_A_Situacao_Nao_Nao_Autorizada()
        {
            var tarefaBD = TarefaValidaParaAutorizar();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefaBD);

            var tarefa = service.Autorizar(1, ESituacaoAcaoApontamento.NÃO_AUTORIZADA, string.Empty, usuarioAutorizador);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());

            Assert.AreEqual(ESituacaoTarefa.NÃO_AUTORIZADA,tarefa.SituacaoValorID);
        }
        
        private Tarefa TarefaValidaParaAutorizar()
        {

            var pessoaArea = PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComDataInicio(Today)
                .ComAreaID(6)
                .ComPessoaID(12)
                .ComCargoID(ECargo.GERENTE.ToInt32())
                .Criar();

            var apontamentoAutorizacao = ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComApontamentoID(99)
                .ComArea(AreaBuilder
                    .CriarUmaNovaArea()
                    .ComAreaID(6)
                    .AdicionarPessoaArea(pessoaArea)
                    .ComSituacao(ESituacaoArea.ATIVA)
                    .Criar())
                .ComSituacaoAcao(ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO)
                .ComSituacaoApontamento(ESituacao.PENDENTE)
                .ComUsuario(UsuarioBuilder.CriarUmNovoUsuario()
                    .ComUsuarioID(99)
                    .AdicionarPessoaArea(pessoaArea)
                    .Criar()).Criar();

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
                .AdicionarApontamento(ApontamentoBuilder
                    .CriarUmNovoApontamento()
                    .ComApontamentoID(100)
                    .ComSituacaoAcao(ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO)
                    .ComSituacaoApontamento(ESituacao.AGUARDANDO_RESPOSTA)
                    .Criar())
                .AdicionarApontamento(apontamentoAutorizacao)
                .ComUltimoApontamento(apontamentoAutorizacao)
                .ComUsuarioCadastroID(9)
                .Criar();
        }
    }
}