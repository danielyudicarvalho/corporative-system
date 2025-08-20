namespace Test.Logic.Modules.Service.Diaria.Prestacao
{
    using Test.Logic.Builders.Cadastro;
    using System.Linq;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using Test.Logic.Builders.Diaria.AlcadaAprovacao;
    using System;
    using Moq;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Test.Logic.Builders.Diaria.Prestacao;
    using Test.Logic.Builders.Diaria.Solicitacao;
    using Test.Logic.Builders.Processo.Administrativo;
    using static System.DateTime;
    public partial class PrestacaoContaDiariaTest
    {
        [Test]
        public void Ao_Confirmar_Uma_Prestacao_De_Contas_E_Nao_Encontrar_A_Mesma_Na_Base_De_Dados_Retornar_Quebra_De_Dados()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.Confirmar(Guid.NewGuid(), null,  _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Uma_Prestacao_De_Contas_E_A_Situacao_Da_Mesma_Nao_For_AGUARDANDO_CONFIRMAÇÃO_Retornar_Quebra_De_Dados()
        {
            var diaria = SolicitacaoValidaParaConferencia();
            diaria.SituacaoValorID = ESituacaoDiariaSolicitacao.REJEITADA;

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(diaria);

            var solicitacao = _service.Confirmar(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Uma_Prestacao_De_Contas_E_Nao_For_Possivel_Obter_O_Usuario_Retornar_Quebra_De_Dados()
        {
            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Confirmar(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Uma_Prestacao_De_Contas_E_O_Usuario_Nao_Possuir_Nao_Possuir_O_Cargo_Do_Primeiro_Aprovador_Retornar_Quebra_De_Dados()
        {
            var usuario = UsuarioConferencia();

            usuario.PessoaFisica.PessoasAreas.First().CargoID = ECargo.ADVOGADO.ToInt32();

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Confirmar(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Uma_Prestacao_De_Contas_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Confirmar(Guid.NewGuid(), null, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Uma_Prestacao_De_Contas_A_Situacao_Da_Diaria_Deve_Ser_AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Confirmar(Guid.NewGuid(), null, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS,solicitacao.SituacaoValorID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS, solicitacao.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Confirmar_Uma_Prestacao_De_Contas_UsuarioConferenciaID_Deve_Ser_Igual_Ao_Usuario_Logado()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Confirmar(Guid.NewGuid(), null, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.PrestacaoContaValida.UsuarioConferenciaID);
        }

        [Test]
        public void Ao_Confirmar_Uma_Prestacao_De_Contas_DataConferencia_Deve_Ser_Igual_Today()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Confirmar(Guid.NewGuid(), null, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, solicitacao.PrestacaoContaValida.DataConferencia.Value.Date);
        }


        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_E_Nao_Encontrar_A_Mesma_Na_Base_De_Dados_Retornar_Quebra_De_Dados()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.Refazer(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_E_A_Situacao_Da_Mesma_Nao_For_AGUARDANDO_CONFIRMAÇÃO_Retornar_Quebra_De_Dados()
        {
            var diaria = SolicitacaoValidaParaConferencia();
            diaria.SituacaoValorID = ESituacaoDiariaSolicitacao.REJEITADA;

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(diaria);

            var solicitacao = _service.Refazer(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_E_Nao_For_Possivel_Obter_O_Usuario_Retornar_Quebra_De_Dados()
        {
            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Refazer(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_E_O_Usuario_Nao_Possuir_Nao_Possuir_O_Cargo_Do_Primeiro_Aprovador_Retornar_Quebra_De_Dados()
        {
            var usuario = UsuarioConferencia();

            usuario.PessoaFisica.PessoasAreas.First().CargoID = ECargo.ADVOGADO.ToInt32();

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Refazer(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_E_Nao_Informar_A_Justificativa_Retornar_Quebra_De_Regras()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Refazer(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Refazer(Guid.NewGuid(), "Teste", _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_A_Situacao_Da_Diaria_Deve_Ser_PRESTAÇÃO_DE_CONTAS_REJEITADA()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Refazer(Guid.NewGuid(), "TESTE", _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA, solicitacao.SituacaoValorID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA, solicitacao.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_UsuarioConferenciaID_Deve_Ser_Igual_Ao_Usuario_Logado()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Refazer(Guid.NewGuid(), "teste", _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.PrestacaoContaValida.UsuarioConferenciaID);
        }

        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_DataConferencia_Deve_Ser_Igual_Today()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var solicitacao = _service.Refazer(Guid.NewGuid(), "teste", _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, solicitacao.PrestacaoContaValida.DataConferencia.Value.Date);
        }

        [Test]
        public void Ao_Refazer_Uma_Prestacao_De_Contas_ObservacaoConferencia_Deve_Ser_Igual_Ao_Informado()
        {

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UsuarioConferencia());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(SolicitacaoValidaParaConferencia());

            var justificativa = "Teste um dois";

            var solicitacao = _service.Refazer(Guid.NewGuid(), justificativa, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(justificativa, solicitacao.PrestacaoContaValida.ObservacaoConferencia);
        }


        private Usuario UsuarioConferencia()
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComAreaID(EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS.ToInt32())
                    .ComCargoID(ECargo.GERENTE.ToInt32())
                    .ComDataInicio(Today.AddYears(-1))
                    .Criar())
                .Criar();
        }

        private DiariaSolicitacao SolicitacaoValidaParaConferencia()
        {
            var alcada = DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComAreaID((int) EArea.PRESIDÊNCIA)
                .ComDiariaAlcadaAprovacaoID(15)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA)
                .ComUsuarioCadastroID(22)
                .ComDataCadastro(Now.AddDays(-6))
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .AdicionarAprovador(DiariaAlcadaAprovacaoAprovadorBuilder
                    .CriarUmaNovaDiariaAlcadaAprovacao()
                    .ComOrdem(1)
                    .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                    .ComCargo(CargoBuilder
                        .CriarUmNovoCargo()
                        .ComCargoID((int) ECargo.GERENTE)
                        .ComNome(ECargo.GERENTE.Descricao())
                        .Criar())
                    .ComArea(AreaBuilder
                        .CriarUmaNovaArea()
                        .ComAreaID((int) EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                        .ComDescricao(EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS.Descricao())
                        .Criar())
                    .Criar())
                .Criar();

            var aprovador = DiariaSolicitacaoAprovacaoBuilder.CriarUmaNovaDiariaSolicitacaoAprovacao()
                .ComAprovador(alcada.Aprovadores.First())
                .ComDataDecisao(Now.AddDays(-5))
                .ComSituacaoDecisao(ESituacaoDiariaSolicitacaoAprovacao.DEFERIDA)
                .ComUsuarioDecisaoID(1)
                .Criar();

            var prestacaoConta = DiariaPrestacaoContaBuilder
                .CriarUmaNovaPrestacaoDeContas()
                .ComDiariaPrestacaoContaID(1)
                .ComSituacaoValorID(ESituacaoDiariaPrestacaoConta.ATIVA)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProtocolo(ProtocoloBuilder.CriarUmNovoProtocolo()
                    .Criar())
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_CONFIRMAÇÃO)
                .AdicionarPrestacaoConta(prestacaoConta)
                .ComPrestacaoContaValida(prestacaoConta)
                .ComAlcadaAprovacao(alcada)
                .Criar();

            solicitacao.Aprovacoes.Add(aprovador);

            prestacaoConta.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}
