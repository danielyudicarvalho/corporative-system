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
        public void Ao_Salvar_Passo8_E_A_DataVencimento_Da_Carta_De_Cobrança_Estiver_Vazia_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_E_A_DataVencimento_Da_Carta_De_Cobrança_For_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComDataVencimento(MinValue)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_E_A_DataVencimento_Da_Carta_De_Cobrança_For_Menor_Que_A_Data_De_Recebimento_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComDataVencimento(Today.AddYears(-8))
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_E_A_DataPostagemAR_Da_Carta_De_Cobrança_For_Menor_Que_A_Data_De_Recebimento_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataPostagemAR(dividaAtiva.DataRecebimento.AddDays(-2))
                .ComDataVencimento(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_E_A_DataPostagemAR_Da_Carta_De_Cobrança_For_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataPostagemAR(Today.AddDays(1))
                .ComDataVencimento(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_E_A_DataPostagemAR_Da_Carta_De_Cobrança_Estiver_Preenchida_E_Numero_Do_AR_Estiver_Vazio_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComDataPostagemAR(Today.AddDays(-1))
                .ComDataVencimento(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_E_A_DataRecebimentoAR_Da_Carta_De_Cobrança_For_Menor_Que_A_DataPostagemAR_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataPostagemAR(Today.AddDays(-1))
                .ComDataRecebimentoAR(Today.AddDays(-2))
                .ComDataVencimento(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_E_A_DataRecebimentoAR_Da_Carta_De_Cobrança_For_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataPostagemAR(Today)
                .ComDataRecebimentoAR(Today.AddDays(1))
                .ComDataVencimento(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo8_E_A_DataRecebimentoAR_Da_Carta_De_Cobrança_Estiver_Preenchida_E_A_DataPostagemAR_Estiver_Vazia_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataRecebimentoAR(Today)
                .ComDataVencimento(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_3_A_Situação_Do_Processo_Deve_Ser_Carta_De_Cobrança_Gerada()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataVencimento(Today)
                .ComDataEmissao(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComValor(100)
                .ComUsuarioCadastroID(1)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_3_A_Cobrança_Do_Passo_3_Deve_Ter_O_Campo_Ordem_Maior_Que_Zero()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataVencimento(Today)
                .ComDataEmissao(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComValor(100)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(0, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).Ordem);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_3_A_Dívida_Deve_Possuir_Histórico_Com_Ação_Carta_Cobrança_Gerada()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataVencimento(Today)
                .ComDataEmissao(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComValor(100)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Carta_de_Cobrança_Gerada, dividaAtiva.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_3_E_Possua_Somente_Número_Do_AR_Informado_A_Carta_Cobrança_Deve_Possuir_Postagem_Com_AR_Informado()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataVencimento(Today)
                .ComDataEmissao(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComValor(100)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem);
            Assert.AreEqual(dividaAtivaCartaCobranca.NumeroAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.NumeroAR);
            Assert.AreEqual(Today, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.DataCadastroAR);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_3_E_Possua_Data_Da_Postagem_Do_AR_Informado_A_Carta_Cobrança_Deve_Possuir_Postagem_Com_AR_Enviado()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataPostagemAR(Today.AddDays(-1))
                .ComDataVencimento(Today)
                .ComDataEmissao(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComValor(100)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _processoAdmPostagemService.Setup(_ => _.InformarPostagemSemRelatorio(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemDataPostagem(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem);
            Assert.AreEqual(dividaAtivaCartaCobranca.NumeroAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.NumeroAR);
            Assert.AreEqual(dividaAtivaCartaCobranca.DataPostagemAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.DataCadastroAR);
            Assert.AreEqual(dividaAtivaCartaCobranca.DataPostagemAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.DataPostagem);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_3_E_Possua_Data_Do_Recebimento_Do_AR_Informado_A_Carta_Cobrança_Deve_Possuir_Postagem_Com_AR_Recebido()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR(_numeroAR)
                .ComDataPostagemAR(Today.AddDays(-1))
                .ComDataRecebimentoAR(Today)
                .ComDataVencimento(Today)
                .ComDataEmissao(Today)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComValor(100)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemVinculado(dividaAtiva));
            _processoAdmPostagemService.Setup(_ => _.InformarNumeroAR(It.IsAny<ControlePostagem>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _processoAdmPostagemService.Setup(_ => _.InformarPostagemSemRelatorio(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemDataPostagem(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today), dividaAtivaCartaCobranca.DataPostagemAR ?? Today));
            _processoAdmPostagemService.Setup(_ => _.ReceberARFisico(It.IsAny<int>(), It.IsAny<ReceberAR>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmPostagemReceberAR(ProcessoAdmPostagemDataPostagem(ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagemVinculado(dividaAtiva), new ControlePostagem(dividaAtivaCartaCobranca.NumeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), 0, _usuarioLogado.UsuarioID), dividaAtivaCartaCobranca.DataPostagemAR ?? Today), dividaAtivaCartaCobranca.DataPostagemAR ?? Today), new ReceberAR { RecebeuAR = true, DataRecebimento = dividaAtivaCartaCobranca.DataRecebimentoAR ?? Today }));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem);
            Assert.AreEqual(dividaAtivaCartaCobranca.NumeroAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.NumeroAR);
            Assert.AreEqual(dividaAtivaCartaCobranca.DataPostagemAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.DataCadastroAR);
            Assert.AreEqual(dividaAtivaCartaCobranca.DataPostagemAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.DataPostagem);
            Assert.AreEqual(dividaAtivaCartaCobranca.DataRecebimentoAR, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.DataRecebimento);
        }
    }
}