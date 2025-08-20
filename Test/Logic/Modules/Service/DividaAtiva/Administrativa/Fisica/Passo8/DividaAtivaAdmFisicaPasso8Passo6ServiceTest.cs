namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo8
{
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso8ServiceTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Possua_Protesto_Informado_E_Não_Possua_CDA_Informada_Ativa_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.CANCELADA)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.CANCELADA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Possua_Protesto_Informado_E_Possua_CADIN_Informado_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .Criar();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Em_Possua_Uma_Cobranca_Do_Tipo_Protesto_E_DataEnvioProtesto_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                //.ComDataEnvioProtesto(Today)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Em_Possua_Uma_Cobranca_Do_Tipo_Protesto_E_DataEnvioProtesto_For_Menor_Que_A_Data_Emissão_Da_CDA_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today.AddDays(-5))
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Em_Possua_Uma_Cobranca_Do_Tipo_Protesto_E_DataEnvioProtesto_For_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today.AddDays(5))
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Em_Possua_Uma_Cobranca_Do_Tipo_Protesto_E_DataProtesto_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataEnvioProtesto(Today)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Em_Possua_Uma_Cobranca_Do_Tipo_Protesto_E_DataProtesto_For_Menor_Que_A_Data_De_Envio_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataEnvioProtesto(Today)
                .ComDataProtesto(Today.AddDays(-1))
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Em_Possua_Uma_Cobranca_Do_Tipo_Protesto_E_DataProtesto_For_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataEnvioProtesto(Today)
                .ComDataProtesto(Today.AddDays(1))
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_6_A_Situação_Do_Processo_Deve_Ser_Em_Protesto()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .ComCartorioID(1)
                
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.EM_PROTESTO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_6_A_Cobrança_Do_Passo_6_Deve_Ter_O_Campo_Ordem_Maior_Que_Zero()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                
                .ComCartorioID(1)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(0, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto).Ordem);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_6_A_Dívida_Deve_Possuir_Histórico_Com_Ação_Protestado()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .ComCartorioID(1)
                
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Protestado, dividaAtiva.Historicos.Last().AcaoValorID);
        }
    }
}