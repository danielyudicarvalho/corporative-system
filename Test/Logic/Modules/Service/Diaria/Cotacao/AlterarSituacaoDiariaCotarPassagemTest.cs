namespace Test.Logic.Modules.Service.Diaria.Cotacao
{
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.Cotacao;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Cotacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public partial class DiariaCotarPassagemTest
    {
        [Test]
        public void Ao_Alterar_Situação_Da_Cotação_E_Não_For_Possível_Obter_A_Solicitacao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>()));

            var diaria = _service.AlterarSituacao(_id, DiariaCotacaoTelaAlterarSituacao(), _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_E_Não_Tiver_Uma_Solicitacao_De_Cotação_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBd = ObterDiariaParaAlterarSituacaoBD();
            solicitacaoBd.DiariaCotacaoValida = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.AlterarSituacao(_id, DiariaCotacaoTelaAlterarSituacao(), _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_E_Não_Tiver_Uma_Solicitacao_De_Cotação_Com_A_Situação_RESERVAR_PASSAGEM_ou_PASSAGEM_RESERVADA_ou_PASSAGEM_ANALISADA_ou_AUTORIZADA_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBd = ObterDiariaParaAlterarSituacaoBD();
            solicitacaoBd.DiariaCotacaoValida.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.AlterarSituacao(_id, DiariaCotacaoTelaAlterarSituacao(), _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_E_Não_Informar_Uma_Nova_Situação_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = 0;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_PASSAGEM_EMITIDA_E_Não_Informar_O_Anexo_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_PASSAGEM_EMITIDA_E_Não_Cotacoes_Com_Passagem_Ativa_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;
            tela.Passagens = PassagensCotacaoTela();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_PASSAGEM_EMITIDA_E_Possuir_Roteiro_Aéreo_E_Não_Nao_Informar_O_Eticket_Retornar_Sucesso()
        {
            var solicitacaoBd = ObterDiariaParaAlterarSituacaoBD();
            solicitacaoBd.DiariaCotacaoValida.Passagens.Add(DiariaCotacaoPassagemBuilder
                .CriarUmaNovaDiariaCotacaoPassagem()
                .ComDiariaCotacaoID(1)
                .ComRoteiro(solicitacaoBd.RoteirosAtivos.Last())
                .ComSituacao(ESituacaoDiariaCotacaoPassagem.ATIVA)
                .Criar());
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;
            tela.Passagens = PassagensCotacaoTela();
            tela.Passagens.First().Eticket = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_PASSAGEM_EMITIDA_E_Possuir_Roteiro_Aéreo_E_Não_Nao_Informar_O_Código_Da_Reservar_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBd = ObterDiariaParaAlterarSituacaoBD();
            solicitacaoBd.DiariaCotacaoValida.Passagens.Add(DiariaCotacaoPassagemBuilder
                .CriarUmaNovaDiariaCotacaoPassagem()
                .ComDiariaCotacaoID(1)
                .ComRoteiro(solicitacaoBd.RoteirosAtivos.Last())
                .ComSituacao(ESituacaoDiariaCotacaoPassagem.ATIVA)
                .Criar());
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;
            tela.Passagens = PassagensCotacaoTela();
            tela.Passagens.First().CodigoReserva = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_SOLICITAR_AUTORIZAÇÃO_E_Não_Informar_A_Justificativa_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO;
            tela.Justificativa = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_SOLICITAR_AUTORIZAÇÃO_E_Não_Informar_A_DiariaMotivoID_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO;
            tela.DiariaMotivoID = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_COTAÇÃO_ENCERRADA_E_Não_Informar_A_Justificativa_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA;
            tela.Justificativa = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_ENCERRADA_E_Não_Informar_A_DiariaMotivoID_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA;
            tela.DiariaMotivoID = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_CORREÇÃO_DO_PEDIDO_DE_DIÁRIA_E_Não_Informar_A_Justificativa_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA;
            tela.Justificativa = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_CORREÇÃO_DO_PEDIDO_DE_DIÁRIA_E_Não_Informar_A_DiariaMotivoID_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA;
            tela.DiariaMotivoID = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, DiariaCotacaoTelaAlterarSituacao(), _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_SOLICITAR_AUTORIZAÇÃO_A_Cotação_Deve_Possuir_Motivo_E_Justificativa()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.True(diaria.DiariaCotacaoValida.Justificativa != null);
            Assert.True(diaria.DiariaCotacaoValida.DiariaMotivoID != null);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().DiariaMotivoID, diaria.DiariaCotacaoValida.DiariaMotivoID);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().Justificativa, diaria.DiariaCotacaoValida.Justificativa);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().DiariaMotivoID, diaria.DiariaCotacaoValida.Historicos.Last().DiariaMotivoID);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().Justificativa, diaria.DiariaCotacaoValida.Historicos.Last().Justificativa);
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_ENCERRADA_A_Cotação_Deve_Possuir_Motivo_E_Justificativa()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.True(diaria.DiariaCotacaoValida.Justificativa != null);
            Assert.True(diaria.DiariaCotacaoValida.DiariaMotivoID != null);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().DiariaMotivoID, diaria.DiariaCotacaoValida.DiariaMotivoID);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().Justificativa, diaria.DiariaCotacaoValida.Justificativa);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().DiariaMotivoID, diaria.DiariaCotacaoValida.Historicos.Last().DiariaMotivoID);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().Justificativa, diaria.DiariaCotacaoValida.Historicos.Last().Justificativa);
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_CORREÇÃO_DO_PEDIDO_DE_DIÁRIA_A_Cotação_Deve_Possuir_Motivo_E_Justificativa()
        {
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.True(diaria.DiariaCotacaoValida.Justificativa != null);
            Assert.True(diaria.DiariaCotacaoValida.DiariaMotivoID != null);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().DiariaMotivoID, diaria.DiariaCotacaoValida.DiariaMotivoID);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().Justificativa, diaria.DiariaCotacaoValida.Justificativa);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().DiariaMotivoID, diaria.DiariaCotacaoValida.Historicos.Last().DiariaMotivoID);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().Justificativa, diaria.DiariaCotacaoValida.Historicos.Last().Justificativa);
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_PASSAGEM_EMITIDA_A_Situação_Da_Solicitacao_De_Diária_Deve_Ficar_Aguardando_Empenho()
        {
            var solicitacaoBd = ObterDiariaParaAlterarSituacaoBD();
            var passagem = DiariaCotacaoPassagemBuilder
                .CriarUmaNovaDiariaCotacaoPassagem()
                .ComDiariaCotacaoID(1)
                .ComRoteiro(solicitacaoBd.RoteirosAtivos.Last())
                .ComSituacao(ESituacaoDiariaCotacaoPassagem.ATIVA)
                .Criar();
            solicitacaoBd.DiariaCotacaoValida.Passagens.Add(passagem);
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;
            tela.Passagens = PassagensCotacaoTela();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO, diaria.SituacaoValorID);
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_COTAÇÃO_ENCERRADA_A_Situação_Da_Solicitacao_De_Diária_Deve_Ficar_Aguardando_Empenho()
        {
            var solicitacaoBd = ObterDiariaParaAlterarSituacaoBD();
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO, diaria.SituacaoValorID);
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_CORREÇÃO_DO_PEDIDO_DE_DIÁRIA_A_Situação_Da_Solicitacao_De_Diária_Deve_Ficar_AGUARDANDO_CORREÇÃO()
        {
            var solicitacaoBd = ObterDiariaParaAlterarSituacaoBD();
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO, diaria.SituacaoValorID);
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_Para_PASSAGEM_EMITIDA_As_Passagens_Ativas_Devem_Possuir_Eticket_SumarioAnexoID()
        {
            var solicitacaoBd = ObterDiariaParaAlterarSituacaoBD();
            var passagem = DiariaCotacaoPassagemBuilder
                .CriarUmaNovaDiariaCotacaoPassagem()
                .ComDiariaCotacaoID(1)
                .ComRoteiro(solicitacaoBd.RoteirosAtivos.Last())
                .ComSituacao(ESituacaoDiariaCotacaoPassagem.ATIVA)
                .Criar();
            solicitacaoBd.DiariaCotacaoValida.Passagens.Add(passagem);
            var tela = DiariaCotacaoTelaAlterarSituacao();
            tela.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;
            tela.Passagens = PassagensCotacaoTela();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.AlterarSituacao(_id, tela, _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.True(diaria.DiariaCotacaoValida.PassagensAtivas.All(x => x.SumarioAnexoID.HasValue && x.Eticket != null && x.CodigoReserva != null));
        }

        [Test]
        public void Ao_Alterar_Situação_Cotação_A_Mesma_Deve_Possuir_O_Último_Histórico_Com_Acao_Situação_Alterada_E_A_Situação_Deve_Ser_Igual_A_Informada()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAlterarSituacaoBD());

            var diaria = _service.AlterarSituacao(_id, DiariaCotacaoTelaAlterarSituacao(), _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().SituacaoValorID, diaria.DiariaCotacaoValida.SituacaoValorID);
            Assert.AreEqual(DiariaCotacaoTelaAlterarSituacao().SituacaoValorID, diaria.DiariaCotacaoValida.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(EAcaoDiariaCotacao.Situação_Alterada, diaria.DiariaCotacaoValida.Historicos.Last().AcaoValorID);
        }

        private DiariaCotacao DiariaCotacaoTelaAlterarSituacao()
        {
            return DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO)
                .ComDiariaMotivoID(5)
                .ComJustificativa("Teste")
                .Criar();
        }
        private List<DiariaCotacaoPassagem> PassagensCotacaoTela()
        {
            var sumario = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSumarioAnexoID(5)
                .ComAnexoID(5)
                .ComArquivoID(_id)
                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                .ComChavePrimariaTabela(4)
                .ComUsuarioCadastroID(55)
                .ComTipoArmazenamento(ETipoArmazenamentoArquivo.FileTable)
                .ComNomeUsuarioCadastro("Zé goré")
                .ComNomeArquivo("teste")
                .ComNomeTabela("DiariaCotacao")
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[5])
                .ComSumarioAnexo(sumario)
                .Criar();

            return new List<DiariaCotacaoPassagem>
            {
                DiariaCotacaoPassagemBuilder
                    .CriarUmaNovaDiariaCotacaoPassagem()
                    .ComDiariaCotacaoID(1)
                    .ComAnexoPassagem(anexo)
                    .ComEticket("123456")
                    .ComCodigoReserva("555")
                    .Criar()
            };
        }
        private DiariaSolicitacao ObterDiariaParaAlterarSituacaoBD()
        {
            var cotacao = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComSituacao(ESituacaoDiariaCotacao.PASSAGEM_RESERVADA)
                .Criar();
            var roteiro = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var diaria = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .AdicionarRoteiro(roteiro)
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComCotacaoValida(cotacao)
                .Criar();

            cotacao.Solicitacao = diaria;
            roteiro.Solicitacao = diaria;
            return diaria;
        }
    }
}