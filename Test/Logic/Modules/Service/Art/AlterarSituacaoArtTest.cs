namespace Test.Logic.Modules.Service.Art
{
    using Builders.Administracao;
    using Builders.Art;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Art;
    using global::Domain.Logic.Services.Art;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AlterarSituacaoArtTest : BaseServiceTest
    {
        private readonly IAlterarSituacaoArtService _service;
        private readonly Mock<IArtRepository> _repository;
        private readonly Mock<IConfiguracaoModuloRepository> _configuracaoModuloRepository;

        public AlterarSituacaoArtTest()
        {
            _repository = new Mock<IArtRepository>();
            _configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();

            _repository.Setup(x => x.AtualizarTodos(It.IsAny<List<Art>>())).Returns(true);

            _service = new AlterarSituacaoArtService(_repository.Object, _configuracaoModuloRepository.Object);
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_Não_Encontrar_Art_Retornar_Mensagem_Informativa()
        {
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art>().AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.AreEqual(1, mensagens.Count);
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.AVISO));
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_O_Boleto_Da_Art_Não_Estiver_Baixado_Retornar_Quebra_De_Regra()
        {
            var art = Art();
            art.TituloFinanceiro.Guias.First().Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.ERRO_DE_VALIDAÇÃO));
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_Art_Estiver_Baixada_A_Mesma_Nao_Deve_Ser_Ativada()
        {
            var art = Art();
            art.SituacaoValorID = ESituacaoART.BAIXADA;
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
            Assert.AreEqual(ESituacaoART.BAIXADA, art.SituacaoValorID);
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_Art_Estiver_Cancelada_A_Mesma_Nao_Deve_Ser_Ativada()
        {
            var art = Art();
            art.SituacaoValorID = ESituacaoART.CANCELADA;
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
            Assert.AreEqual(ESituacaoART.CANCELADA, art.SituacaoValorID);
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_Art_Estiver_Substituida_A_Mesma_Nao_Deve_Ser_Ativada()
        {
            var art = Art();
            art.SituacaoValorID = ESituacaoART.SUBSTITUÍDA;
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
            Assert.AreEqual(ESituacaoART.SUBSTITUÍDA, art.SituacaoValorID);
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_Art_Estiver_Nula_A_Mesma_Nao_Deve_Ser_Ativada()
        {
            var art = Art();
            art.SituacaoValorID = ESituacaoART.NULA;
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
            Assert.AreEqual(ESituacaoART.NULA, art.SituacaoValorID);
        }



        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_A_ART_Deve_Ficar_Ativa()
        {
            var art = Art();
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_A_ART_Estiver_Excluida_A_ART_Deve_Remover_A_Exclusao()
        {
            var art = Art();
            art.Excluido = true;
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
            Assert.False(art.Excluido);
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_A_ART_A_Data_Da_Atualizacao_Deve_Ser_A_Data_Atual()
        {
            var art = Art();
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
            Assert.True(art.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, art.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_O_Boleto_Deve_Ter_A_Propriedade_ExecutouRotinaAposBaixa_Igual_A_Sim()
        {
            var art = Art();
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
            Assert.True(art.TituloFinanceiro.Guias.Any(x => x.Boleto.Historicos.Any(b => b.ExecutouRotinaAposBaixa.HasValue && b.ExecutouRotinaAposBaixa.Value)));
        }

        [Test]
        public void Ao_Alterar_Situação_Apos_Pagamento_E_O_Boleto_Deve_Possuir_Um_Histórico_Com_A_Propriedade_ExecutouRotinaAposBaixa_Igual_A_Sim()
        {
            var art = Art();
            _repository.Setup(x => x.ObterArtsComPagamentoQueNaoExecutouRotina()).Returns(new List<Art> { art }.AsQueryable);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.SUCESSO));
            Assert.True(art.TituloFinanceiro.Guias.Any(x => x.Boleto.Historicos.Any(b => b.ExecutouRotinaAposBaixa.HasValue && b.ExecutouRotinaAposBaixa.Value)));
        }

        private Art Art()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(150)
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(150)
                .ComTotalDeParcelas(1)
                .ComPagamento(150)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var nivelOperacao = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComCodigoCONFEA((int)ENivelOperacaoArtCodigoConfea.Assistência)
                .Criar();
            var atividadeArt = AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComCodigoCONFEA((int)EAtividadeArtCodigoConfea.Assistência)
                .Criar();
            var tipoObraServico = TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComCONFEAID((int)ETipoObraServicoArtCodigoConfea.De_Receituário_Agronômico)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComNivelOperacaoArt(nivelOperacao)
                .ComAtividadeArt(atividadeArt)
                .ComTipoObraServicoArt(tipoObraServico)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();

            return ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComSituacao(ESituacaoART.CONCLUÍDA)
                .ComTituloFinanceiro(titulo)
                .ComFaixaContrato(1)
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComProfissional(profissionalSistema)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();
        }
        private List<ConfiguracaoModulo> ConfiguracoesModuloReceituario()
        {
            var configuracaoModuloFaixa1 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_1_ART)
                .ComInteiro(51)
                .Criar();
            var configuracaoModuloFaixa2 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_2_ART)
                .ComInteiro(90)
                .Criar();
            var configuracaoModuloFaixa3 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_3_ART)
                .ComInteiro(136)
                .Criar();

            return new List<ConfiguracaoModulo> { configuracaoModuloFaixa1, configuracaoModuloFaixa2, configuracaoModuloFaixa3 };
        }
    }
}