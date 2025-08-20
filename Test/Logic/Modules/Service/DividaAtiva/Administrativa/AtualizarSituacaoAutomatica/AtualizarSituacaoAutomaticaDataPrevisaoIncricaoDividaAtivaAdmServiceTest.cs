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
        [Test] public void Ao_Atualizar_A_Divida_Ativa_Que_Esteja_Com_Situação_Notificação_Gerarda__Sem_Controle_De_Postagem_A_Data_De_Previsao_de_Inscrição_Não_Deve_Sofrer_Alteração()
        {

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                    .CriarUmaNovaNotificacaoDeInscricao()
                    .ComDividaAtivaNotificacaoInscricaoID(15742)
                    .ComDataEmissao(Today)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                //Assert.False(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(null, dividaAtivaAtualizada.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_A_Divida_Ativa_Que_Esteja_Com_Situação_Notificação_Gerarda__Cuja_A_Situacao_Da_Postagem_Seja_Nao_Postado_A__Data_De_Previsao_de_Inscrição_Não_Deve_Sofrer_Alteração()
        {

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                    .CriarUmaNovaNotificacaoDeInscricao()
                    .ComDividaAtivaNotificacaoInscricaoID(15742)
                    .ComProcessoAdmPostagem(ProcessoAdmPostagemBuilder
                        .CriarUmNovoProcessoAdmPostagem()
                        .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                        .ComSituacaoPostagem(ESituacaoPostagem.NÃO_POSTADO)
                        .Criar())
                    .ComDataEmissao(Today)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                //Assert.False(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(null, dividaAtivaAtualizada.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva);
            }, fimAtualizacao => { }, _usuarioLogado);
        }
        
        [Test]
        public void Ao_Atualizar_A_Divida_Ativa_Que_Esteja_Com_Situação_Notificação_Gerarda__Cuja_A_Situacao_Da_Postagem_INFORMADO_IDENTIFICAÇÃO_AR_A__Data_De_Previsao_de_Inscrição_Não_Deve_Sofrer_Alteração()
        {

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                    .CriarUmaNovaNotificacaoDeInscricao()
                    .ComDividaAtivaNotificacaoInscricaoID(15742)
                    .ComProcessoAdmPostagem(ProcessoAdmPostagemBuilder
                        .CriarUmNovoProcessoAdmPostagem()
                        .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                        .ComSituacaoPostagem(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR)
                        .Criar())
                    .ComDataEmissao(Today)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                //Assert.False(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(null, dividaAtivaAtualizada.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva);
            }, fimAtualizacao => { }, _usuarioLogado);
        }
        
        [Test]
        public void Ao_Atualizar_A_Divida_Ativa_Que_Esteja_Com_Situação_Notificação_Gerarda__Cuja_A_Situacao_Da_Postagem_ENVIADO_AOS_CORREIOS_A__Data_De_Previsao_de_Inscrição_Não_Deve_Sofrer_Alteração()
        {

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                    .CriarUmaNovaNotificacaoDeInscricao()
                    .ComDividaAtivaNotificacaoInscricaoID(15742)
                    .ComProcessoAdmPostagem(ProcessoAdmPostagemBuilder
                        .CriarUmNovoProcessoAdmPostagem()
                        .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                        .ComSituacaoPostagem(ESituacaoPostagem.ENVIADO_AOS_CORREIOS)
                        .Criar())
                    .ComDataEmissao(Today)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                //Assert.False(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(null, dividaAtivaAtualizada.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva);
            }, fimAtualizacao => { }, _usuarioLogado);
        }
        
        [Test]
        public void Ao_Atualizar_A_Divida_Ativa_Que_Esteja_Com_Situação_Notificação_Gerarda__Cuja_A_Situacao_Da_Postagem_DEVOLVIDO_APÓS_ENTREGA_A__Data_De_Previsao_de_Inscrição_Não_Deve_Sofrer_Alteração()
        {

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                    .CriarUmaNovaNotificacaoDeInscricao()
                    .ComDividaAtivaNotificacaoInscricaoID(15742)
                    .ComProcessoAdmPostagem(ProcessoAdmPostagemBuilder
                        .CriarUmNovoProcessoAdmPostagem()
                        .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                        .ComSituacaoPostagem(ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA)
                        .Criar())
                    .ComDataEmissao(Today)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();


            _repository.Setup(_ => _.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                //Assert.False(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(null, dividaAtivaAtualizada.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva);
            }, fimAtualizacao => { }, _usuarioLogado);
        }
        
        [Test]
        public void Ao_Atualizar_A_Divida_Ativa_Que_Esteja_Com_Situação_Notificação_Gerarda__Cuja_A_Situacao_Da_Postagem_DEVOLVIDO_COM_MOTIVO_A__Data_De_Previsao_de_Inscrição_Não_Deve_Sofrer_Alteração()
        {

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                    .CriarUmaNovaNotificacaoDeInscricao()
                    .ComDividaAtivaNotificacaoInscricaoID(15742)
                    .ComProcessoAdmPostagem(ProcessoAdmPostagemBuilder
                        .CriarUmNovoProcessoAdmPostagem()
                        .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                        .ComSituacaoPostagem(ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO)
                        .Criar())
                    .ComDataEmissao(Today)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());



            _repository.Setup(_ => _.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());


            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                //Assert.False(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(null, dividaAtivaAtualizada.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_A_Dívida_Ativa_Que_Esteja_Com_Situação_Notificação_de_Gerada_Com_Situacao_Da_Postagem__RECEBIDO_AR_A_Data_De_de_Inscrição_Deve_Ser_Data_Do_Recebimento_Do_AR_Acrescida_De_30_Dias()
        {
            var dataRecebimento = Today;

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                    .CriarUmaNovaNotificacaoDeInscricao()
                    .ComProcessoAdmPostagem(ProcessoAdmPostagemBuilder
                        .CriarUmNovoProcessoAdmPostagem()
                        .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                        .ComSituacaoPostagem(ESituacaoPostagem.RECEBIDO_AR)
                        .ComUltimoControlePostagem(ControlePostagemBuilder
                            .CriarUmNovoControlePostagem()
                            .ComDataRecebimento(dataRecebimento)
                            .Criar())
                        .Criar())
                    .ComDividaAtivaNotificacaoInscricaoID(15742)
                    .ComDataEmissao(Today)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();


            _repository.Setup(_ => _.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(dataRecebimento.AddDays(30), dividaAtivaAtualizada.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_A_Dívida_Ativa_Que_Esteja_Com_Situação_Notificação_de_Gerada_Com_Situacao_Da_Postagem_Publicado_Em_Diario_Oficial_A__Data_De_Previsao_De_Inscricao_Deve_Ser_Data_Da_Publicacao_Acrescida_De_30_Dias()
        {
            var dataRecebimento = Today;


            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                    .CriarUmaNovaNotificacaoDeInscricao()
                    .ComProcessoAdmPostagem(ProcessoAdmPostagemBuilder
                        .CriarUmNovoProcessoAdmPostagem()
                        .ComSituacaoPostagem(ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL)
                        .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                        .ComDataPublicacao(dataRecebimento)
                        .Criar())
                    .ComDividaAtivaNotificacaoInscricaoID(15742)
                    .ComDataEmissao(Today)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();


            _repository.Setup(_ => _.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(dataRecebimento.AddDays(30), dividaAtivaAtualizada.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva);
            }, fimAtualizacao => { }, _usuarioLogado);
        }
    }
}