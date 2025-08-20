namespace Test.Logic.Modules.Service.Eleicao
{
    using System.Linq;
    using Moq;
    using NUnit.Framework;
    using System;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Eleicao;
    using global::Domain.Logic.Interfaces.Service.Modules.Eleicao;
    using global::Domain.Logic.Services.Eleicao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Eleicao;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Eleicao;

    [TestFixture]
    public class RealizarOpcaoLocalVotacaoTest
    {
        private readonly Mock<ICalendarioEleitoralRepository> calendarioEleitoralRepository;
        private readonly Mock<IProfissionalSistemaRepository> profissionalSistemaRepository;
        private IRealizarOpcaoLocalVotacaoService service;

        private UsuarioLogado usuarioLogado = new UsuarioLogado {PessoaID = 6, UsuarioID = 2};

        public RealizarOpcaoLocalVotacaoTest()
        {
            calendarioEleitoralRepository = new Mock<ICalendarioEleitoralRepository>();
            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();

            profissionalSistemaRepository.Setup(t => t.Atualizar(It.IsAny<ProfissionalSistema>())).Returns(true);

            service = new RealizarOpcaoLocalVotacaoService(calendarioEleitoralRepository.Object,profissionalSistemaRepository.Object);
        }
        [Test]
        public void Ao_Realizar_Opcao_E_O_Usuario_Logado_Não_For_Profssional_Retornar_Quebra_De_Regra()
        {
            calendarioEleitoralRepository.Setup(x => x.ObterPorLocalDeVotacaoID(It.IsAny<int>()));
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var profissional = service.RealizarOpcao(1, usuarioLogado);

            Assert.False(profissional.EhValido,profissional.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Realizar_Opcao_E_Não_Encontrar_Calendario_Pelo_Local_De_Votacao_ID_Retornar_Quebra_De_Regra()
        {
            calendarioEleitoralRepository.Setup(x => x.ObterPorLocalDeVotacaoID(It.IsAny<int>()));
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ObterProfissionalValido());

            var profissional = service.RealizarOpcao(1, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Realizar_Opcao_E_O_Calendario_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var calendario = ObterCalendario();
            calendario.SituacaoValorID = ESituacaoCalendarioEleitoral.CANCELADO;

            calendarioEleitoralRepository.Setup(x => x.ObterPorLocalDeVotacaoID(It.IsAny<int>())).Returns(calendario);
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ObterProfissionalValido());

            var profissional = service.RealizarOpcao(1, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Opcao_E_O_Calendario_Não_For_Do_Tipo_Local_De_Votacao_Retornar_Quebra_De_Regra()
        {
            var calendario = ObterCalendario();
            calendario.TipoCalendarioEleitoralValorID = 0;

            calendarioEleitoralRepository.Setup(x => x.ObterPorLocalDeVotacaoID(It.IsAny<int>())).Returns(calendario);
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ObterProfissionalValido());

            var profissional = service.RealizarOpcao(1, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Opcao_E_O_Calendario_Não_E_A_Data_De_Inicio_For_Maior_Que_Atual_Retornar_Quebra_De_Regra()
        {
            var calendario = ObterCalendario();
            calendario.DataInicio = DateTime.Today.AddDays(1);

            calendarioEleitoralRepository.Setup(x => x.ObterPorLocalDeVotacaoID(It.IsAny<int>())).Returns(calendario);
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ObterProfissionalValido());

            var profissional = service.RealizarOpcao(1, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Opcao_E_O_Calendario_Não_E_A_Data_De_Final_For_Menor_Que_Atual_Retornar_Quebra_De_Regra()
        {
            var calendario = ObterCalendario();
            calendario.DataFim = DateTime.Today.AddDays(-1);

            calendarioEleitoralRepository.Setup(x => x.ObterPorLocalDeVotacaoID(It.IsAny<int>())).Returns(calendario);
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ObterProfissionalValido());

            var profissional = service.RealizarOpcao(1, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Opcao_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            calendarioEleitoralRepository.Setup(x => x.ObterPorLocalDeVotacaoID(It.IsAny<int>())).Returns(ObterCalendario());
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ObterProfissionalValido());

            var profissional = service.RealizarOpcao(1, usuarioLogado);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Opcao_O_Mesmo_Deve_Possuir_Uma_Opcao_Ativa_Para_O_Local_Informado()
        {
            calendarioEleitoralRepository.Setup(x => x.ObterPorLocalDeVotacaoID(It.IsAny<int>())).Returns(ObterCalendario());
            profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ObterProfissionalValido());

            var profissional = service.RealizarOpcao(1, usuarioLogado);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.True(profissional.OpcoesLocalVotacao.Any(x=>x.SituacaoValorID == ESituacaoOpcaoLocalVotacao.ATIVO && x.LocalVotacaoID ==1));
        }

        private CalendarioEleitoral ObterCalendario()
        {

            var local1 = LocalVotacaoBuilder.CriarUmNovoLocalVotacao()
                .ComSituacaoValorID(ESituacaoLocalVotacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComUsuarioCadastroID(5)
                .ComMunicipioID(1)
                .ComLocalVotacaoID(1)
                .Criar();

            var local2 = LocalVotacaoBuilder.CriarUmNovoLocalVotacao()
                .ComSituacaoValorID(ESituacaoLocalVotacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComUsuarioCadastroID(5)
                .ComMunicipioID(2)
                .ComLocalVotacaoID(2)
                .Criar();

            var calendario = CalendarioEleitoralBuilder
                .CriarUmNovoCalendarioEleitoral()
                .ComCalendarioEleitoralID(1)
                .ComDescricao("voto")
                .ComTipoCalendarioEleitoralValorID(ETipoCalendarioEleitoral.OPÇÃO_DO_LOCAL_DE_VOTAÇÃO)
                .ComSituacaoValorID(ESituacaoCalendarioEleitoral.ATIVO)
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today)
                .AdicionarLocalVotacao(local1)
                .AdicionarLocalVotacao(local2)
                .Criar();

            return calendario;
        }


        private ProfissionalSistema ObterProfissionalValido()
        {
            return ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(6)
                .Criar();
        }

    }
}
