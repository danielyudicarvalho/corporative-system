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
        public void Dada_Uma_Dívida_Ativa_Que_Possua_CDA_Informada_E_O_Número_Já_Tenha_Sido_Informado_Por_Outro_Processo_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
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
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_De_Uma_Dívida_Ativa_Que_Possua_CDA_Com_Numero_Vazio_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                //.ComNumero("147852369")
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
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_De_Uma_Dívida_Ativa_Que_Possua_CDA_Com_Valor_Menor_Ou_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(5)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_De_Uma_Dívida_Ativa_Que_Possua_CDA_Com_DataEmissao_Igual_A_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(MinValue)

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(5)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_De_Uma_Dívida_Ativa_Que_Possua_CDA_Com_DataEmissao_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(5)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_De_Uma_Dívida_Ativa_Que_Possua_CDA_Com_DataEmissao_Menor_Que_A_Data_Recebimento_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DataRecebimento = Today.AddDays(-80);
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-90))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(5)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_De_Uma_Dívida_Ativa_Que_Possua_CDA_Com_SituaçãoValorID_Menor_Ou_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComUsuarioCadastroID(5)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_De_Uma_Dívida_Ativa_Que_Possua_CDA_Com_UsuarioCadastroID_Menor_Ou_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                //.ComUsuarioCadastroID(5)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_De_Uma_Dívida_Ativa_Que_Possua_CDA_Com_DataCadastro_Igual_A_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(5)
                .Criar();
            certidaoDividaAtiva.DataCadastro = MinValue;
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_4_A_Situação_Do_Processo_Deve_Ser_CDA_Gerada()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(5)
                
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CDA_GERADA, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_4_A_Cobrança_Do_Passo_4_Deve_Ter_O_Campo_Ordem_Maior_Que_Zero()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(0, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).Ordem);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_4_A_Dívida_Deve_Possuir_Histórico_Com_Ação_CDA_Gerada()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.CDA_Gerada, dividaAtiva.Historicos.Last().AcaoValorID);
        }
    }
}