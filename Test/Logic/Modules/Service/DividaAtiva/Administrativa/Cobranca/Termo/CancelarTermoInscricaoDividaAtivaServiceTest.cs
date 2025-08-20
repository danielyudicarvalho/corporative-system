namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Termo
{
    using System.Linq;
    using Moq;
    using NUnit.Framework;
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Financeiro.Boleto;
    using static System.DateTime;
    public partial class TermoInscricaoDividaAtivaServiceTest
    {

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_E_Não_For_Possível_Obter_A_Divida_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var divida = service.CancelarTermo(0, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_E_A_Situação_Da_Dívida_Não_E_AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO_Ou_TERMO_DE_INSCRIÇÃO_GERADO_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);


            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_E_A_Situação_Do_Processo_Adm_Nao_E_Ativo_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            dividaDB.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);


            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_E_A_Divida_Possui_Uma_Situacao_De_Pagamento_Diferente_De_Em_Pagamento_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            dividaDB.DividaAtivaCobrancaValida.SituacaoPagamentoValorID =
                ESituacaoPagamentoDividaAtivaCobranca.PARCELADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);


            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_E_O_Tipo_Da_Cobranca_Valida_E_Diferente_De_Termo_De_Inscricao_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            dividaDB.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.CDA;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);


            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_E_A_Mesma_Estiver_Em_Pagamento_Com_Boleto_Nao_Vencido_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            dividaDB.DividaAtivaCobrancaValida.SituacaoPagamentoValorID =
                ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaDB.DividaAtivaCobrancaValida.ControlePagamentoValido =
                DividaAtivaCobrancaControlePagamentoBuilder
                    .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                    .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                    .ComPagamento(DividaAtivaCobrancaPagamentoBuilder.CriarUmaNovaDividaAtivaCobrancaPagamento()
                        .ComTitulo(TituloBuilder
                            .CriarUmTitulo()
                            .ComValor(100)
                            .ComSituacao(ESituacaoTitulo.ATIVO)
                            .ComSaldo(100)
                            .AdicionarGuia(GuiaBuilder
                                .CriarUmaGuia()
                                .ComDataVencimento(Today.AddDays(1))
                                .ComSituacao(ESituacaoGuia.ATIVO)
                                .ComBoleto(BoletoBuilder
                                    .CriarUmNovoBoleto()
                                    .ComDataVencimento(Today.AddDays(1))
                                    .ComValor(100)
                                    .ComSituacao(ESituacaoBoleto.PENDENTE)
                                    .Criar())
                                .ComValor(100)
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);


            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_E_Não_For_Possível_Criar_O_Documento_De_Cancelamento_No_ProcessoADM_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoProcessoAdmService.Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento { EhValido = false });

            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_E_Não_For_Possível_Finalizar_O_Documento_De_Cancelamento_No_ProcessoADM_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoProcessoAdmService.Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());
            documentoProcessoAdmService.Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento { EhValido = false });

            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoProcessoAdmService.Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());
            documentoProcessoAdmService.Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());

            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_A_Situacao_Da_Divida_Deve_Ser_Notificacao_Gerada()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoProcessoAdmService.Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());
            documentoProcessoAdmService.Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());

            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);
            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA, divida.SituacaoValorID);
        }


        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_Cuja_A_Ultima_Cobranca_For_Carta_De_Coranca_A_Situacao_Da_Divida_Deve_Ser_CARTA_DE_COBRANÇA_GERADA()
        {
            var dividaDB = DividaTermoAnexo();

            dividaDB.Cobrancas.Clear();
            dividaDB.Cobrancas.Add(DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .AdicionarMemoriaCalculo(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() })
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar());

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoProcessoAdmService.Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());
            documentoProcessoAdmService.Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());

            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);
            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, divida.SituacaoValorID);
        }


        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_A_O_Ultimo_Historico_Deve_Ser_Termo_De_Inscricao_Cancelado()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoProcessoAdmService.Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());
            documentoProcessoAdmService.Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());

            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);
            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Termo_de_Inscrição_Cancelado, divida.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Ao_Cancelar_Termo_De_Inscricao_A_Cobranca_Valida_Deve_Ser_Notificacao_De_Incricao()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoProcessoAdmService.Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());
            documentoProcessoAdmService.Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmDocumento());

            var divida = service.CancelarTermo(dividaDB.DividaAtivaID, _usuarioLogado);
            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição, divida.DividaAtivaCobrancaValida.TipoCobrancaValorID);
        }

    }
}