using Test.Logic.Builders.Autenticacao.Usuario;

namespace Test.Logic.Modules.Service.Tarefa
{
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Tarefa;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Tarefa;
    using global::Domain.Logic.Services.Tarefa;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Tarefa;
    using static System.DateTime;
    using global::Domain.Logic.Entities.Tarefa;

    [TestFixture]
    public partial class TarefaServiceTest
    {
        private readonly UsuarioLogado usuarioLogado;
        private readonly Mock<ITarefaRepository> repository;
        private readonly Mock<IServicoRepository> servicoRepository;
        private readonly Mock<IUsuarioRepository> usuarioRepository;
        private readonly Mock<IFeriadoRepository> feriadoRepository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly ITarefaService service;

        public TarefaServiceTest()
        {
            repository = new Mock<ITarefaRepository>();
            servicoRepository = new Mock<IServicoRepository>();
            usuarioRepository = new Mock<IUsuarioRepository>();
            feriadoRepository = new Mock<IFeriadoRepository>();
            anexoService = new Mock<IAnexoService>();
            repository.Setup(i => i.Inserir(It.IsAny<Tarefa>())).Returns(true);
            repository.Setup(i => i.Atualizar(It.IsAny<Tarefa>())).Returns(true);
            usuarioLogado = new UsuarioLogado
            {
                UsuarioID = 10,
                PessoaID = 10,
                Nome = "Usuário",
                CPF = "99999999999",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                GrupoAcessoPerfilID = (int)EGrupoPerfil.ADM,
                PerfilID = (int)EPerfil.ADMINISTRADOR,
                PessoaAreas = new List<PessoaArea>
                {
                    new PessoaArea { PessoaID = 10, AreaID = (int)EArea.ASSESSORIA_DE_RELACIONAMENTO, DataInicio = Today }
                }
            };

            service = new TarefaService(repository.Object, servicoRepository.Object, usuarioRepository.Object,feriadoRepository.Object,anexoService.Object);
        }

        [Test]
        public void Dado_Alterar_Serviço_Em_Que_A_Tarefa_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var tarefa = service.AlterarServico(1, 1, usuarioLogado);

            Assert.False(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Serviço_De_Uma_Tarefa_Valida_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var tarefa = TarefaValidaParaAlterarServico();
            var novoServico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(tarefa.ServicoID + 10)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();
            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(tarefa);
            servicoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(novoServico);
            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuario);

            tarefa = service.AlterarServico(tarefa.TarefaID, novoServico.ServicoID, usuarioLogado);

            Assert.True(tarefa.EhValido, tarefa.ObterMensagensPorExtenso());
        }

        private Tarefa TarefaValidaParaAlterarServico()
        {
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(147852)
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarPessoaArea(usuarioLogado.PessoaAreas.First())
                .Criar();
            var apontamento = ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComApontamentoID(159852)
                .ComArea(area)
                .ComSituacaoApontamento(ESituacao.PENDENTE)
                .ComSituacaoAcao(ESituacaoAcaoApontamento.PENDENTE)
                .Criar();
            var servico = ServicoBuilder
                .CriarUmNovoServico()
                .ComServicoID(10)
                .Criar();
            return TarefaBuilder
                .CriarUmaNovaTarefa()
                .ComUltimoApontamento(apontamento)
                .ComUltimoApontamentoID(apontamento.ApontamentoID)
                .ComSituacao(ESituacaoTarefa.ATIVA)
                .ComServico(servico)
                .Criar();
        }
    }
}