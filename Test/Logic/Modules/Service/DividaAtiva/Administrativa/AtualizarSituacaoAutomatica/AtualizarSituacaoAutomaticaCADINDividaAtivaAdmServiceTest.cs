namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.AtualizarSituacaoAutomatica
{
    using Builders.Cadastro.Postagem;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoAutomaticaDividaAtivaAdmServiceTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Prazo_CADIN_Sem_Data_Do_Recebimento_Do_AR_Físico_Situação_Da_Dívida_Ativa_Não_Deve_Sofrer_Alteração()
        {
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(1574)
                .ComDataEnvio(Today.AddDays(-100))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComCADIN(cadin)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtivaAtualizada.SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Prazo_CADIN_Com_Data_Do_Recebimento_Do_AR_Físico_Acrescido_De_90_Dias_Seja_Maior_Que_Hoje_A_Situação_Da_Dívida_Ativa_Não_Deve_Sofrer_Alteração()
        {
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(1574)
                .ComDataEnvio(Today.AddDays(-100))
                .ComDataRecebimentoAR(Today.AddDays(-89))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComCADIN(cadin)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var situacaoOriginal = dividaAtiva.SituacaoValorID;
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(situacaoOriginal, dividaAtivaAtualizada.SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Prazo_CADIN_Com_Data_Do_Recebimento_Do_AR_Físico_Acrescido_De_90_Dias_Seja_Menor_Que_Hoje_A_Nova_Situação_Da_Dívida_Ativa_Deve_Ser_CADIN()
        {
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(1574)
                .ComDataEnvio(Today.AddDays(-100))
                .ComDataRecebimentoAR(Today.AddDays(-91))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComCADIN(cadin)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoDividaAtiva.CADIN, dividaAtivaAtualizada.SituacaoValorID);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
                Assert.AreEqual(dividaAtivaAtualizada.SituacaoValorID, dividaAtivaAtualizada.Historicos.Last().SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Prazo_CADIN_Sem_Data_Do_Recebimento_Do_AR_E_Sem_Data_Da_Publicação_A_Situação_Da_Dívida_Ativa_Não_Deve_Sofrer_Alteração()
        {
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(1574)
                .ComDataEnvio(Today.AddDays(-100))
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComCADIN(cadin)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var situacaoOriginal = dividaAtiva.SituacaoValorID;
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(situacaoOriginal, dividaAtivaAtualizada.SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Prazo_CADIN_Com_Data_Do_Recebimento_Do_AR_Acrescido_De_90_Dias_Seja_Maior_Que_Hoje_A_Situação_Da_Dívida_Ativa_Não_Deve_Sofrer_Alteração()
        {
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(147852)
                .ComDataRecebimento(Today.AddDays(-89))
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComUltimoControlePostagem(controlePostagem)
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(1574)
                .ComDataEnvio(Today.AddDays(-100))
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComCADIN(cadin)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var situacaoOriginal = dividaAtiva.SituacaoValorID;
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(situacaoOriginal, dividaAtivaAtualizada.SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Prazo_CADIN_Com_Data_Do_Recebimento_Do_AR_Acrescido_De_90_Dias_Seja_Menor_Que_Hoje_A_Nova_Situação_Da_Dívida_Ativa_Deve_Ser_CADIN()
        {
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(147852)
                .ComDataRecebimento(Today.AddDays(-91))
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComUltimoControlePostagem(controlePostagem)
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(1574)
                .ComDataEnvio(Today.AddDays(-100))
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComCADIN(cadin)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoDividaAtiva.CADIN, dividaAtivaAtualizada.SituacaoValorID);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
                Assert.AreEqual(dividaAtivaAtualizada.SituacaoValorID, dividaAtivaAtualizada.Historicos.Last().SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Prazo_CADIN_Com_Data_Da_Publicação_Acrescida_De_90_Dias_Seja_Maior_Que_Hoje_A_Situação_Da_Dívida_Ativa_Não_Deve_Sofrer_Alteração()
        {
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComDataPublicacao(Today.AddDays(-89))
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(1574)
                .ComDataEnvio(Today.AddDays(-100))
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComCADIN(cadin)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var situacaoOriginal = dividaAtiva.SituacaoValorID;
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(situacaoOriginal, dividaAtivaAtualizada.SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Prazo_CADIN_Com_Data_Da_Publicação_Acrescida_De_90_Dias_Seja_Menor_Que_Hoje_A_Nova_Situação_Da_Dívida_Ativa_Deve_Ser_CADIN()
        {
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComDataPublicacao(Today.AddDays(-91))
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(1574)
                .ComDataEnvio(Today.AddDays(-100))
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComCADIN(cadin)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoDividaAtiva.CADIN, dividaAtivaAtualizada.SituacaoValorID);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
                Assert.AreEqual(dividaAtivaAtualizada.SituacaoValorID, dividaAtivaAtualizada.Historicos.Last().SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }
    }
}