namespace Test.Logic.Modules.Domain.Diaria.AlcadaAprovacao
{
    using Builders.Administracao;
    using Builders.Diaria.AlcadaAprovacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaAlcadaAprovacaoTest
    {
        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_A_Alçada_De_Aprovação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(AlcadaAprovacaoTela(), _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_A_AreaID_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.AreaID = 0;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_A_Área_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Area = null;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_A_Área_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Area.SituacaoValorID = ESituacaoArea.CANCELADA;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_O_Tipo_Da_Participação_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.TipoParticipacaoValorID = 0;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_Nenhum_Aprovador_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Aprovadores.Clear();

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_Possua_Aprovador_Com_Ordem_Incorreta_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.ASSISTENTE_TÉCNICO)
                .ComNome(ECargo.ASSISTENTE_TÉCNICO.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_DE_INFRAESTRUTURA_LÓGICA)
                .ComDescricao(EArea.SETOR_DE_INFRAESTRUTURA_LÓGICA.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarCargo(cargo)
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(alcadaAprovacaoTela.Aprovadores.First().Ordem + 2)
                .ComCargo(cargo)
                .ComArea(area)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            alcadaAprovacaoTela.Aprovadores.Add(aprovador);

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_A_Ordem_Do_Aprovador_Seja_Menor_Que_A_Ordem_Inicial_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Aprovadores.First().Ordem = DiariaAlcadaAprovacao.MenorNumeroOrdemAprovador - 1;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_A_AreaID_Do_Aprovador_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Aprovadores.First().AreaID = 0;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_A_Área_Do_Aprovador_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Aprovadores.First().Area = null;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_A_Área_Do_Aprovador_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Aprovadores.First().Area.SituacaoValorID = ESituacaoArea.CANCELADA;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_O_CargoID_Do_Aprovador_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Aprovadores.First().CargoID = 0;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_O_Cargo_Do_Aprovador_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Aprovadores.First().Cargo = null;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_O_Cargo_Do_Aprovador_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();
            alcadaAprovacaoTela.Aprovadores.First().Cargo.SituacaoValorID = ESituacaoCargo.CANCELADO;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(AlcadaAprovacaoTela(), _usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Realizado_A_Situação_Não_Deve_Sofrer_Alteração()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var situacaoAnterior = alcadaAprovacao.SituacaoValorID;

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(AlcadaAprovacaoTela(), _usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(situacaoAnterior, alcadaAprovacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Realizado_Deve_Haver_Aprovadores_Ativos()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(AlcadaAprovacaoTela(), _usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.AprovadoresAtivos.Any());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Realizado_Em_Que_O_Aprovador_Tenha_Sido_Excluído_Deve_Haver_Aprovadores_Cancelados()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(AlcadaAprovacaoTela(), _usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.AprovadoresCancelados.Any());
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(AlcadaAprovacaoTela(), _usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.DataAtualizacao.HasValue);
            Assert.True(alcadaAprovacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, alcadaAprovacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, alcadaAprovacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Copiar_Informações_Da_Tela_De_Edição_Realizado_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var alcadaAprovacaoTela = AlcadaAprovacaoTela();

            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(AlcadaAprovacaoTela(), _usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(alcadaAprovacaoTela.AreaID, alcadaAprovacao.AreaID);
            Assert.AreEqual(alcadaAprovacaoTela.TipoParticipacaoValorID, alcadaAprovacao.TipoParticipacaoValorID);
            Assert.True(alcadaAprovacaoTela.Aprovadores.All(a => alcadaAprovacao.AprovadoresAtivos.Any(ap => ap.AreaID == a.AreaID && ap.CargoID == a.CargoID && ap.Ordem == a.Ordem)));
        }

        private DiariaAlcadaAprovacao AlcadaAprovacaoTela()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.SUPERVISOR)
                .ComNome(ECargo.SUPERVISOR.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .ComDescricao(EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarCargo(cargo)
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(DiariaAlcadaAprovacao.MenorNumeroOrdemAprovador)
                .ComCargo(cargo)
                .ComArea(area)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            return DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComArea(area)
                .ComTipoParticipacao(ETipoParticipacao.Comissões)
                .AdicionarAprovador(aprovador)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}