namespace Test.Logic.Modules.Service.Cadastro.Estrutura
{
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Estrutura;
    using global::Domain.Logic.Entities.Cadastro.Calendario;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Estrutura;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Estrutura;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Services.Cadastro.Estrutura;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.Estrutura;

    [TestFixture]
    public partial class InserirEstruturaBasicaTest
    {
        private readonly Mock<IEstruturaBasicaRepository> repository;
        private readonly Mock<IAreaRepository> areaRepository;
        private readonly Mock<ICalendarioRepository> calendarioRepository;
        private readonly Mock<IPessoaFisicaRepository> pessoaFisicaRepository;
        private readonly IEstruturaBasicaService service;

        private readonly string numeroDecisao = "123";


        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado{UsuarioID = 9};

        public InserirEstruturaBasicaTest()
        {
            repository = new Mock<IEstruturaBasicaRepository>();
            areaRepository = new Mock<IAreaRepository>();
            calendarioRepository = new Mock<ICalendarioRepository>();
            pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();

            repository.Setup(x => x.Inserir(It.IsAny<EstruturaBasica>())).Returns(true);
            repository.Setup(x => x.Atualizar(It.IsAny<EstruturaBasica>())).Returns(true);

            service = new EstruturaBasicaService(repository.Object,areaRepository.Object,calendarioRepository.Object,pessoaFisicaRepository.Object);
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_A_Mesma_Ja_Estiver_Cadastrada_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido,estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_Nao_Informar_A_Area_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_A_Area_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var area = AreaValida();
            area.SituacaoValorID = ESituacaoArea.CANCELADA;

            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(area);
            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_A_Area_Nao_Possuir_Cargo_Ativo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var area = AreaValida();
            area.Cargos.ToList().ForEach(c=>c.SituacaoValorID = ESituacaoCargo.CANCELADO);

            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(area);
            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_A_Area_Nao_Possuir_Cargo_Que_Pertence_A_Estrutura_Basica_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var area = AreaValida();
            area.Cargos.ToList().ForEach(c => c.Cargo.PertenceEstruturaBasica = false);

            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(area);
            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_Nao_Informar_O_Calendario_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AreaValida());
            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(0).Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_O_Calendario_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AreaValida());

            var calendario = CalendarioValido();
            calendario.SituacaoValorID = ESituacaoCalendario.CANCELADO;

            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendario);
            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_O_Calendario_Nao_Estiver_Vigente_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AreaValida());

            var calendario = CalendarioValido();
            calendario.DataFim = DateTime.Today.AddDays(-1);

            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendario);
            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_E_O_Calendario_For_Diferente_De_Permanente_Ou_Provisorio_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AreaValida());

            var calendario = CalendarioValido();
            calendario.TipoCalendarioValorID = ETipoCalendario.Atualização_Cadastral;

            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendario);
            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AreaValida());

            var calendario = CalendarioValido();
            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendario);
            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Estrutura_Basica_O_Mesmo_Deve_Estar_Ativo()
        {
            repository.Setup(x => x.ExisteAtivoPorCalendarioEArea(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            areaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AreaValida());

            var calendario = CalendarioValido();
            calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendario);
            var estrutura = service.Inserir(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComAreaID(2).ComCalendarioID(1).Criar(), usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEstruturaBasica.ATIVO,estrutura.SituacaoValorID);
            Assert.AreEqual(usuarioLogado.UsuarioID, estrutura.UsuarioCadastroID);
            Assert.AreEqual(DateTime.Today, estrutura.DataCadastro.Date);
            Assert.AreEqual(AreaValida().AreaID, estrutura.AreaID);
            Assert.AreEqual(calendario.CalendarioID, estrutura.CalendarioID);

        }

        private Area AreaValida()
        {
            return AreaBuilder.CriarUmaNovaArea()
                .ComSigla("PL")
                .ComDescricao("Plenário")
                .ComSituacao(ESituacaoArea.ATIVA)
                .ComAreaID(2)
                .AdicionarCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoEnum(ECargo.PRESIDENTE)
                    .ComSituacao(ESituacaoCargo.ATIVO)
                    .PertenceEstruturaBasica()
                    .Criar())
                .AdicionarCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoEnum(ECargo.CONSELHEIRO)
                    .ComSituacao(ESituacaoCargo.ATIVO)
                    .PertenceEstruturaBasica()
                    .Criar())
                .Criar();
        }

        private Calendario CalendarioValido()
        {
            return CalendarioBuilder.CriarUmNovoCalendario()
                .ComSituacaoValorID(ESituacaoCalendario.ATIVO)
                .ComCalendarioID(1)
                .ComDataInicio(new DateTime(DateTime.Today.Year,1,1))
                .ComDataFim(new DateTime(DateTime.Today.Year, 12, 31))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente)
                .Criar();
        }
    }
}
