namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo8
{
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Postagem;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Postagem;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso8ServiceTest
    {
        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_DataEnvio_Estiver_Nula_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_DataEnvio_For_MinValue_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(MinValue)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_DataEnvio_For_Maior_Que_A_Data_Atual_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(1))
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_Possuir_Data_Da_Postagem_De_AR_E_O_Numero_Do_AR_Estiver_Vazio_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(-1))
                .ComDataPostagemAR(Today)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_Data_Da_Postagem_De_AR_For_Igual_A_MinValue_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(-1))
                .ComDataPostagemAR(MinValue)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_Data_Da_Postagem_De_AR_For_Maior_Que_A_Data_Atual_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(-1))
                .ComDataPostagemAR(Today.AddDays(1))
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_Data_Da_Postagem_De_AR_Menor_Que_A_Data_De_Envio_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(-1))
                .ComDataPostagemAR(Today.AddDays(-2))
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_Possuir_Data_De_Recebimento_De_AR_E_A_Data_Da_Postagem_Do_AR_Estiver_Vazia_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(-1))
                .ComDataRecebimentoAR(Today)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_Data_De_Recebimento_De_AR_For_Igual_A_MinValue_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(-1))
                .ComDataPostagemAR(Today)
                .ComDataRecebimentoAR(MinValue)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_Data_De_Recebimento_De_AR_For_Maior_Que_A_Data_Atual_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(-1))
                .ComDataPostagemAR(Today)
                .ComDataRecebimentoAR(Today.AddDays(1))
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_E_A_Data_De_Recebimento_De_AR_Menor_Que_A_Data_Da_Postagem_Do_AR_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddDays(-1))
                .ComDataPostagemAR(Today.AddDays(-1))
                .ComDataRecebimentoAR(Today.AddDays(-2))
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_Com_Uma_Cobranca_Do_Tipo_CADIN_Quando_A_Data_De_Envio_For_Menor_Que_A_Data_De_Recebimento_Do_Processo_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today.AddYears(-5))
                .ComDataPostagemAR(Today)
                .ComDataRecebimentoAR(Today)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_5_A_Situação_Do_Processo_Deve_Ser_CADIN()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComValor(100)
                .ComCADIN(dividaAtivaCADIN)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CADIN, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_5_A_Cobrança_Do_Passo_5_Deve_Ter_O_Campo_Ordem_Maior_Que_Zero()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCADIN(dividaAtivaCADIN)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(0, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).Ordem);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_5_A_Dívida_Deve_Possuir_Histórico_Com_Ação_CADIN()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCADIN(dividaAtivaCADIN)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.CADIN, dividaAtiva.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_5_E_Possua_Somente_Número_Do_AR_Informado_O_CADIN_Deve_Possuir_Postagem_Com_AR_Informado()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCADIN(dividaAtivaCADIN)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem);
            Assert.AreEqual(dividaAtivaCADIN.NumeroAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.NumeroAR);
            Assert.AreEqual(Today, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.DataCadastroAR);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_5_E_Possua_Data_Da_Postagem_Do_AR_Informado_O_CADIN_Deve_Possuir_Postagem_Com_AR_Enviado()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today)
                .ComDataPostagemAR(Today)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCADIN(dividaAtivaCADIN)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));
            _processoAdmPostagemService.Setup(_ => _.InformarPostagemSemRelatorio(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemDataPostagem(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today), dividaAtivaCADIN.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem);
            Assert.AreEqual(dividaAtivaCADIN.NumeroAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.NumeroAR);
            Assert.AreEqual(dividaAtivaCADIN.DataPostagemAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.DataCadastroAR);
            Assert.AreEqual(dividaAtivaCADIN.DataPostagemAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.DataPostagem);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_5_E_Possua_Data_Do_Recebimento_Do_AR_Informado_O_CADIN_Deve_Possuir_Postagem_Com_AR_Recebido()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCADIN = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(15)
                .ComDataEnvio(Today)
                .ComDataPostagemAR(Today)
                .ComDataRecebimentoAR(Today)
                .ComNumeroAR(_numeroAR)
                .Criar();
            var dividaAtivaCobrancaCADIN = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCADIN(dividaAtivaCADIN)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCADIN);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today));
            _processoAdmPostagemService.Setup(_ => _.InformarPostagemSemRelatorio(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemDataPostagem(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today), dividaAtivaCADIN.DataPostagemAR ?? Today));
            _processoAdmPostagemService.Setup(_ => _.ReceberARFisico(It.IsAny<int>(), It.IsAny<ReceberAR>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemReceberAR(ProcessoAdmPostagemDataPostagem(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCADIN.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCADIN.DataPostagemAR ?? Today), dividaAtivaCADIN.DataPostagemAR ?? Today), new ReceberAR { RecebeuAR = true, DataRecebimento = dividaAtivaCADIN.DataRecebimentoAR ?? Today }));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem);
            Assert.AreEqual(dividaAtivaCADIN.NumeroAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.NumeroAR);
            Assert.AreEqual(dividaAtivaCADIN.DataPostagemAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.DataCadastroAR);
            Assert.AreEqual(dividaAtivaCADIN.DataPostagemAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.DataPostagem);
            Assert.AreEqual(dividaAtivaCADIN.DataRecebimentoAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.ProcessoAdmPostagem.UltimoControlePostagem.DataRecebimento);
        }
    }
}