namespace Test.Logic.Modules.Service.Diaria.Reembolso
{
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.Reembolso;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaReembolsoServiceTest
    {
        [Test]
        public void Dado_Solicitar_Reembolso_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(Protocolo());

            var solicitacao = _service.SolicitarReembolso(Guid.NewGuid(), SolicitacaoReembolsoTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Em_Que_Em_Que_Não_Seja_Possível_Gerar_O_Protocolo_Deve_Retornar_Quebra_De_Regra()
        {
            var protocolo = Protocolo();
            protocolo.EhValido = false;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(protocolo);

            var solicitacao = _service.SolicitarReembolso(Guid.NewGuid(), SolicitacaoReembolsoTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Reembolso()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(Protocolo());

            solicitacao = _service.SolicitarReembolso(solicitacao.Id, SolicitacaoReembolsoTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Aguardando_Análise_Com_Sumario_Anexo_Preenchido()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(Protocolo());

            solicitacao = _service.SolicitarReembolso(solicitacao.Id, SolicitacaoReembolsoTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoValorID == ESituacaoDiariaReembolso.AGUARDANDO_ANÁLISE));
            _anexoService.Verify(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Com_As_Informações_Informadas_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            var solicitacaoReembolso = SolicitacaoReembolsoTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(Protocolo());

            solicitacao = _service.SolicitarReembolso(solicitacao.Id, solicitacaoReembolso, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.Justificativa == solicitacaoReembolso.Justificativa && r.Valor == solicitacaoReembolso.Valor));
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Com_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(Protocolo());

            solicitacao = _service.SolicitarReembolso(solicitacao.Id, SolicitacaoReembolsoTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaReembolso.Solicitação_de_Reembolso && h.SituacaoValorID == r.SituacaoValorID)));
        }

        private DiariaReembolso SolicitacaoReembolsoTela()
        {
            var sumarioAnexo = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSumarioAnexoID(10)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Arquivo.txt")
                .ComSumarioAnexo(sumarioAnexo)
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComJustificativa("Justificativa")
                .ComValor(10)
                .AdicionarAnexo(anexo)
                .Criar();
        }
        private Protocolo Protocolo()
        {
            return ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(new Random().Next(500))
                .ComNumeroProtocolo($"{Today}123456")
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaSolicitarReembolso()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(new Random().Next(500))
                .ComNumeroProtocolo($"{Today}{new Random().Next(500)}")
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS)
                .ComProtocolo(protocolo)
                .Criar();
        }
    }
}