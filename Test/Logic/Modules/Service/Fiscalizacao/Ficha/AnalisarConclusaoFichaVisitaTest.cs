using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Autenticacao;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
using Domain.Logic.Interfaces.Repository.Modules.Administracao;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha;
using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha;
using Domain.Logic.Services.Fiscalizacao.Ficha;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Test.Logic.Builders.Fiscalizacao;
using Test.Logic.Builders.Fiscalizacao.Ficha;

namespace Test.Logic.Modules.Service.Fiscalizacao.Ficha
{
    [TestFixture]
    public class AnalisarConclusaoFichaVisitaTest
    {
        private readonly Mock<IFichaVisitaRepository> repository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IConfiguracaoSistemaRepository> configuracaoSistemaRepository;
        private readonly Mock<IMotivoFiscalizacaoRepository> motivoFiscalizacaoRepository;
        private readonly IFichaVisitaService service;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado { CPF = "74243246599", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 99, Nome = "Teste" };

        

        public AnalisarConclusaoFichaVisitaTest()
        {
            repository = new Mock<IFichaVisitaRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<FichaVisita>())).Returns(true);
            anexoService = new Mock<IAnexoService>();
            configuracaoSistemaRepository = new Mock<IConfiguracaoSistemaRepository>();
            motivoFiscalizacaoRepository = new Mock<IMotivoFiscalizacaoRepository>();

            service = new FichaVisitaService(repository.Object, anexoService.Object, configuracaoSistemaRepository.Object, motivoFiscalizacaoRepository.Object);
        }


        [Test]
        public void Ao_Analisar_A_Conclusao_E_Nao_Encontrar_Ficha_De_Visita_Nao_Estiver_Na_Base_De_Dados_Retornar_Quebra_De_Regra() 
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var ficha = service.AnalisarConclusao(0,EBoleano.SIM,new List<int>(),string.Empty,usuarioLogado);

            Assert.False(ficha.EhValido, ficha.ObterMensagensPorExtenso());
            
        }

        [Test]
        public void Ao_Aprovar_A_Conclusao_E_A_Ficha_De_Visita_Nao_Estiver_Com_A_Situacao_Aguardando_Validacao_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(FichaVisitaBuilder
                .CriarNovaFichaVisita()
                .ComSituacaoValorID(ESituacaoFichaVisita.AGUARDANDO_ASSINATURA)
                .Criar());

            var ficha = service.AnalisarConclusao(0, EBoleano.SIM, new List<int>(), string.Empty, usuarioLogado);

            Assert.False(ficha.EhValido, ficha.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Rejeitar_A_Conclusao_E_A_Ficha_De_Visita_Nao_Estiver_Com_A_Situacao_Aguardando_Validacao_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(FichaVisitaBuilder
                .CriarNovaFichaVisita()
                .ComSituacaoValorID(ESituacaoFichaVisita.AGUARDANDO_ASSINATURA)
                .Criar());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterMotivoFiscalizacao());

            var ficha = service.AnalisarConclusao(1, EBoleano.NÃO, new List<int> {6}, "Teste", usuarioLogado);

            Assert.False(ficha.EhValido, ficha.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Rejeitar_A_Conclusao_Da_Ficha_De_Visita_E_Nao_Informar_O_Motivo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterFichaRetornoBD());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterMotivoFiscalizacao());

            var ficha = service.AnalisarConclusao(1, EBoleano.NÃO, new List<int> (), "Teste", usuarioLogado);

            Assert.False(ficha.EhValido, ficha.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Rejeitar_A_Conclusao_Da_Ficha_De_Visita_E_Nao_Informar_A_Justificativa_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterFichaRetornoBD());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterMotivoFiscalizacao());

            var ficha = service.AnalisarConclusao(1, EBoleano.NÃO, new List<int> { 6}, null, usuarioLogado);

            Assert.False(ficha.EhValido, ficha.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Rejeitar_A_Conclusao_Da_Ficha_De_Visita_E_O_Motivo_Informado_Nao_Estiver_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterFichaRetornoBD());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var ficha = service.AnalisarConclusao(1, EBoleano.NÃO, new List<int> { 6 }, "Teste", usuarioLogado);

            Assert.False(ficha.EhValido, ficha.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Rejeitar_A_Conclusao_Da_Ficha_De_Visita_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterFichaRetornoBD());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterMotivoFiscalizacao());

            var ficha = service.AnalisarConclusao(1, EBoleano.NÃO, new List<int> { 6 }, "Teste", usuarioLogado);

            Assert.True(ficha.EhValido, ficha.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Rejeitar_A_Conclusao_Da_Ficha_De_Visita_A_Situacao_Da_Mesma_Deve_Retornar_Para_Pendente()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterFichaRetornoBD());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterMotivoFiscalizacao());

            var ficha = service.AnalisarConclusao(1, EBoleano.NÃO, new List<int> { 6 }, "Teste", usuarioLogado);

            Assert.True(ficha.EhValido, ficha.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoFichaVisita.PENDENTE, ficha.SituacaoValorID);
            Assert.AreEqual(ESituacaoFichaVisita.PENDENTE, ficha.Situacoes.Last().SituacaoValorID);

        }

        [Test]
        public void Ao_Rejeitar_A_Conclusao_Da_Ficha_De_Visita_A_Justificativa_Deve_Ser_A_Mesma_Da_Informada()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterFichaRetornoBD());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterMotivoFiscalizacao());

            var justificativa = "Teste bla bla bal";

            var ficha = service.AnalisarConclusao(1, EBoleano.NÃO, new List<int> { 6 }, justificativa, usuarioLogado);

            Assert.True(ficha.EhValido, ficha.ObterMensagensPorExtenso());
            Assert.AreEqual(justificativa, ficha.JustificativaSituacao);
            Assert.AreEqual(justificativa, ficha.Situacoes.Last().Justificativa);

        }


        [Test]
        public void Ao_Rejeitar_A_Conclusao_Da_Ficha_De_Visita_O_Motivo_Deve_Ser_O_Mesma_Do_Informado()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterFichaRetornoBD());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterMotivoFiscalizacao());

            var justificativa = "Teste bla bla bal";

            var ficha = service.AnalisarConclusao(1, EBoleano.NÃO, new List<int> { 6 }, justificativa, usuarioLogado);

            Assert.True(ficha.EhValido, ficha.ObterMensagensPorExtenso());            
            Assert.AreEqual(6, ficha.Situacoes.Last().Motivos.First().MotivoFiscalizacaoID);

        }

        [Test]
        public void Ao_Aprovar_A_Conclusao_Da_Ficha_De_Visita_A_Situacao_Da_Mesma_Deve_Ser_Aguardando_Assinatura()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterFichaRetornoBD());

            motivoFiscalizacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));         

            var ficha = service.AnalisarConclusao(1, EBoleano.SIM, new List<int>(), null, usuarioLogado);

            Assert.True(ficha.EhValido, ficha.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoFichaVisita.AGUARDANDO_ASSINATURA, ficha.SituacaoValorID);
            Assert.AreEqual(ESituacaoFichaVisita.AGUARDANDO_ASSINATURA, ficha.Situacoes.Last().SituacaoValorID);

        }



        private FichaVisita ObterFichaRetornoBD() 
        {
            return FichaVisitaBuilder
                  .CriarNovaFichaVisita()
                  .ComFichaVisitaID(1)
                  .ComSituacaoValorID(ESituacaoFichaVisita.AGUARDANDO_VALIDAÇÃO)
                  .Criar();
        }

        private MotivoFiscalizacao ObterMotivoFiscalizacao() 
        {
            return MotivoFiscalizacaoBuilder
                .CriarUmNovoMotivo()
                .ComMotivoFiscalizacaoID(6)
                .ComDescricao("Teste")
                .Criar();
        }
    }
}
