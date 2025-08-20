using System;
using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha;
using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha;
using Domain.Logic.Services.Fiscalizacao.Ficha;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Fiscalizacao.Ficha;
using static System.DateTime;

namespace Test.Logic.Modules.Service.Fiscalizacao.Ficha
{
    [TestFixture]
    public class FichaVisitaMobileLogTransmissaoTest
    {
        private readonly IFichaVisitaMobileLogTransmissaoService _service;

        public FichaVisitaMobileLogTransmissaoTest()
        {
            var repositorio = new Mock<IFichaVisitaMobileLogTransmissaoRepository>();
            ConfigurarMock(repositorio);

            _service = new FichaVisitaMobileLogTransmissaoService(repositorio.Object);
        }

        [Test]
        public void Dado_Um_Log_Com_Algum_Campo_Obrigatório_Não_Preenchido_Não_Deve_Gravar_Log()
        {
            FichaVisitaMobileLogTransmissao fichaVisitaMobileLogTransmissao = FichaVisitaMobileLogTransmissaoBuilder
                .CriarUmNovoLog()
                .ComData(Today)
                .ComIdentificacaoFichaVisita("123456")
                .ComUsuarioTransmissaoID(1)
                .ComVersao("versao")
                .ComDados(String.Empty)
                .Criar();

            fichaVisitaMobileLogTransmissao = _service.GravarLog(fichaVisitaMobileLogTransmissao);

            Assert.False(fichaVisitaMobileLogTransmissao.EhValido, fichaVisitaMobileLogTransmissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Log_Com_Com_UsuarioTransmissaoID_Iválido_Não_Deve_Gravar_Log()
        {
            FichaVisitaMobileLogTransmissao fichaVisitaMobileLogTransmissao = FichaVisitaMobileLogTransmissaoBuilder
                .CriarUmNovoLog()
                .ComData(Today)
                .ComIdentificacaoFichaVisita("123456")
                .ComUsuarioTransmissaoID(-1)
                .ComVersao("versao")
                .ComDados("dados")
                .Criar();

            fichaVisitaMobileLogTransmissao = _service.GravarLog(fichaVisitaMobileLogTransmissao);

            Assert.False(fichaVisitaMobileLogTransmissao.EhValido, fichaVisitaMobileLogTransmissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Log_Com_Com_Data_Iválida_Não_Deve_Gravar_Log()
        {
            FichaVisitaMobileLogTransmissao fichaVisitaMobileLogTransmissao = FichaVisitaMobileLogTransmissaoBuilder
                .CriarUmNovoLog()
                .ComData(MinValue)
                .ComIdentificacaoFichaVisita("123456")
                .ComUsuarioTransmissaoID(1)
                .ComVersao("versao")
                .ComDados("dados")
                .Criar();

            fichaVisitaMobileLogTransmissao = _service.GravarLog(fichaVisitaMobileLogTransmissao);

            Assert.False(fichaVisitaMobileLogTransmissao.EhValido, fichaVisitaMobileLogTransmissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Log_Com_Todos_Os_Campos_Preenchidos_Corretamente_Deve_Gravar_Log()
        {
            FichaVisitaMobileLogTransmissao fichaVisitaMobileLogTransmissao = FichaVisitaMobileLogTransmissaoBuilder
                .CriarUmNovoLog()
                .ComData(Today)
                .ComIdentificacaoFichaVisita("123456")
                .ComUsuarioTransmissaoID(1)
                .ComVersao("versao")
                .ComDados("dados")
                .Criar();

            fichaVisitaMobileLogTransmissao = _service.GravarLog(fichaVisitaMobileLogTransmissao);

            Assert.True(fichaVisitaMobileLogTransmissao.EhValido, fichaVisitaMobileLogTransmissao.ObterMensagensPorExtenso());
        }

        private void ConfigurarMock(Mock<IFichaVisitaMobileLogTransmissaoRepository> repositorio)
        {
            repositorio.Setup(_ => _.Inserir(It.IsAny<FichaVisitaMobileLogTransmissao>())).Returns(true);
        }
    }
}