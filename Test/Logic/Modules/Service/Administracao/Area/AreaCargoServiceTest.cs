namespace Test.Logic.Modules.Service.Administracao.Area
{
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using Builders.Administracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Administracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AreaCargoServiceTest : BaseAreaServiceTest
    {
        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_Que_Nao_Esteja_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var area = _service.InserirCargo(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(0).Criar(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_E_Nao_Informar_Cargo_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaValida());

            var area = _service.InserirCargo(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(10).ComQtdMaximaCargo(1).Criar(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_E_Nao_Informar_Cargo_Que_Ja_Foi_Adicionado_Retornar_Quebra_De_Regra()
        {

            var areaBD = AreaValida();
            areaBD.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComSituacao(ESituacaoCargo.ATIVO).ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.CONSELHEIRO).ComSituacao(ESituacaoCargo.ATIVO).Criar()).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var area = _service.InserirCargo(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(10).ComCargoID(ECargo.CONSELHEIRO.ToInt32()).ComQtdMaximaCargo(1).Criar(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_E_Nao_Informar_Quantidade_Maxima_De_Pessoas_Retornar_Quebra_De_Regra()
        {

            var areaBD = AreaValida();
            areaBD.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComSituacao(ESituacaoCargo.ATIVO).ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.CONSELHEIRO).ComSituacao(ESituacaoCargo.ATIVO).Criar()).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var area = _service.InserirCargo(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(10).ComCargoID(ECargo.GERENTE.ToInt32()).Criar(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_E_Informar_Um_Cargo_Pai_Que_Nao_Esta_Vinculado_Na_Area_Retornar_Quebra_De_Regra()
        {

            var areaBD = AreaValida();
            areaBD.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComSituacao(ESituacaoCargo.ATIVO).ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.CONSELHEIRO).ComSituacao(ESituacaoCargo.ATIVO).Criar()).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var area = _service.InserirCargo(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(10).ComCargoID(ECargo.GERENTE.ToInt32()).ComQtdMaximaCargo(1).ComCargoPaiID(1).Criar(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_E_Informar_Um_Cargo_Pai_Que_Nao_Esta_Ativo_No_Vinculo_Da_Area_Retornar_Quebra_De_Regra()
        {

            var areaBD = AreaValida();
            areaBD.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComSituacao(ESituacaoCargo.CANCELADO).ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.CONSELHEIRO).ComSituacao(ESituacaoCargo.ATIVO).Criar()).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var area = _service.InserirCargo(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(10).ComCargoID(ECargo.CONSELHEIRO_SUPLENTE.ToInt32()).ComQtdMaximaCargo(1).ComCargoPaiID(ECargo.CONSELHEIRO.ToInt32()).Criar(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_E_Informar_Um_Cargo_Pai_Que_Esta_Ativo_No_Vinculo_Da_Area_Retornar_Sucesso()
        {

            var areaBD = AreaValida();
            areaBD.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaCargoID(1).ComSituacao(ESituacaoCargo.ATIVO).ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.CONSELHEIRO).ComSituacao(ESituacaoCargo.ATIVO).Criar()).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var area = _service.InserirCargo(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(10).ComCargoID(ECargo.CONSELHEIRO_SUPLENTE.ToInt32()).ComQtdMaximaCargo(1).ComCargoPaiID(ECargo.CONSELHEIRO.ToInt32()).Criar(), _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.AreEqual(1,area.ObterAreaCargosAtivos().Last().AreaCargoPaiID);
        }



        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var areaBD = AreaValida();
            areaBD.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComSituacao(ESituacaoCargo.ATIVO).ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.CONSELHEIRO).ComSituacao(ESituacaoCargo.ATIVO).Criar()).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var area = _service.InserirCargo(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(10).ComCargoID(ECargo.GERENTE.ToInt32()).ComQtdMaximaCargo(5).Criar(), _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inseerir_Um_Cargo_Em_Uma_Area_O_Mesmo_Deve_Ter_Um_Regsitro_Ativo()
        {

            var areaBD = AreaValida();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var cargoView = AreaCargoBuilder.CriarUmaNovaAreaCargo().ComAreaID(10).ComCargoID(ECargo.GERENTE.ToInt32())
                .ComQtdMaximaCargo(5).Criar();

            var area = _service.InserirCargo(cargoView, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCargo.ATIVO, area.Cargos.Last().SituacaoValorID);
            Assert.AreEqual(cargoView.CargoID, area.Cargos.Last().CargoID);
            Assert.AreEqual(cargoView.QtdMaximaCargo, area.Cargos.Last().QtdMaximaCargo);
            Assert.AreEqual(_usuarioLogado.UsuarioID, area.Cargos.Last().UsuarioCadastroID);
            Assert.AreEqual(Today, area.Cargos.Last().DataCadastro.Date);
        }


        [Test]
        public void Ao_Cancelar_Um_Cargo_Em_Uma_Area_Que_Nao_Esteja_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var area = _service.CancelarCargo(0,1, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Um_Cargo_Em_Uma_Area_E_Nao_Informar_Cargo_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaValida());

            var area = _service.CancelarCargo(10,0, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Um_Cargo_Em_Uma_Area_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var areaBD = AreaValida();
            areaBD.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComSituacao(ESituacaoCargo.ATIVO).ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.CONSELHEIRO).ComSituacao(ESituacaoCargo.ATIVO).Criar()).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var area = _service.CancelarCargo(10,ECargo.CONSELHEIRO.ToInt32(), _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Um_Cargo_O_Mesmo_Deve_Ficar_Cancelado()
        {

            var areaBD = AreaValida();
            areaBD.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo().ComSituacao(ESituacaoCargo.ATIVO).ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.CONSELHEIRO).ComSituacao(ESituacaoCargo.ATIVO).Criar()).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaBD);

            var area = _service.CancelarCargo(10, ECargo.CONSELHEIRO.ToInt32(), _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCargo.CANCELADO, area.Cargos.Last().SituacaoValorID);
            Assert.AreEqual(ECargo.CONSELHEIRO.ToInt32(), area.Cargos.Last().CargoID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, area.Cargos.Last().UsuarioAtualizacaoID);
            Assert.AreEqual(Today, area.Cargos.Last().DataAtualizacao.Value.Date);

        }


        private Area AreaValida()
        {
            var ramal = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(1458)
                .ComSituacao(ESituacaoAreaRamal.ATIVO)
                .Criar();
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComSituacao(ESituacaoArea.ATIVA)
                .ComDescricao("Área")
                .ComAreaID(10)
                .ComEmail("email@gmail.com")
                .ComSigla("ARE")
                .AdicionarRamal(ramal)
                .Criar();
        }
    }
}