namespace Test.Logic.Modules.Service.RecuperacaoCredito
{
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class CancelarRecuperacaoCreditoServiceTest
    {
        private readonly ICancelarRecuperacaoCreditoService _service;
        private Mock<IRecuperacaoCreditoRepository> _repository;
        private Mock<IArquivarDesarquivarProcessoAdministrativoService> _arquivarDesarquivarProcessoAdministrativoService;
        private readonly UsuarioLogado _usuarioLogado;

        public CancelarRecuperacaoCreditoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IRecuperacaoCreditoRepository>();
            _arquivarDesarquivarProcessoAdministrativoService = new Mock<IArquivarDesarquivarProcessoAdministrativoService>();
            _repository.Setup(_ => _.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);

            _service = new CancelarRecuperacaoCreditoService(_repository.Object, _arquivarDesarquivarProcessoAdministrativoService.Object);
        }

        [Test]
        public void Dado_Cancelar_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var recuperacaoCredito = _service.Cancelar(1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Realizado_O_Arquivamento_Do_Processo_Administrativo_Deve_Ser_Realizado()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(recuperacaoCredito.ProcessoAdministrativo);

            recuperacaoCredito = _service.Cancelar(recuperacaoCredito.RecuperacaoCreditoID, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            _arquivarDesarquivarProcessoAdministrativoService.Verify(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }
        private RecuperacaoCredito RecuperacaoCreditoValida()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var documentoTermo = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComProcessoAdmDocumento(documentoTermo)
                .Criar();
        }
    }
}