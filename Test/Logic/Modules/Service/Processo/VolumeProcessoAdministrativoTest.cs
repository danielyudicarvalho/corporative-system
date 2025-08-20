namespace Test.Logic.Modules.Service.Processo
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public class VolumeProcessoAdministrativoTest
    {
        private readonly Mock<IProcessoAdministrativoRepository> repository;
        private readonly IVolumeProcessoAdministrativoService service;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado(EUsuario.SISTEMA);

        private int QtdDocPorVolume = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar().QuantidadeDeDocumentosPorVolume;
        public VolumeProcessoAdministrativoTest()
        {
            repository = new Mock<IProcessoAdministrativoRepository>();
            repository.Setup(x => x.AtualizarTodos(It.IsAny<List<ProcessoAdministrativo>>())).Returns(true);

            service = new VolumeProcessoAdministrativoService(repository.Object);
        }

        [Test]
        public void Ao_Criar_Um_Novo_Volume_E_Processo_Nao_Tiver_A_Quantidade_Documentos_Necessaria_Para_O_Volume_Retornar_Quebra_De_Regra()
        {
            var processos = ObterProcessoParaCriarVolume(QtdDocPorVolume - 3);

            repository.Setup(x => x.ObterProcessosSemVolumePorQuantidadeMinimaDeDocumentosAtivos(It.IsAny<int>())).Returns(processos.AsQueryable());

            service.CirarVolume(usuarioLogado);

            Assert.False(processos.First().EhValido,processos.First().ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Criar_Um_Novo_Volume_E_Processo_Ja_Possuir_Volume_Cadastrado_Retornar_Quebra_De_Regra()
        {
            var processos = ObterProcessoParaCriarVolume(QtdDocPorVolume);

            processos.First().Volumes.Add(ProcessoAdmVolumeBuilder.CriarUmNovoVolume().ComOrdem(1).ComDescricao("I").Criar());

            repository.Setup(x => x.ObterProcessosSemVolumePorQuantidadeMinimaDeDocumentosAtivos(It.IsAny<int>())).Returns(processos.AsQueryable());

            service.CirarVolume(usuarioLogado);

            Assert.False(processos.First().EhValido, processos.First().ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Criar_Um_Novo_Volume_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var processos = ObterProcessoParaCriarVolume(QtdDocPorVolume);

            repository.Setup(x => x.ObterProcessosSemVolumePorQuantidadeMinimaDeDocumentosAtivos(It.IsAny<int>())).Returns(processos.AsQueryable());

            service.CirarVolume(usuarioLogado);

            Assert.True(processos.First().EhValido, processos.First().ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Criar_Um_Novo_Volume_O_Total_De_Volumes_Deve_Corresponder_Ao_Valor_Por_Volume()
        {
            var processos = ObterProcessoParaCriarVolume(QtdDocPorVolume + QtdDocPorVolume);

            repository.Setup(x => x.ObterProcessosSemVolumePorQuantidadeMinimaDeDocumentosAtivos(It.IsAny<int>())).Returns(processos.AsQueryable());

            service.CirarVolume(usuarioLogado);

            Assert.True(processos.First().EhValido, processos.First().ObterMensagensPorExtenso());
            Assert.AreEqual(2,processos.First().Volumes.Count );
        }



        private List<ProcessoAdministrativo> ObterProcessoParaCriarVolume(int qtdDocumento)
        {
            var processo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProtocolo(ProtocoloBuilder.CriarUmNovoProtocolo()
                    .ComTipoProtocolo(ETipoProtocolo.Processo_Administrativo)
                    .ComNumeroProtocolo($"{DateTime.Today.Year}0000025")
                    .Criar())
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();

            for (int i = 0; i < qtdDocumento; i++)
            {
                processo.Documentos.Add(ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .ComDocumentoID(i)
                    .ComProcessoAdmDocumentoID(1)
                    .ComTitulo($"Documento {i}")
                    .ComDataCadastro(DateTime.Today.AddDays(-i))
                    .Criar());
            }


            return new List<ProcessoAdministrativo> {processo};
        }

    }
}
