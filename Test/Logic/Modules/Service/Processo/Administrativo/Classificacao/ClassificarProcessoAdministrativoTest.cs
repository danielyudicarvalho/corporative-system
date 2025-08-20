using System.Collections.Generic;
using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Autenticacao;
using Domain.Logic.ConstantTypes.Processo.Administrativo;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo;
using Domain.Logic.Interfaces.Infra.Architecture;
using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
using Domain.Logic.Interfaces.Service.Modules.Administracao;
using Domain.Logic.Interfaces.Service.Modules.Cadastro;
using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao;
using Domain.Logic.Services.Processo.Administrativo.Classificacao;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Administracao;
using Test.Logic.Builders.Autenticacao.Usuario;
using Test.Logic.Builders.Processo.Administrativo;

namespace Test.Logic.Modules.Service.Processo.Administrativo.Classificacao
{
    [TestFixture]
    public class ClassificarProcessoAdministrativoTest 
    {
        private readonly IClassificarProcessoAdministrativoService service;
        private readonly Mock<IProcessoAdministrativoRepository> repository;
        private readonly Mock<IEnviarEmail> email;
        private readonly Mock<IUsuarioRepository> usuarioRepository;
        private readonly Mock<INotificacaoService> notificacaoService;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly UsuarioLogado usuarioLogado;

        public ClassificarProcessoAdministrativoTest()
        {
            repository = new Mock<IProcessoAdministrativoRepository>();
            email = new Mock<IEnviarEmail>();
            usuarioRepository = new Mock<IUsuarioRepository>();
            notificacaoService = new Mock<INotificacaoService>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            usuarioLogado = new UsuarioLogado
            {
                CPF = "74243246599",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 99,
                Nome = "Teste",
                PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 1 } }
            };

            repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            service = new ClassificarProcessoAdministrativoService(repository.Object, email.Object, usuarioRepository.Object, notificacaoService.Object, mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Ao_Classificar_Um_Processo_Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Tramitar_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processo  =  service.Classificar(0, null, usuarioLogado);

            Assert.False(processo.EhValido,processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Classificar_Um_Processo_E_O_Mesmo_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAdministrativoTeste();
            processo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, null, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Classificar_Um_Processo_E_O_Mesmo_Não_Estiver_Recebido_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAdministrativoTeste();
            processo.UsuarioRecebimentoAtualID = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, null, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Classificar_Um_Processo_E_O_Usuario_Logado_Não_Pertencer_A_Area_Atual_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAdministrativoTeste();
            processo.AreaAtualID = 1500;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, null, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Classificar_Um_Processo_Restrito_E_O_Usuario_Logado_Não_Pertencer_AO_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAdministrativoTeste();
            processo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processo.NivelAcessos.Clear(); 

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, null, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Classificar_Um_Processo_E_A_Classificacao_Informada_For_A_Mesma_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAdministrativoTeste();
            processo.ClassificacaoProcessoAdmID = 15;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, 15, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Classificar_Um_Processo_E_Que_Atenda_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var processo = ProcessoAdministrativoTeste();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, 15, usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Remover_A_Classificacao_De_Um_Processo_E_Que_Atenda_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var processo = ProcessoAdministrativoTeste();
            processo.ClassificacaoProcessoAdmID = 15;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, null, usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Classificar_Um_Processo_E__Verificar_Se_A_Classificacao_Foi_Gravada()
        {
            var processo = ProcessoAdministrativoTeste();

            var classificacaoid = 15;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, classificacaoid, usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(classificacaoid,processo.ClassificacaoProcessoAdmID);
        }

        [Test]
        public void Ao_Classificar_Um_Processo_E__Verificar_Se_A_Classificacao_Foi_Gravada_No_Histórico()
        {
            var processo = ProcessoAdministrativoTeste();

            var classificacaoid = 15;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, classificacaoid, usuarioLogado);

            var historico = processo.Historicos.Last();

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(classificacaoid, historico.ClassificacaoProcessoAdmID);
        }

        [Test]
        public void Ao_Classificar_Um_Processo_E__Verificar_Se_A_Acao_E_Classificar()
        {
            var processo = ProcessoAdministrativoTeste();

            var classificacaoid = 15;

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processo);

            processo = service.Classificar(processo.ProcessoAdministrativoID, classificacaoid, usuarioLogado);

            var historico = processo.Historicos.Last();

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAdministrativo.Classificar, historico.AcaoValorID);
        }



        private ProcessoAdministrativo ProcessoAdministrativoTeste()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área")
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComProcessoAdministrativoID(15)
                .ComAreaAtual(area)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            
        }

    }
}
