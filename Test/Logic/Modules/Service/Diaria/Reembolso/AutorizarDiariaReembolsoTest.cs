namespace Test.Logic.Modules.Service.Diaria.Reembolso
{
    using Builders.Administracao;
    using Builders.Diaria;
    using Builders.Diaria.Reembolso;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaReembolsoServiceTest
    {
        [Test]
        public void Dado_Autorizar_Reembolso_Em_Que_O_Usuário_Logado_Não_Possua_Cargo_Autorizador_Deve_Retornar_Quebra_De_Regra()
        {
            var autorizador = DiariaAutorizador();
            autorizador.AdicionarQuebraDeRegra("Não possui cargo para autorizar!");
            var reembolso = ReembolsoValidoParaAutorizar();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(autorizador);
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);

            reembolso = _service.Autorizar(new List<DiariaReembolso> { ReembolsoAutorizado() }, _usuarioLogado);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Autorizar_Reembolso_Em_Que_O_Reembolso_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var reembolso = _service.Autorizar(new List<DiariaReembolso> { ReembolsoAutorizado() }, _usuarioLogado);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Autorizar_Reembolso_Realizado_A_Situação_De_Autorização_Do_Reembolso_Deve_Estar_Preenchida_E_Deve_Ser_Autorizado()
        {
            var reembolso = ReembolsoValidoParaAutorizar();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);

            reembolso = _service.Autorizar(new List<DiariaReembolso> { ReembolsoAutorizado() }, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.SituacaoAutorizacaoValorID.HasValue);
            Assert.AreEqual(ESituacaoDiariaReembolsoAutorizacao.AUTORIZADO, reembolso.SituacaoAutorizacaoValorID);
        }

        [Test]
        public void Dado_Autorizar_Reembolso_Realizado_A_Data_De_Autorização_Do_Reembolso_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            var reembolso = ReembolsoValidoParaAutorizar();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);

            reembolso = _service.Autorizar(new List<DiariaReembolso> { ReembolsoAutorizado() }, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DataAutorizacao.HasValue);
            Assert.AreEqual(Today, reembolso.DataAutorizacao.Value.Date);
        }

        [Test]
        public void Dado_Autorizar_Reembolso_Realizado_O_Usuário_Autorizador_Do_Reembolso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var reembolso = ReembolsoValidoParaAutorizar();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);

            reembolso = _service.Autorizar(new List<DiariaReembolso> { ReembolsoAutorizado() }, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.UsuarioAutorizadorID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioAutorizadorID);
        }

        [Test]
        public void Dado_Autorizar_Reembolso_Realizado_O_Autorizador_Do_Reembolso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Autorizador_Informado()
        {
            var reembolso = ReembolsoValidoParaAutorizar();
            var autorizador = DiariaAutorizador();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(autorizador);
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);

            reembolso = _service.Autorizar(new List<DiariaReembolso> { ReembolsoAutorizado() }, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DiariaAutorizadorID.HasValue);
            Assert.AreEqual(autorizador.DiariaAutorizadorID, reembolso.DiariaAutorizadorID);
        }

        [Test]
        public void Dado_Autorizar_Reembolso_Realizado_O_Reembolso_Deve_Possuir_Histórico_Valido()
        {
            var reembolso = ReembolsoValidoParaAutorizar();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);

            reembolso = _service.Autorizar(new List<DiariaReembolso> { ReembolsoAutorizado() }, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.Historicos.Any(h => h.SituacaoValorID == ESituacaoDiariaReembolso.AUTORIZADO));
        }

        [Test]
        public void Dado_Autorizar_Reembolso_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reembolso = ReembolsoValidoParaAutorizar();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);

            reembolso = _service.Autorizar(new List<DiariaReembolso> { ReembolsoAutorizado() }, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.UsuarioAtualizacaoID.HasValue);
            Assert.True(reembolso.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, reembolso.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioAtualizacaoID);
        }

        private DiariaAutorizador DiariaAutorizador()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoEnum(ECargo.PRESIDENTE)
                .Criar();
            return DiariaAutorizadorBuilder
                .CriarUmaNovaDiariaAutorizador()
                .ComDiariaAutorizadorID(5)
                .ComCargo(cargo)
                .Criar();
        }
        private DiariaReembolso ReembolsoAutorizado()
        {
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComSituacaoAutorizacao(ESituacaoDiariaReembolsoAutorizacao.AUTORIZADO)
                .Criar();
        }
        private DiariaReembolso ReembolsoValidoParaAutorizar()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComSolicitacao(solicitacao)
                .ComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO)
                .Criar();
        }
    }
}