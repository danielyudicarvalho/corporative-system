using Test.Logic.Builders.Autenticacao.Usuario;

namespace Test.Logic.Modules.Domain.Tarefa
{
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Tarefa;
    using NUnit.Framework;
    using Builders.Administracao;
    using Test.Logic.Builders.Tarefa;
    using static System.DateTime;

    public partial class TarefaTest
    {
        [Test]
        public void Dado_Alterar_Serviço_Em_Que_O_Serviço_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(null, usuario, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Serviço_Em_Que_O_Usuário_De_Cadastro_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();

            tarefa.AlterarServico(novoServico, null, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Serviço_Em_Que_O_Serviço_Informado_Seja_O_Mesmo_Deve_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(tarefa.Servico, usuario, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_O_ServicoID_Da_Tarfefa_Deve_Corresponder_Ao_Novo_Serviço_Informado()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(novoServico.ServicoID, tarefa.ServicoID);
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_O_ServicoID_Do_Último_Apontamento_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Novo_Serviço_Informado()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.True(tarefa.UltimoApontamento.ServicoID.HasValue);
            Assert.AreEqual(novoServico.ServicoID, tarefa.UltimoApontamento.ServicoID);
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_O_ServicoAnteriorID_Do_Último_Apontamento_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Antigo_Serviço()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var servicoAnteriorID = tarefa.ServicoID;
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.True(tarefa.UltimoApontamento.ServicoAnteriorID.HasValue);
            Assert.AreEqual(servicoAnteriorID, tarefa.UltimoApontamento.ServicoAnteriorID);
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_A_AreaID_Do_Último_Apontamento_Deve_Corresponder_A_Área_Do_Apontamento_Anterior()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var areaIDUltimoApontamento = tarefa.UltimoApontamento.AreaID;
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(areaIDUltimoApontamento, tarefa.UltimoApontamento.AreaID);
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_O_UsuarioID_Do_Último_Apontamento_Deve_Corresponder_Ao_Usuário_Do_Apontamento_Anterior()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var usuarioIDUltimoApontamento = tarefa.UltimoApontamento.UsuarioID;
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioIDUltimoApontamento, tarefa.UltimoApontamento.UsuarioID);
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_A_SituaçãoValorApontamentoID_Do_Último_Apontamento_Deve_Ser_Pendente()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacao.PENDENTE, tarefa.UltimoApontamento.SituacaoValorApontamentoID);
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_A_SituaçãoValorAcaoID_Do_Último_Apontamento_Deve_Ser_A_SituaçãoValorAcaoID_Do_Apontamento_Anterior()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();
            var situacaoValorAcaoID = tarefa.UltimoApontamento.SituacaoValorAcaoID;

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(situacaoValorAcaoID, tarefa.UltimoApontamento.SituacaoValorAcaoID);
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_A_DataCadastro_Do_Último_Apontamento_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, tarefa.UltimoApontamento.DataCadastro.Date);
        }

        [Test]
        public void Dado_Alterar_Serviço_Realizado_O_UsuarioCadastroID_Do_Último_Apontamento_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();

            tarefa.AlterarServico(novoServico, usuario, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, tarefa.UltimoApontamento.UsuarioCadastroID);
        }

        private Tarefa TarefaValidaParaAlterarServico()
        {
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(147852)
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarPessoaArea(usuarioLogado.PessoaAreas.First())
                .Criar();
            var apontamento = ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComApontamentoID(159852)
                .ComArea(area)
                .ComSituacaoApontamento(ESituacao.PENDENTE)
                .ComSituacaoAcao(ESituacaoAcaoApontamento.PENDENTE)
                .Criar();
            var servico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(10)
                .Criar();
            return TarefaBuilder
                .CriarUmaNovaTarefa()
                .ComUltimoApontamento(apontamento)
                .ComUltimoApontamentoID(apontamento.ApontamentoID)
                .ComSituacao(ESituacaoTarefa.ATIVA)
                .ComServico(servico)
                .Criar();
        }
    }
}