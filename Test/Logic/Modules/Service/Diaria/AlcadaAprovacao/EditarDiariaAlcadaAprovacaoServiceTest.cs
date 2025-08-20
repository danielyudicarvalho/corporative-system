namespace Test.Logic.Modules.Service.Diaria.AlcadaAprovacao
{
    using Builders.Administracao;
    using Builders.Diaria.AlcadaAprovacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaAlcadaAprovacaoServiceTest
    {
        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Em_Que_A_Alçada_De_Aprovação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns(AreaEditar());

            var alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Em_Que_A_Alçada_De_Aprovação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            alcadaAprovacao.SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns(AreaEditar());

            alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Em_Que_A_Área_Informada_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns((Area)null).Returns(AreaEditar());

            alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Em_Que_A_Área_Informada_Do_Aprovador_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns((Area)null);

            alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Em_Que_A_Alçada_De_Aprovação_Já_Tenha_Sido_Cadastrada_E_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(true);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns(AreaEditar());

            alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Realizada_A_Situação_Não_Deve_Sofrer_Alteração()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            var situacaoAnterior = alcadaAprovacao.SituacaoValorID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns(AreaEditar());

            alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(situacaoAnterior, alcadaAprovacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Estar_Válidos()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns(AreaEditar());

            alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.DataAtualizacao.HasValue);
            Assert.True(alcadaAprovacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, alcadaAprovacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, alcadaAprovacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Realizada_A_Alçada_Deve_Possuir_Aprovadores_Ativos()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns(AreaEditar());

            alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.AprovadoresAtivos.Any());
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Realizada_A_Alçada_Em_Que_O_Aprovador_Tenha_Sido_Excluído_Deve_Haver_Aprovadores_Cancelados()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns(AreaEditar());

            alcadaAprovacao = _service.Editar(AlcadaAprovacaoEditarTela(), _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.AprovadoresCancelados.Any());
        }

        [Test]
        public void Dado_Editar_Alçada_De_Aprovação_Realizada_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var alcadaAprovacaoTela = AlcadaAprovacaoEditarTela();
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaEditar()).Returns(AreaEditar());

            alcadaAprovacao = _service.Editar(alcadaAprovacaoTela, _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(alcadaAprovacaoTela.AreaID, alcadaAprovacao.AreaID);
            Assert.AreEqual(alcadaAprovacaoTela.TipoParticipacaoValorID, alcadaAprovacao.TipoParticipacaoValorID);
            Assert.True(alcadaAprovacaoTela.Aprovadores.All(a => alcadaAprovacao.AprovadoresAtivos.Any(ap => ap.AreaID == a.AreaID && ap.CargoID == a.CargoID && ap.Ordem == a.Ordem)));
        }

        private DiariaAlcadaAprovacao AlcadaAprovacaoEditarTela()
        {
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(DiariaAlcadaAprovacao.MenorNumeroOrdemAprovador)
                .ComCargoID((int)ECargo.SUPERVISOR)
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .Criar();
            return DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .ComTipoParticipacao(ETipoParticipacao.Câmara_especializada)
                .AdicionarAprovador(aprovador)
                .Criar();
        }
        private DiariaAlcadaAprovacao AlcadaAprovacaoValidaParaEdicao()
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
        private Area AreaEditar()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.SUPERVISOR)
                .ComNome(ECargo.SUPERVISOR.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .ComDescricao(EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarCargo(cargo)
                .Criar();
        }
    }
}