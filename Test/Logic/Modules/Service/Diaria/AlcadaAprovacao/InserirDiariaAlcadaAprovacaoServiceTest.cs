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
        public void Dado_Inserir_Alçada_De_Aprovação_Em_Que_A_Área_Informada_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns((Area)null).Returns(Area());

            var alcadaAprovacao = _service.Inserir(AlcadaAprovacaoInserirTela(), _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Alçada_De_Aprovação_Em_Que_A_Área_Informada_Do_Aprovador_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area()).Returns((Area)null);

            var alcadaAprovacao = _service.Inserir(AlcadaAprovacaoInserirTela(), _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Alçada_De_Aprovação_Em_Que_A_Alçada_De_Aprovação_Já_Tenha_Sido_Cadastrada_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(true);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area()).Returns(Area());

            var alcadaAprovacao = _service.Inserir(AlcadaAprovacaoInserirTela(), _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Alçada_De_Aprovação_Realizada_A_Situação_Deve_Ser_Ativa()
        {
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area()).Returns(Area());

            var alcadaAprovacao = _service.Inserir(AlcadaAprovacaoInserirTela(), _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaAlcadaAprovacao.ATIVA, alcadaAprovacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Alçada_De_Aprovação_Realizada_Os_Campos_De_Cadastro_Devem_Estar_Válidos()
        {
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area()).Returns(Area());

            var alcadaAprovacao = _service.Inserir(AlcadaAprovacaoInserirTela(), _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, alcadaAprovacao.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, alcadaAprovacao.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Inserir_Alçada_De_Aprovação_Realizada_A_Alçada_Deve_Possuir_Aprovadores_Ativos()
        {
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area()).Returns(Area());

            var alcadaAprovacao = _service.Inserir(AlcadaAprovacaoInserirTela(), _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.AprovadoresAtivos.Any());
        }

        [Test]
        public void Dado_Inserir_Alçada_De_Aprovação_Realizada_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var alcadaAprovacaoTela = AlcadaAprovacaoInserirTela();
            _repository.Setup(_ => _.ExisteAlcada(It.IsAny<int>(), It.IsAny<ETipoParticipacao>(), It.IsAny<int>())).Returns(false);
            _areaRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area()).Returns(Area());

            var alcadaAprovacao = _service.Inserir(alcadaAprovacaoTela, _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(alcadaAprovacaoTela.AreaID, alcadaAprovacao.AreaID);
            Assert.AreEqual(alcadaAprovacaoTela.TipoParticipacaoValorID, alcadaAprovacao.TipoParticipacaoValorID);
            Assert.True(alcadaAprovacaoTela.Aprovadores.All(a => alcadaAprovacao.AprovadoresAtivos.Any(ap => ap.AreaID == a.AreaID && ap.CargoID == a.CargoID && ap.Ordem == a.Ordem)));
        }

        private DiariaAlcadaAprovacao AlcadaAprovacaoInserirTela()
        {
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(DiariaAlcadaAprovacao.MenorNumeroOrdemAprovador)
                .ComCargoID((int)ECargo.GERENTE)
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .Criar();
            return DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .AdicionarAprovador(aprovador)
                .Criar();
        }
        private Area Area()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.GERENTE)
                .ComNome(ECargo.GERENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarCargo(cargo)
                .Criar();
        }
    }
}