using Domain.Logic.ConstantTypes.Autenticacao;
using Domain.Logic.ConstantTypes.Postagem;
using Domain.Logic.ConstantTypes.Processo.Administrativo;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Postagem;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
using Domain.Logic.Interfaces.Repository.Modules.Postagem;
using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Postagem.DiarioOficial;
using Domain.Logic.ConstantTypes;
using static System.DateTime;
using Domain.Logic.Entities.Cadastro.Arquivo;
using Domain.Logic.Services.Postagem;
using Domain.Logic.Interfaces.Service.Modules.Postagem;
using System.Collections.Generic;
using Domain.Logic.Entities.Fiscalizacao.Auto;
using Test.Logic.Builders.Fiscalizacao.Auto;
using Domain.Logic.Entities.Cadastro;
using Test.Logic.Builders.Cadastro;
using System.Linq;
using Domain.Logic.ConstantTypes.Fiscalizacao;

namespace Test.Logic.Modules.Service.Postagem.DiarioOficial
{
    [TestFixture]
    public class VincularAutoInfracaoPublicacaoDiarioOficialTest
    {
        private IPublicacaoDiarioOficialService service;

        private readonly Mock<IPublicacaoDiarioOficialRepository> repository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IAutoInfracaoRepository> autoInfracaoRepository;
        private string nomeBanco => "bd-teste";
        private UsuarioLogado usuarioLogado = new UsuarioLogado(EUsuario.SISTEMA);
        private int id => 1;

        public VincularAutoInfracaoPublicacaoDiarioOficialTest()
        {
            repository = new Mock<IPublicacaoDiarioOficialRepository>();            
            repository.Setup(x => x.Atualizar(It.IsAny<PublicacaoDiarioOficial>())).Returns(true);
            anexoService = new Mock<IAnexoService>();
            anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            autoInfracaoRepository = new Mock<IAutoInfracaoRepository>();
            service = new PublicacaoDiarioOficialService(repository.Object, anexoService.Object, autoInfracaoRepository.Object);
        }


        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_Nao_Encontrar_O_Mesmo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var publicacao = service.VincularAutoDeInfracao(0, new List<int>(), usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_O_Tipo_De_Documento_Nao_For_Auto_Infracao_Retornar_Quebra_De_Regra() 
        {
            var publicacaoBD = PublicacaoBD();
            publicacaoBD.TipoDocumentoValorID = 0;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>(), usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situacao_Nao_For_Ativa_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            publicacaoBD.SituacaoValorID = ESituacaoPublicacaoDiarioOficial.CANCELADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>(), usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_Nao_Informar_Nenhum_ID_De_Auto_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>(), usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_Nao_Encontar_O_Auto_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id}, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_O_Mesmo_Ja_Foi_Vinculado_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            publicacaoBD.AutosDeInfracao.Add(ObterAuto());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterAuto());

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Da_Postagem_Do_Mesmo_For_NÃO_POSTADO_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoPostagemValorID = ESituacaoPostagem.NÃO_POSTADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Da_Postagem_Do_Mesmo_For_ENVIADO_AOS_CORREIOS_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoPostagemValorID = ESituacaoPostagem.ENVIADO_AOS_CORREIOS;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Da_Postagem_Do_Mesmo_For_RECEBIDO_AR_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoPostagemValorID = ESituacaoPostagem.RECEBIDO_AR;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Da_Postagem_Do_Mesmo_For_PUBLICADO_EM_DIÁRIO_OFICIAL_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoPostagemValorID = ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Do_Mesmo_For_SUBSTITUÍDO_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoValorID = ESituacaoAutoInfracao.SUBSTITUÍDO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Do_Mesmo_For_ARQUIVADO_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoValorID = ESituacaoAutoInfracao.ARQUIVADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Do_Mesmo_For_AGUARDANDO_ASSINATURA_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoValorID = ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Do_Mesmo_For_PROCESSO_GERADO_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoValorID = ESituacaoAutoInfracao.PROCESSO_GERADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Do_Mesmo_For_REGULARIZADO_Retornar_Quebra_De_Regra()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoValorID = ESituacaoAutoInfracao.REGULARIZADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.False(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Do_Mesmo_For_GERADO_Deve_Retornar_Sucesso()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoValorID = ESituacaoAutoInfracao.GERADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.True(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Do_Mesmo_For_DEFESA_APRESENTADA_Deve_Retornar_Sucesso()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoValorID = ESituacaoAutoInfracao.DEFESA_APRESENTADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.True(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Do_Mesmo_For_GERAR_PROCESSO_Deve_Retornar_Sucesso()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoValorID = ESituacaoAutoInfracao.GERAR_PROCESSO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.True(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Da_Postagem_Do_Mesmo_For_DEVOLVIDO_APÓS_ENTREGAL_Retornar_Sucesso()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoPostagemValorID = ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.True(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_E_A_Situação_Da_Postagem_Do_Mesmo_For_DEVOLVIDO_COM_MOTIVO_Retornar_Sucesso()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
            autoBD.SituacaoPostagemValorID = ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.True(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();
         
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.True(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Vincular_Auto_De_Infracao_A_Situacao_Da_Postagem_Do_Auto_Deve_Ser_Publicado_Em_Diario_Oficial()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.True(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL, publicacao.AutosDeInfracao.Last().SituacaoPostagemValorID);

        }


        [Test]
        public void Ao_Vincular_Auto_De_Infracao_O_Auto_Deve_Possuir_Um_Historico_Com_As_Informacoes_Da_Postagem()
        {
            var publicacaoBD = PublicacaoBD();
            var autoBD = ObterAuto();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(publicacaoBD);

            autoInfracaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(autoBD);

            var publicacao = service.VincularAutoDeInfracao(id, new List<int>() { id }, usuarioLogado);

            Assert.True(publicacao.EhValido, publicacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL, publicacao.AutosDeInfracao.Last().Historicos.Last().SituacaoPostagemValorID);
            Assert.AreEqual(EAcaoAutoInfracao.ATUALIZAÇÃO_DA_SITUAÇÃO_DA_POSTAGEM, publicacao.AutosDeInfracao.Last().Historicos.Last().AcaoHistoricoValorID);

        }




        private PublicacaoDiarioOficial PublicacaoBD()
        {
            return PublicacaoDiarioOficialBuilder
                .CriarUmaNovaPublicacaoEmDiarioOficial()
                .ComPublicacaoDiarioOficialID(id)
                .ComTipoPublicacaoDiarioOficialValorID(ETipoPublicacaoDiarioOficial.Federal)
                .ComTipoDocumentoValorID(ETipoDocumentoDiarioOficial.Auto_de_Infração)
                .ComEdicao(1)
                .ComSecao(1)
                .ComPagina(1)
                .ComSituacaoValorID(ESituacaoPublicacaoDiarioOficial.ATIVO)
                .ComUsuarioCadastroID(usuarioLogado.UsuarioID)
                .ComDataCadastro(Now.AddDays(-1))
                .ComLink("ww.crea.com")
                .Criar();
        }

        private List<AutoInfracao> ObterAutos() 
        {
            return new List<AutoInfracao> { ObterAuto() };
        }

        private AutoInfracao ObterAuto() 
        {
            return AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComAutoInfracaoID(id)
                .ComSituacaoPostagemValorID(ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO)
                .ComSituacaoValorID(ESituacaoAutoInfracao.GERADO)
                .ComProtocolo(ProtocoloBuilder
                    .CriarUmNovoProtocolo()
                    .ComProtocoloID(65)
                    .ComNumeroProtocolo($"{Today.Year}{000001}")
                    .ComTipoProtocolo(ETipoProtocolo.Auto_de_Infração)
                    .Criar())
                .ComAutoInfracaoID(21)
                .Criar();

        }


    }
}
