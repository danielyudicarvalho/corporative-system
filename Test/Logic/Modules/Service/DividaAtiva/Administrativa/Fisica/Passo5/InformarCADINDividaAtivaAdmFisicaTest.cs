namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo5
{
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public class InformarCADINDividaAtivaAdmFisicaTest : BaseDividaAtivaAdmFisicaTest
    {
        [Test]
        public void Ao_Informar_CADIN_E_Não_Encontrar_A_Dívida_Na_Base_De_Dados_Deve_Retornar_Quebra_Regra()
        {
            var dividaAtiva = _service.InformarCadin(0, true, CADINTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Não_E_A_Dívida_Não_Com_A_Situação_PRÉ_CADASTRO_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            divida.SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, CADINTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_A_Dívida_Não_Possui_As_Informações_Do_Processo_Passo_2_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            divida.DividaAtivaAI = null;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, CADINTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Não_Informar_A_Data_De_Envio_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataEnvio = null;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Envio_Invalida_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataEnvio = MinValue;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Envio_Futura_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataEnvio = Today.AddDays(1);
            cadinTela.DataPostagemAR = cadinTela.DataEnvio;
            cadinTela.DataRecebimentoAR = cadinTela.DataEnvio;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Envio_For_Menor_Que_A_Data_De_Recebimento_Do_Processo_Na_Dívida_Ativa_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataEnvio = (cadinTela.DataRecebimentoAR ?? Today).AddDays(-1);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_Da_Postagem_Do_AR_E_Não_Informar_O_Numero_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.NumeroAR = null;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_Da_Postagem_Do_AR_E_Informar_Uma_Data_Invalida_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataPostagemAR = MinValue;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_Da_Postagem_Do_AR_E_A_Data_For_Futura_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataPostagemAR = Today.AddDays(5);
            cadinTela.DataRecebimentoAR = cadinTela.DataPostagemAR;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_Da_Postagem_Do_AR_Anterior_A_Data_Envio_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataPostagemAR = (cadinTela.DataEnvio ?? Today).AddDays(-1);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_Do_Recebimento_Do_AR_E_Não_Informar_A_Data_Da_Postagem_Do_AR_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataPostagemAR = null;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_Do_Recebimento_Do_AR_E_Informar_Uma_Data_Invalida_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataRecebimentoAR = MinValue;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_Do_Recebimento_Do_AR_E_A_Data_For_Futura_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataRecebimentoAR = Today.AddDays(5);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_Do_Recebimento_Do_AR_Anterior_A_Data_da_Postagem_Do_AR_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            cadinTela.DataRecebimentoAR = (cadinTela.DataPostagemAR ?? Today).AddDays(-1);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Inclusão_Invalida_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoInclusao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Inclusão)
                .ComData(MinValue)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoInclusao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Inclusão_Menor_Que_A_Data_Do_Envio_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoInclusao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Inclusão)
                .ComData((cadinTela.DataEnvio ?? Today).AddDays(-1))
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoInclusao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Suspensão_Invalida_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoSuspensao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Suspensão)
                .ComData(MinValue)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoSuspensao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Suspensão_Menor_Que_A_Data_De_Inclusão_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var dataInclusao = Today.AddDays(-1);
            var historicoInclusao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Inclusão)
                .ComData(dataInclusao)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoInclusao);
            var historicoSuspensao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Suspensão)
                .ComData(dataInclusao.AddDays(-1))
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoSuspensao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Suspensão_Menor_Que_A_Data_Do_Envio_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoInclusao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Suspensão)
                .ComData((cadinTela.DataEnvio ?? Today).AddDays(-1))
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoInclusao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Reativação_Invalida_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoReativacao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Reativação)
                .ComData(MinValue)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoReativacao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Reativação_Menor_Que_A_Data_De_Suspensão_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var dataSuspensao = Today.AddDays(-1);
            var historicoSuspensao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Suspensão)
                .ComData(dataSuspensao)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoSuspensao);
            var historicoReativacao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Reativação)
                .ComData(dataSuspensao.AddDays(-1))
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoReativacao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Reativação_Menor_Que_A_Data_De_Inclusão_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var dataInclusao = Today.AddDays(-1);
            var historicoInclusao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Inclusão)
                .ComData(dataInclusao)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoInclusao);
            var historicoReativacao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Reativação)
                .ComData(dataInclusao.AddDays(-1))
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoReativacao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Informar_A_Data_De_Reativação_Menor_Que_A_Data_Do_Envio_Deve_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoReativacao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Reativação)
                .ComData((cadinTela.DataEnvio ?? Today).AddDays(-1))
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoReativacao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Atender_Todas_As_Regras_do_Negócio_Retornar_Sucesso()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, CADINTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_CADIN_Com_Data_De_Inclusão_O_CADIN_Deve_Possuir_Histórico_Valido()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoInclusao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Inclusão)
                .ComData(Today)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoInclusao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.Any(cobranca => cobranca.CADIN.Historicos.Any(historico => historico.TipoDataValorID == historicoInclusao.TipoDataValorID && historico.Data == historicoInclusao.Data)));
        }

        [Test]
        public void Ao_Informar_CADIN_Com_Data_De_Suspensão_O_CADIN_Deve_Possuir_Histórico_Valido()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoSuspensao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Suspensão)
                .ComData(Today)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoSuspensao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.Any(cobranca => cobranca.CADIN.Historicos.Any(historico => historico.TipoDataValorID == historicoSuspensao.TipoDataValorID && historico.Data == historicoSuspensao.Data)));
        }

        [Test]
        public void Ao_Informar_CADIN_Com_Data_De_Reativação_O_CADIN_Deve_Possuir_Histórico_Valido()
        {
            var divida = ObterDivida();
            var cadinTela = CADINTela();
            var historicoReativacao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Reativação)
                .ComData(Today)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            cadinTela.Historicos.Add(historicoReativacao);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, cadinTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.Any(cobranca => cobranca.CADIN.Historicos.Any(historico => historico.TipoDataValorID == historicoReativacao.TipoDataValorID && historico.Data == historicoReativacao.Data)));
        }

        [Test]
        public void Ao_Informar_CADIN_Para_Uma_Cobranca_Cancelada_Deve_Ativar_A_Cobranca()
        {
            var divida = ObterDivida();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComDividaAtivaCobrancaID(5)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComSituacao(ESituacaoDividaAtivaCobranca.CANCELADA)
                .ComUsuarioCadastroID(9)
                .Criar();
            divida.Cobrancas.Add(cobranca);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, CADINTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.Any(x => x.DividaAtivaCobrancaID == cobranca.DividaAtivaCobrancaID));
        }

        [Test]
        public void Ao_Informar_CADIN_E_Verificar_Se_A_Situacao_Da_Cobranca_Esta_Ativa()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, CADINTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.Any());
        }

        [Test]
        public void Ao_Informar_CADIN_E_Verificar_Se_A_Data_De_Envio_Foi_Preenchida()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, CADINTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.Any(x => x.CADIN.DataEnvio.HasValue));
        }

        [Test]
        public void Ao_Informar_CADIN_E_Verificar_Se_O_Passo_5_Foi_Gravado()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, CADINTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Passos.Any(x => x.PassoValorID == EPassoDividaAtiva.Passo_5________Informações_do_CADIN));
        }

        [Test]
        public void Ao_Informar_CADIN_E_Verificar_Se_O_UsuarioID_Foi_Gravado()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, true, CADINTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Passos.Any(x => x.UsuarioID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Ao_Não_Enviar_Para_O_CADIN_A_Cobrança_Deve_Ser_Excluída()
        {
            var divida = ObterDivida();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComDividaAtivaCobrancaID(5)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();
            divida.Cobrancas.Add(cobranca);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, false, null, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Cobrancas.Any(x => x.SituacaoValorID == ESituacaoDividaAtivaCobranca.EXCLUÍDA));
        }

        [Test]
        public void Ao_Não_Enviar_Para_O_CADIN_O_Passo_Deve_Ser_5()
        {
            var divida = ObterDivida();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComDividaAtivaCobrancaID(5)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();
            divida.Cobrancas.Add(cobranca);

            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, false, null, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Passos.Any(x => x.PassoValorID == EPassoDividaAtiva.Passo_5________Informações_do_CADIN));
        }

        [Test]
        public void Ao_Não_Enviar_Para_O_CADIN_O_Usuario_Do_Passo_5_Deve_Ser_Usuario_Logado()
        {
            var divida = ObterDivida();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComDividaAtivaCobrancaID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            divida.Cobrancas.Add(cobranca);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarCadin(divida.DividaAtivaID, false, null, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Passos.Any(x => x.PassoValorID == EPassoDividaAtiva.Passo_5________Informações_do_CADIN && x.UsuarioID == _usuarioLogado.UsuarioID));
        }

        private DividaAtivaCADIN CADINTela()
        {
            return DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDataEnvio(Today.AddDays(-10))
                .ComDataPostagemAR(Today.AddDays(-5))
                .ComDataRecebimentoAR(Today.AddDays(-2))
                .ComNumeroAR("123456")
                .Criar();
        }
        private DividaAtiva ObterDivida()
        {
            var dividaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(5)
                .ComDataRecebimentoAR(Today)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComDividaAtivaAI(dividaAI)
                .ComDataRecebimento(Today.AddDays(-15))
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(5)
                .ComProcessoAdministrativoID(5)
                .ComDividaAtivaID(5)
                .Criar();
        }
    }
}