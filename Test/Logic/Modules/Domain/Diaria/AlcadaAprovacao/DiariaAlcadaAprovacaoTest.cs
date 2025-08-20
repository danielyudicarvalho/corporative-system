namespace Test.Logic.Modules.Domain.Diaria.AlcadaAprovacao
{
    using Builders.Administracao;
    using Builders.Diaria.AlcadaAprovacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaAlcadaAprovacaoTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DiariaAlcadaAprovacaoTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_AreaID_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.AreaID = 0;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_Área_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Area = null;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_Área_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Area.SituacaoValorID = ESituacaoArea.CANCELADA;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_Tipo_Da_Participação_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.TipoParticipacaoValorID = 0;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_Nenhum_Aprovador_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.Clear();

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_Possua_Aprovador_Duplicado_Por_Cargo_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var aprovador = alcadaAprovacao.Aprovadores.First();
            aprovador.Ordem++;
            alcadaAprovacao.Aprovadores.Add(alcadaAprovacao.Aprovadores.First());

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_Possua_Aprovador_Duplicado_Por_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.PRESIDENTE)
                .ComNome(ECargo.PRESIDENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.PRESIDÊNCIA)
                .ComDescricao(EArea.PRESIDÊNCIA.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarCargo(cargo)
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(alcadaAprovacao.Aprovadores.First().Ordem)
                .ComCargo(cargo)
                .ComArea(area)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            alcadaAprovacao.Aprovadores.Add(aprovador);

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_Menor_Ordem_Do_Aprovador_Seja_Maior_Que_A_Ordem_Inicial_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.Last().Ordem = DiariaAlcadaAprovacao.MenorNumeroOrdemAprovador + 1;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_Menor_Ordem_Do_Aprovador_Seja_Menor_Que_A_Ordem_Inicial_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.Last().Ordem = DiariaAlcadaAprovacao.MenorNumeroOrdemAprovador - 1;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_Possua_Aprovador_Com_Ordem_Incorreta_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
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
                .ComOrdem(alcadaAprovacao.Aprovadores.First().Ordem + 2)
                .ComCargo(cargo)
                .ComArea(area)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            alcadaAprovacao.Aprovadores.Add(aprovador);

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_Ordem_Do_Aprovador_Seja_Menor_Que_Zero_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.First().Ordem = -1;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_AreaID_Do_Aprovador_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.First().AreaID = 0;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_Área_Do_Aprovador_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.First().Area = null;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_Área_Do_Aprovador_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.First().Area.SituacaoValorID = ESituacaoArea.CANCELADA;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_CargoID_Do_Aprovador_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.First().CargoID = 0;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_Cargo_Do_Aprovador_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.First().Cargo = null;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_Cargo_Do_Aprovador_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.Aprovadores.First().Cargo.SituacaoValorID = ESituacaoCargo.CANCELADO;

            alcadaAprovacao.EstadoValido();

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();

            alcadaAprovacao.EstadoValido();

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        private DiariaAlcadaAprovacao AlcadaAprovacaoValida()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.GERENTE)
                .ComNome(ECargo.GERENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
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
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .AdicionarAprovador(aprovador)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}