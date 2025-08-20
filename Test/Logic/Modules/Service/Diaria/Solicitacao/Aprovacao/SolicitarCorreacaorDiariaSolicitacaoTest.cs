namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria.AlcadaAprovacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Administracao.Notificacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Em_Que_A_Solicitação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var solicitacao = _service.SolicitarCorrecao(SolicitacaoCorrecaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Aprovação_Válida()
        {
            var solicitacaoCorrecaoTela = SolicitacaoCorrecaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacao = _service.SolicitarCorrecao(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Aprovacoes.Any(a => a.SituacaoDecisaoValorID == ESituacaoDiariaSolicitacaoAprovacao.AGUARDANDO_CORREÇÃO
                && a.DataDecisao.Date == Today
                && a.UsuarioDecisaoID == _usuarioLogado.UsuarioID
                && a.JustificativaRejeicaoCorrecao == solicitacaoCorrecaoTela.JustificativaRejeicaoCorrecao));
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao());

            var solicitacao = _service.SolicitarCorrecao(SolicitacaoCorrecaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Correção()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacao = _service.SolicitarCorrecao(SolicitacaoCorrecaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO, solicitacao.SituacaoValorID);
        }

        private DiariaSolicitacaoAprovacao SolicitacaoCorrecaoTela()
        {
            return DiariaSolicitacaoAprovacaoBuilder
                .CriarUmaNovaDiariaSolicitacaoAprovacao()
                .ComJustificativaRejeicaoCorrecao("Justificativa correção")
                .Criar();
        }
        private DiariaSolicitacao DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao()
        {
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                 .CriarUmaNovaDiariaAlcadaAprovacao()
                 .ComDiariaAlcadaAprovacaoAprovadorID(1)
                 .ComOrdem(1)
                 .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                 .ComCargoID(_usuarioLogado.PessoaAreas.Last().CargoID ?? 0)
                 .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                 .Criar();
            var alcadaAprovacao = DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComDiariaAlcadaAprovacaoID(1)
                .AdicionarAprovador(aprovador)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var usuarioCadastro = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO)
                .ComProtocolo(protocolo)
                .ComOrdemAprovadorAtual(aprovador.Ordem)
                .ComAlcadaAprovacao(alcadaAprovacao)
                .ComUsuarioCadastro(usuarioCadastro)
                .ComPessoaFisica(pessoaFisica)
                .Criar();
        }
    }
}