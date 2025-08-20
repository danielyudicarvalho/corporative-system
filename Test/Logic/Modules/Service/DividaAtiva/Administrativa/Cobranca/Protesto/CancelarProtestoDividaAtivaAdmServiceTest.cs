namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Protesto
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using static System.DateTime;

    [TestFixture]
    public class CancelarProtestoDividaAtivaAdmServiceTest : BaseProtestoDividaAtivaAdmServiceTest
    {

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_E_Nao_For_Possivel_Obter_A_Divida_Retornar_Quebra_De_Regra()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_E_A_Divida_Situacao_Da_Divida_For_Diferente_De_Em_Protesto_Ou_Aguardando_Data_Do_Protesto_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaAtivaValida();
            dividaBD.SituacaoValorID = ESituacaoDividaAtiva.CDA_GERADA;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_E_Tipo_Da_Cobranca_Valida_Nao_For_Protesto_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaAtivaValida();
            dividaBD.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.CADIN;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_E_A_Situacao_Do_Pagamento_For_Pago_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaAtivaValida();
            dividaBD.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_E_A_Situacao_Do_Pagamento_For_Em_Pagamento_E_Possuir_Um_Boleto_Que_Nao_Esta_Vencido_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaAtivaValida();
            dividaBD.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaBD.DividaAtivaCobrancaValida.ControlePagamentoValido =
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

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var dividaBD = DividaAtivaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_Que_A_Situacao_For_Em_Protesto_O_Cancelamento_Deve_Ser_Executado()
        {
            var dividaBD = DividaAtivaValida();
            dividaBD.SituacaoValorID = ESituacaoDividaAtiva.EM_PROTESTO;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_Que_A_Situacao_For_AGUARDANDO_DATA_DO_PROTESTO_O_Cancelamento_Deve_Ser_Executado()
        {
            var dividaBD = DividaAtivaValida();
            dividaBD.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO;

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_A_Mesma_Deve_Ficar_Com_A_Situacao_Cda_Gerada()
        {
            var dividaBD = DividaAtivaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CDA_GERADA,dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_A_Mesma_Deve_Ficar_Com_A_Cobranca_Valida_Do_Tipo_CDA()
        {
            var dividaBD = DividaAtivaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoCobrancaDividaAtiva.CDA, dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID);
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_A_Mesma_Deve_Possuir_Um_Historico_Do_Tipo_Protesto_Cancelado()
        {
            var dividaBD = DividaAtivaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            var historico = dividaAtiva.Historicos.Last();

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CDA_GERADA, historico.SituacaoValorID);
            Assert.AreEqual(EAcaoDividaAtiva.Protesto_Cancelado, historico.AcaoValorID);
            Assert.AreEqual(Today, historico.DataCadastro.Date);
            Assert.AreEqual(usuarioLogado.UsuarioID, historico.UsuarioCadastroID);
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_A_Cobrança_Do_Protesto_Deve_Estar_Cancelada_Junto_Com_A_CDA()
        {
            var dividaBD = DividaAtivaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            var cobranca = dividaAtiva.Cobrancas.First(x => x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Protesto);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaCobranca.CANCELADA, cobranca.SituacaoValorID);
            Assert.AreEqual(ESituacaoCertidaoDividaAtiva.CANCELADA, cobranca.CertidaoDividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_Os_Campos_Do_Protesto_Devem_Estar_Limpos_Na_CDA_Ativa()
        {
            var dividaBD = DividaAtivaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoCobrancaDividaAtiva.CDA, dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.CartorioID);
        }


        [Test]
        public void Ao_Cancelar_A_Cobrança_Em_Protesto_A_Cobrança_Do_Protesto_Deve_Estar_Cancelada_E_As_Informacoes_Do_Protesto_Devem_Ser_Mantidas()
        {
            var dividaBD = DividaAtivaValida();

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBD);

            var dividaAtiva = service.CancelarProtesto(1, usuarioLogado);

            var cobranca = dividaAtiva.Cobrancas.First(x => x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Protesto);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaCobranca.CANCELADA, cobranca.SituacaoValorID);
            Assert.AreEqual(ESituacaoCertidaoDividaAtiva.CANCELADA, cobranca.CertidaoDividaAtiva.SituacaoValorID);
            Assert.AreNotEqual(null, cobranca.CertidaoDividaAtiva.DataEnvioProtesto);
            Assert.AreNotEqual(null, cobranca.CertidaoDividaAtiva.DataEnvioProtesto);
            Assert.AreNotEqual(null, cobranca.CertidaoDividaAtiva.CartorioID);
        }



        private DividaAtiva DividaAtivaValida()
        {
            
                var areaAtual = AreaBuilder
                    .CriarUmaNovaArea()
                    .ComDescricao("Área Atual")
                    .ComAreaID(usuarioLogado.PessoaAreas.First().AreaID)
                    .Criar();
                var usuario = UsuarioBuilder
                    .CriarUmNovoUsuario()
                    .ComUsuarioID(usuarioLogado.UsuarioID)
                    .ComNome(usuarioLogado.Nome)
                    .ComCpf(usuarioLogado.CPF)
                    .Criar();
                var sumarioAnexo = new SumarioAnexo
                {
                    SumarioAnexoID = 1,
                    ArquivoID = Guid.NewGuid(),
                    SituacaoValorID = ESituacaoSumarioAnexo.ATIVO
                };
                var documentoCDA = ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .ComProcessoAdmDocumentoID(15963)
                    .ComTitulo("Titulo")
                    .ComSumarioAnexo(sumarioAnexo)
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .ComAreaCadastro(areaAtual)
                    .Criar();

                var processoAdministrativo = ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(1)
                    .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                    .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                    .ComAreaAtual(areaAtual)
                    .ComAreaOrigem(areaAtual)
                    .ComUsuarioRecebimentoAtual(usuario)
                    .ComAssunto("Assunto")
                    .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                    .AdicionarDocumento(documentoCDA)
                    .AdicionarInteressado(ProcessoAdmInteressadoBuilder
                        .CriarUmNovoProcessoAdmInteressado()
                        .ComProcessoAdmInteressadoID(20)
                        .ComSituacao(ESituacao.ATIVO)
                        .ComNome("Interessado")
                        .ComCpfCnpj("65035520846")
                        .ComPessoa(PessoaFisicaBuilder
                            .CriarUmaNovaPessoaFisica()
                            .ComPessoa(PessoaBuilder
                                .CriarUmaNovaPessoa()
                                .ComCpfCnpj("65035520846")
                                .ComPessoaID(5)
                                .ComNome("Interessado")
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar();
                documentoCDA.Processo = processoAdministrativo;
                documentoCDA.ProcessoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
               
                var cobrancaCda = DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .ComDividaAtivaCobrancaID(15742)
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                    .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                    .ComCertidaoDividaAtiva(CertidaoDividaAtivaBuilder
                        .CriarUmaNovaCertidaoDividaAtiva()
                        .ComCertidaoDividaAtivaID(15874)
                        .ComProcessoAdmDocumento(documentoCDA)
                        .ComDataProtesto(Today)
                        .ComDataEnvioProtesto(Today.AddDays(-5))
                        .ComCartorioID(25)
                        .ComDataEmissao(Today)
                        .Criar())
                    .ComValor(100)
                    .Criar();


                var protesto = DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .ComCertidaoDividaAtiva(cobrancaCda.CertidaoDividaAtiva)
                    .ComFase(EFaseDividaAtiva.Administrativa)
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                    .Criar();
                    

                return DividaAtivaBuilder
                    .CriarUmaNovaDividaAtiva()
                    .ComDividaAtivaID(10)
                    .ComProcessoAdministrativo(processoAdministrativo)
                    .ComSituacao(ESituacaoDividaAtiva.EM_PROTESTO)
                    .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                    .ComFase(EFaseDividaAtiva.Administrativa)
                    .AdicionarCobranca(cobrancaCda)
                    .ComDividaAtivaCobrancaValida(protesto)
                    .AdicionarCobranca(protesto)
                    .Criar();
            
        }
    }
}