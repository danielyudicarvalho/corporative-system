using Test.Logic.Builders.Autenticacao.Usuario;

namespace Test.Logic.Modules.Service.Diaria.Autorizador
{
    using System.Linq;
    using Builders.Administracao;
    using Builders.Diaria;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaAutorizadorServiceTest
    {
        [Test]
        public void Ao_Verificar_Se_Usuario_Pode_Autorizar_Diaria_E_Não_Possuiar_Registro_Diaria_Autorizador_Ativo_Ativo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterUltimoAtivo());

            var autorizador = _service.VerificaSeUsuarioLogadoPodeAutorizarDiaria(_usuarioLogado);

            Assert.False(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Verificar_Se_Usuario_Pode_Autorizar_Diaria_E_Não_For_Possível_Obter_O_Usuario_Da_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterUltimoAtivo()).Returns(DiariaAutorizadorAtivoBD());

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var autorizador = _service.VerificaSeUsuarioLogadoPodeAutorizarDiaria(_usuarioLogado);

            Assert.False(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Verificar_Se_Usuario_Pode_Autorizar_Diaria_E_O_Usuario_Não_Possuir_O_Cargo_Correspondente_A_Autorizacao_Em_Alguma_Area_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterUltimoAtivo()).Returns(DiariaAutorizadorAtivoBD());

            var usuario = UsuarioBD();
            usuario.PessoaFisica.PessoasAreas.First().CargoID = ECargo.PROGRAMADOR.ToInt16();

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var autorizador = _service.VerificaSeUsuarioLogadoPodeAutorizarDiaria(_usuarioLogado);

            Assert.False(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Verificar_Se_Usuario_Pode_Autorizar_Diária_E_O_Usuario_Possuir_O_Cargo_Correspondente_A_Autorizacao_Em_Alguma_Area_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterUltimoAtivo()).Returns(DiariaAutorizadorAtivoBD());

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioBD());

            var autorizador = _service.VerificaSeUsuarioLogadoPodeAutorizarDiaria(_usuarioLogado);

            Assert.True(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }


        private DiariaAutorizador DiariaAutorizadorAtivoBD()
        {
            return DiariaAutorizadorBuilder.CriarUmaNovaDiariaAutorizador()
                .ComDiariaAutorizadorID(5)
                .ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.PRESIDENTE).Criar())
                .ComSituacao(ESituacaoDiariaAutorizador.ATIVO)
                .Criar();
        }

        private Usuario UsuarioBD()
        {
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoaAreaID(8)
                .ComDataInicio(Today.AddDays(-60))
                .ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.PRESIDENTE).Criar())
                .ComArea(AreaBuilder.CriarUmaNovaArea().ComSituacao(ESituacaoArea.ATIVA).ComAreaID(EArea.PRESIDÊNCIA.ToInt16()).ComDescricao(EArea.PRESIDÊNCIA.Descricao()).Criar())
                .Criar();

            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("José Maria")
                .ComCpf("91576516202")
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
        }


    }
}