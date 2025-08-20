namespace Test.Logic.Modules.Service.Atendimento.Solicitacao
{
    using Builders.Atendimento.Solicitacao;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Entities.Atendimento;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Solicitacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Atendimento.Solicitacao;
    using global::Domain.Logic.Services.Atendimento.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AlterarSituacaoSolicitacaoAposPagamentoTest : BaseServiceTest
    {
        private readonly Mock<ISolicitacaoRepository> _repository;
        private readonly IAlterarSituacaoSolicitacaoService _service;

        public AlterarSituacaoSolicitacaoAposPagamentoTest()
        {
            _repository = new Mock<ISolicitacaoRepository>();
            _repository.Setup(x => x.Atualizar(It.IsAny<Solicitacao>())).Returns(true);

            _service = new AlterarSituacaoSolicitacaoService(_repository.Object);
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_Não_Encontrar_Boleto_Com_Pagamento_Retornar_Mensagem_Informativa()
        {
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao>().AsQueryable());

            var mensagens = _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(mensagens.Any(x => x.Tipo == ETipoMensagem.AVISO));
            Assert.AreEqual(1, mensagens.Count);
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_O_Boleto_Que_Foi_Pago_Deve_ExecutouRotinaAposBaixa_Igual_A_Sim()
        {
            var titulo = TituloTeste();
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .AdicionarTitulo(titulo)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.First().Boleto.ExecutouRotinaAposBaixa);
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_O_Boleto_Que_Foi_Pago_Deve_Possuir_Um_Histórico_Com_A_Propriedade_ExecutouRotinaAposBaixa_Igual_A_Sim()
        {
            var titulo = TituloTeste();
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .AdicionarTitulo(titulo)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.First().Boleto.Historicos.Any(t => t.ExecutouRotinaAposBaixa == true));
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_A_Situação_For_Aguardando_Pagamento_E_Não_Possuir_Anexos_A_Nova_Situação_Deve_Ser_Documento_Confirmado()
        {
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .AdicionarTitulo(TituloTeste())
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_A_Situação_For_Aguardando_Pagamento_E_Todos_Os_Anexos_Estiverem_Cancelados_A_Nova_Situação_Deve_Ser_Documento_Confirmado()
        {
            var item = SolicitacaoItemBuilder
                .CriarUmaNovaSolicitacaoItem()
                .ComSituacao(ESituacao.CANCELADO)
                .Criar();
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .AdicionarTitulo(TituloTeste())
                .AdicionarSolicitacaoItem(item)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_A_Situação_For_Aguardando_Pagamento_E_Possuir_Anexos_Confirmados_A_Nova_Situação_Deve_Ser_Documento_Confirmado()
        {
            var solicitacaoSituacao = SolicitacaoSituacaoBuilder
                .CriarUmaNovaSolicitacaoSituacaoBuilder()
                .ComSituacaoValorID(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO)
                .ComDataCadastro(Today)
                .Criar();
            var item = SolicitacaoItemBuilder
                .CriarUmaNovaSolicitacaoItem()
                .ComSituacao(ESituacao.DOCUMENTO_CONFIRMADO)
                .Criar();
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .AdicionarTitulo(TituloTeste())
                .AdicionarSolicitacaoItem(item)
                .AdicionarSolicitacaoSituacao(solicitacaoSituacao)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_A_Situação_For_Aguardando_Pagamento_E_Possuir_Anexos_Não_Confirmados_A_Nova_Situação_Deve_Ser_Aguardando_Documentacao()
        {
            var solicitacaoSituacao = SolicitacaoSituacaoBuilder
                .CriarUmaNovaSolicitacaoSituacaoBuilder()
                .ComSituacaoValorID(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .ComDataCadastro(Today)
                .Criar();
            var item = SolicitacaoItemBuilder
                .CriarUmaNovaSolicitacaoItem()
                .ComSituacao(ESituacao.DOCUMENTO_NÃO_CONFERE)
                .Criar();
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .AdicionarTitulo(TituloTeste())
                .AdicionarSolicitacaoItem(item)
                .AdicionarSolicitacaoSituacao(solicitacaoSituacao)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_Os_Boletos_Foram_Pagos_Integralmente_A_Mesma_Deve_Possuir_Uma_Situação_PAGO()
        {
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .AdicionarTitulo(TituloTeste())
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Situacoes.Any(x => x.SituacaoValorID == ESituacaoSolicitacao.PAGO));
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_A_Situação_For_Aguardando_Pagamento_E_A_Mesma_Ainda_Possuir_Boleto_Sem_Pagamento_A_Situação_Deve_Ser_Aguardando_Pagamento()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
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
                .ComSaldo(150)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                .AdicionarTitulo(TituloTeste())
                .AdicionarTitulo(titulo)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Atualizar_Situação_A_Pos_Pagamento_E_A_Situação_For_Documento_Confirmado_E_A_Mesma_Ainda_Possuir_Boleto_Sem_Pagamento_A_Situação_Deve_Ser_Aguardando_Pagamento()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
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
                .ComSaldo(150)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO)
                .AdicionarTitulo(TituloTeste())
                .AdicionarTitulo(titulo)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Atualizar_Situação_Após_Pagamento_E_A_Solicitação_Possuir_Anuidade_Profissional_O_Boleto_Não_Deve_Ter_O_Campo_Executou_Rotina_Após_Baixa()
        {
            var tituloAnuidade = TituloTeste();
            tituloAnuidade.AnuidadesProfissional.Add(new AnuidadeProfissional { SituacaoValorID = ESituacaoAnuidade.ATIVA });
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO)
                .AdicionarTitulo(TituloTeste())
                .AdicionarTitulo(tituloAnuidade)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(solicitacao.Titulos.First(t => t.AnuidadesProfissional.Any()).GuiasAtivas.First().Boleto.ExecutouRotinaAposBaixa);
        }

        [Test]
        public void Ao_Atualizar_Situação_Após_Pagamento_E_A_Solicitação_Possuir_Anuidade_Empresa_O_Boleto_Não_Deve_Ter_O_Campo_Executou_Rotina_Após_Baixa()
        {
            var tituloAnuidade = TituloTeste();
            tituloAnuidade.AnuidadesEmpresa.Add(new AnuidadeEmpresa { SituacaoValorID = ESituacaoAnuidade.ATIVA });
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSituacao(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO)
                .AdicionarTitulo(TituloTeste())
                .AdicionarTitulo(tituloAnuidade)
                .Criar();
            _repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { solicitacao }.AsQueryable());

            _service.AlterarSituacaoAposPagamento(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(solicitacao.Titulos.First(t => t.AnuidadesEmpresa.Any()).GuiasAtivas.First().Boleto.ExecutouRotinaAposBaixa);
        }

        private Titulo TituloTeste()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(150)
                .ComNumeroDeParcela(1)
                .AdicionarMovimento(TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComValor(150)
                    .Criar())
                .ComBoleto(boleto)
                .Criar();
            return TituloBuilder
                .CriarUmTitulo()
                .ComValor(150)
                .ComTotalDeParcelas(1)
                .ComPagamento(150)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
        }
    }
}