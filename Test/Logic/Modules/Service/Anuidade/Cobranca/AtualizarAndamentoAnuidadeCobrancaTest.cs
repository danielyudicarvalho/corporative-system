namespace Test.Logic.Modules.Service.Anuidade.Cobranca
{
    using Builders.Administracao;
    using Builders.Anuidade.Cobranca;
    using Builders.Art;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Cadastro.Postagem;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AtualizarAndamentoAnuidadeCobrancaTest : BaseAnuidadeCobrancaTest
    {
        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Uma_Ou_Mais_Anuidade_Quitada_A_Nova_Situação_Da_Cobrança_Deve_Ser_Encerrada_E_O_Processo_Administrativo_Deve_Ser_Arquivado()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(anuidadeCobranca.ExerciciosAtivos.Min(e => e.Exercicio), 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio), 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            anuidadeCobranca.ProfissionalSistema = profissionalSistema;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(anuidadeCobranca));

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoAnuidadeCobranca.ENCERRADA, anuidadeCobrancaAtualizarAndamento.SituacaoValorID);
                Assert.AreEqual(ESituacaoProcessoAdministrativo.ARQUIVADO, anuidadeCobrancaAtualizarAndamento.ProcessoAdministrativo.SituacaoValorID);
                Assert.AreEqual(EProcessoMotivo.Quitação_de_Anuidade, (EProcessoMotivo)anuidadeCobrancaAtualizarAndamento.ProcessoAdministrativo.ProcessoMotivoID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Uma_Ou_Mais_Anuidade_Parcelada_Não_Vencidas_E_Com_Pagamento_A_Nova_Situação_Da_Cobrança_Deve_Ser_Em_Pagamento()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First().EhParcelamento = true;
            anuidadeCobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First().ParcelasValidas.ToList().ForEach(parcela =>
            {
                parcela.ValorPago = parcela.Boleto.Valor;
                parcela.DataPagamento = Today;
            });
            var anuidadeProfissionalParcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(Today)
                .ComNumeroParcela(2)
                .Criar();
            anuidadeCobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First().Parcelas.Add(anuidadeProfissionalParcela);
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoAnuidadeCobranca.EM_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.SituacaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_A_Notificação_De_Lançamento_Assinada_A_Nova_Situação_Da_Cobrança_Deve_Ser_Assinado()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoAnuidadeCobranca.ASSINADO, anuidadeCobrancaAtualizarAndamento.SituacaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_A_Notificação_De_Lançamento_Assinada_O_Vinculo_De_Postagem_Deve_Ser_Criado()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.True(anuidadeCobrancaAtualizarAndamento.UltimaAnuidadeCobrancaNotificacao.Postagem != null);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_A_Notificação_De_Lançamento_Assinada_O_A_Data_Limite_Do_Controle_De_Postagem_Deve_Ser_A_Data_Da_Assinatura_Do_Documento()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(anuidadeCobrancaAtualizarAndamento.UltimaAnuidadeCobrancaNotificacao.ProcessoAdmDocumento.DataAssinatura.Value.Date, anuidadeCobrancaAtualizarAndamento.UltimaAnuidadeCobrancaNotificacao.Postagem.DataLimite.Date);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_A_Despacho_De_Cancelamento_Assinado_A_Nova_Situação_Da_Cobrança_Deve_Ser_Encaminhar_Para_Dívida_Ativa()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var despachoCancelamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(despachoCancelamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaDespacho = despachoCancelamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespachoID = despachoCancelamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA, anuidadeCobrancaAtualizarAndamento.SituacaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Notificação_De_Lançamento_Assinada_E_Não_Possua_AR_Gerado_A_Nova_Ação_Da_Cobrança_Deve_Ser_Gerar_AR()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ASSINADO;
            anuidadeCobranca.ProcessoAdministrativo.ControleDePostagens.Clear();
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(controleAssinatura.DataAssinatura.Value)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ENovaAcaoAnuidadeCobranca.GerarAR, anuidadeCobrancaAtualizarAndamento.NovaAcaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Notificação_De_Lançamento_Assinada_Possua_AR_Gerado_E_A_Nova_Ação_Esteja_Preenchida_A_Nova_Ação_Da_Cobrança_Deve_Ser_Nula()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ASSINADO;
            anuidadeCobranca.NovaAcaoValorID = ENovaAcaoAnuidadeCobranca.GerarAR;
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(159753)
                .ComRelatorioPostagemID(10)
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(12)
                .ComUltimoControlePostagem(controlePostagem)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .Criar();
            anuidadeCobranca.ProcessoAdministrativo.ControleDePostagens.Add(processoAdmPostagem);
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(controleAssinatura.DataAssinatura.Value)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(null, anuidadeCobrancaAtualizarAndamento.NovaAcaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Data_De_Recebimento_Do_AR_Acrescida_De_30_Dias_E_As_Anuidades_Estejam_Abertas_E_Com_Parcela_Vencida_E_Sem_Despacho_Gerado_A_Nova_Ação_Da_Cobrança_Deve_Ser_Gerar_Despacho_De_Cancelamento()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ASSINADO;
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(159753)
                .ComRelatorioPostagemID(10)
                .ComDataRecebimento(Today.AddDays(-31))
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComUltimoControlePostagem(controlePostagem)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComProcessoAdmPostagemID(12)
                .Criar();
            anuidadeCobranca.ProcessoAdministrativo.ControleDePostagens.Add(processoAdmPostagem);
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(controleAssinatura.DataAssinatura.Value)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ENovaAcaoAnuidadeCobranca.Gerar_Despacho_de_Cancelamento, anuidadeCobrancaAtualizarAndamento.NovaAcaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Data_De_Publicação_Em_Diário_Oficial_Acrescida_De_30_Dias_E_As_Anuidades_Estejam_Abertas_E_Com_Parcela_Vencida_E_Sem_Despacho_Gerado_A_Nova_Ação_Da_Cobrança_Deve_Ser_Gerar_Despacho_De_Cancelamento()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ASSINADO;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComDataPublicacao(Today.AddDays(-31))
                .ComProcessoAdmPostagemID(12)
                .Criar();
            anuidadeCobranca.ProcessoAdministrativo.ControleDePostagens.Add(processoAdmPostagem);
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(controleAssinatura.DataAssinatura.Value)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ENovaAcaoAnuidadeCobranca.Gerar_Despacho_de_Cancelamento, anuidadeCobrancaAtualizarAndamento.NovaAcaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Data_De_Publicação_Em_Diário_Oficial_Acrescida_De_Um_Período_Menor_Que_30_Dias_E_As_Anuidades_Estejam_Abertas_E_Com_Parcela_Vencida_E_Sem_Despacho_Gerado_A_Nova_Ação_Da_Cobrança_Deve_Ser_Nula()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ASSINADO;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComDataPublicacao(Today.AddDays(-29))
                .ComProcessoAdmPostagemID(12)
                .Criar();
            anuidadeCobranca.ProcessoAdministrativo.ControleDePostagens.Add(processoAdmPostagem);
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(controleAssinatura.DataAssinatura.Value)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(null, anuidadeCobrancaAtualizarAndamento.NovaAcaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Data_De_Recebimento_Do_AR_Acrescida_De_Um_Período_Menor_Que_30_Dias_E_As_Anuidades_Estejam_Abertas_E_Com_Parcela_Vencida_E_Sem_Despacho_Gerado_A_Nova_Ação_Da_Cobrança_Deve_Ser_Nula()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ASSINADO;
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(159753)
                .ComRelatorioPostagemID(10)
                .ComDataRecebimento(Today.AddDays(-29))
                .ComProcessoAdmPostagemID(12)
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComUltimoControlePostagem(controlePostagem)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .Criar();
            anuidadeCobranca.ProcessoAdministrativo.ControleDePostagens.Add(processoAdmPostagem);
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(controleAssinatura.DataAssinatura.Value)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(null, anuidadeCobrancaAtualizarAndamento.NovaAcaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Data_De_Publicação_Em_Diário_Oficial_Acrescida_De_30_Dias_E_As_Anuidades_Estejam_Abertas_E_Com_Parcela_Vencida_E_Com_Despacho_Gerado_A_Nova_Ação_Da_Cobrança_Deve_Ser_Nula()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ASSINADO;
            anuidadeCobranca.NovaAcaoValorID = ENovaAcaoAnuidadeCobranca.Gerar_Despacho_de_Cancelamento;
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(12)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComDataPublicacao(Today.AddDays(-31))
                .Criar();
            anuidadeCobranca.ProcessoAdministrativo.ControleDePostagens.Add(processoAdmPostagem);
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(controleAssinatura.DataAssinatura.Value)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15741)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            var despachoCancelamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.Documentos.Add(despachoCancelamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespacho = despachoCancelamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespachoID = despachoCancelamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(null, anuidadeCobrancaAtualizarAndamento.NovaAcaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_Que_Possua_Data_De_Recebimento_Do_AR_Acrescida_De_30_Dias_E_As_Anuidades_Estejam_Abertas_E_Com_Parcela_Vencida_E_Com_Despacho_Gerado_A_Nova_Ação_Da_Cobrança_Deve_Ser_Nula()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ASSINADO;
            anuidadeCobranca.NovaAcaoValorID = ENovaAcaoAnuidadeCobranca.Gerar_Despacho_de_Cancelamento;
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(159753)
                .ComRelatorioPostagemID(10)
                .ComDataRecebimento(Today.AddDays(-31))
                .ComProcessoAdmPostagemID(12)
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComUltimoControlePostagem(controlePostagem)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .Criar();
            anuidadeCobranca.ProcessoAdministrativo.ControleDePostagens.Add(processoAdmPostagem);
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(controleAssinatura.DataAssinatura.Value)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var notificacaoLancamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15741)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
            var despachoCancelamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(notificacaoLancamento);
            anuidadeCobranca.Documentos.Add(despachoCancelamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao = notificacaoLancamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaNotificacaoID = notificacaoLancamento.AnuidadeCobrancaDocumentoID;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespacho = despachoCancelamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespachoID = despachoCancelamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(null, anuidadeCobrancaAtualizarAndamento.NovaAcaoValorID);
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_De_Profissional_Do_Sistema_Que_Possua_A_Despacho_De_Cancelamento_Assinado_O_Profissional_Deve_Ser_Inativado_Por_Falta_De_Pagamento_De_Anuidade()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var despachoCancelamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(despachoCancelamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaDespacho = despachoCancelamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespachoID = despachoCancelamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.SituacaoProfissionalValorID);
                Assert.AreEqual(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.MotivoSituacaoValorID);
                Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.Movimentos.Last().SituacaoProfissionalValorID);
                Assert.AreEqual(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.Movimentos.Last().MotivoSituacaoValorID);
                Assert.False(anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.AnuidadesProfissionalValidas.Any(a => a.Ano > anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio)));
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_De_Profissional_Do_Sistema_Que_Possua_A_Despacho_De_Cancelamento_Assinado_O_Profissional_Profissional_Possuir_Anuidade_Ativa_Maior_Que_O_Exercício_Cobrado_Sua_Situação_Deve_SerCANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var despachoCancelamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(despachoCancelamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaDespacho = despachoCancelamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespachoID = despachoCancelamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.SituacaoProfissionalValorID);
                Assert.AreEqual(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.MotivoSituacaoValorID);
                Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.Movimentos.Last().SituacaoProfissionalValorID);
                Assert.AreEqual(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.Movimentos.Last().MotivoSituacaoValorID);
                Assert.False(anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.AnuidadesProfissionalValidas.Any(a => a.Ano > anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio)));
                Assert.True(anuidadeCobrancaAtualizarAndamento.ProfissionalSistema.AnuidadesProfissional.Where(x => x.Ano > anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio)).All(x => x.SituacaoValorID == ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA));
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_De_Empresa_Do_Sistema_Que_Possua_A_Despacho_De_Cancelamento_Assinado_A_Empresa_Deve_Ser_Inativada_Por_Falta_De_Pagamento_De_Anuidade()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(1598753)
                .ComNumero($"{Today.Year}6546456465465")
                .ComSituacao(ESituacaoART.ATIVA)
                .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComSituacao(ESituacao.ATIVO)
                .ComProfissionalSistema(profissionalSistema)
                .ComArt(art)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Empresa")
                .ComCnpj("02158423000160")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year)
                .ComNaturezaJuridicaID(1)
                .AdicionarQuadroTecnico(quadroTecnico)
                .Criar();
            quadroTecnico.EmpresaSistema = empresaSistema;
            quadroTecnico.EmpresaPessoaID = empresaSistema.PessoaID;
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var despachoCancelamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(15742)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(despachoCancelamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaDespacho = despachoCancelamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespachoID = despachoCancelamento.AnuidadeCobrancaDocumentoID;
            anuidadeCobranca.ProfissionalSistema = null;
            anuidadeCobranca.ProfissionalSistemaID = null;
            anuidadeCobranca.EmpresaSistema = empresaSistema;
            anuidadeCobranca.EmpresaSistemaID = empresaSistema.PessoaID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidadeCobrancaAtualizarAndamento.EmpresaSistema.SituacaoEmpresaSistemaValorID);
                Assert.AreEqual(EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.EmpresaSistema.MotivoSituacaoValorID);
                Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidadeCobrancaAtualizarAndamento.EmpresaSistema.EmpresaSistemaMovimentos.Last().SituacaoEmpresaSistemaValorID);
                Assert.AreEqual(EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.EmpresaSistema.EmpresaSistemaMovimentos.Last().MotivoSituacaoValorID);
                Assert.False(anuidadeCobrancaAtualizarAndamento.EmpresaSistema.AnuidadesEmpresaValidas.Any(a => a.Ano > anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio)));
                Assert.False(anuidadeCobrancaAtualizarAndamento.EmpresaSistema.ProfissionaisQuadroTecnicoValidos.Any());
                Assert.False(anuidadeCobrancaAtualizarAndamento.EmpresaSistema.ProfissionaisQuadroTecnicoInativos.Any(qt => qt.Art != null && qt.Art.SituacaoValorID == ESituacaoART.ATIVA));
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Cobrança_De_Anuidade_De_Empresa_Do_Sistema_Que_Possua_A_Despacho_De_Cancelamento_Assinado_A_Empresa_Possuir_Anuidade_Ativa_Maior_Que_O_Exercício_Cobrado_Sua_Situação_Deve_Ser_CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(1598753)
                .ComNumero($"{Today.Year}6546456465465")
                .ComSituacao(ESituacaoART.ATIVA)
                .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComSituacao(ESituacao.ATIVO)
                .ComProfissionalSistema(profissionalSistema)
                .ComArt(art)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Empresa")
                .ComCnpj("02158423000160")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year)
                .ComNaturezaJuridicaID(1)
                .AdicionarQuadroTecnico(quadroTecnico)
                .Criar();
            quadroTecnico.EmpresaSistema = empresaSistema;
            quadroTecnico.EmpresaPessoaID = empresaSistema.PessoaID;
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(Today)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComProcessoAdministrativo(anuidadeCobranca.ProcessoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var despachoCancelamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(157)
                .ComAnuidadeCobranca(anuidadeCobranca)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade)
                .Criar();
            anuidadeCobranca.Documentos.Add(despachoCancelamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaDespacho = despachoCancelamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespachoID = despachoCancelamento.AnuidadeCobrancaDocumentoID;
            anuidadeCobranca.ProfissionalSistema = null;
            anuidadeCobranca.ProfissionalSistemaID = null;
            anuidadeCobranca.EmpresaSistema = empresaSistema;
            anuidadeCobranca.EmpresaSistemaID = empresaSistema.PessoaID;
            _repository.Setup(_ => _.ObterCobrancasParaAtualizarAndamento()).Returns(new List<AnuidadeCobranca> { anuidadeCobranca }.AsQueryable());

            _service.AtualizarAndamento((anuidadeCobrancaAtualizarAndamento, total, processados) =>
            {
                Assert.True(anuidadeCobrancaAtualizarAndamento.EhValido, anuidadeCobrancaAtualizarAndamento.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidadeCobrancaAtualizarAndamento.EmpresaSistema.SituacaoEmpresaSistemaValorID);
                Assert.AreEqual(EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.EmpresaSistema.MotivoSituacaoValorID);
                Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidadeCobrancaAtualizarAndamento.EmpresaSistema.EmpresaSistemaMovimentos.Last().SituacaoEmpresaSistemaValorID);
                Assert.AreEqual(EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, anuidadeCobrancaAtualizarAndamento.EmpresaSistema.EmpresaSistemaMovimentos.Last().MotivoSituacaoValorID);
                Assert.False(anuidadeCobrancaAtualizarAndamento.EmpresaSistema.AnuidadesEmpresaValidas.Any(a => a.Ano > anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio)));
                Assert.False(anuidadeCobrancaAtualizarAndamento.EmpresaSistema.ProfissionaisQuadroTecnicoValidos.Any());
                Assert.False(anuidadeCobrancaAtualizarAndamento.EmpresaSistema.ProfissionaisQuadroTecnicoInativos.Any(qt => qt.Art != null && qt.Art.SituacaoValorID == ESituacaoART.ATIVA));
                Assert.True(anuidadeCobrancaAtualizarAndamento.EmpresaSistema.AnuidadesEmpresa.Where(x => x.Ano > anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio)).All(x => x.SituacaoValorID == ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA));
            }, fimAtualizacaoAndamento => { }, _usuarioLogado);
        }

        private AnuidadeCobranca AnuidadeCobrancaValida()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var atribuidoAoUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = (int)EServico.Processo_de_Cobrança_de_Anuidade, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .Criar();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(147)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 2)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(148)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO)
                .ComProfissionalSistema(profissionalSistema)
                .ComProcessoAdministrativo(processoAdministrativo)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            anuidadeCobrancaExercicio1.AnuidadeCobranca = anuidadeCobranca;
            anuidadeCobrancaExercicio2.AnuidadeCobranca = anuidadeCobranca;
            return anuidadeCobranca;
        }
        private ProcessoAdministrativo ProcessoAdministrativoArquivado(AnuidadeCobranca anuidadeCobranca)
        {
            anuidadeCobranca.ProcessoAdministrativo.ProcessoMotivoID = (int)EProcessoMotivo.Quitação_de_Anuidade;
            anuidadeCobranca.ProcessoAdministrativo.Descricao = $"{EProcessoMotivo.Quitação_de_Anuidade.Descricao()} {string.Join(" e ", anuidadeCobranca.ProfissionalSistema != null ? anuidadeCobranca.ProfissionalSistema.AnuidadesProfissionalValidas.Where(a => a.QuitouTodasAsParcelas).Select(a => a.Ano) : anuidadeCobranca.EmpresaSistema.AnuidadesEmpresaValidas.Where(a => a.QuitouTodasAsParcelas).Select(a => a.Ano))}";
            anuidadeCobranca.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            return anuidadeCobranca.ProcessoAdministrativo;
        }
    }
}