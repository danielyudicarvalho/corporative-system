namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.Postagem;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest : BaseProcessoAIServiceTest
    {
        public AtualizarSituacaoProcessoAutoInfracaoTest()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.AtualizarSituacao(new ProcessoAutoInfracao(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_ProcessoAdministrativo_Esteja_Com_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_Situação_Diferente_De_Uma_Situação_Permitida_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.MULTA_QUITADA;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Que_Tenha_Informado_Uma_Situação_Inválida_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComJustificativa("teste")
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.MULTA_QUITADA)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_A_Situação_Informada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.SituacaoValorID, situacaoTela.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_O_Campo_DataAtualizacao_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_O_Campo_DataAtualizacao_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAutoInfracao.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_O_Campo_SituaçãoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Situação_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.SituacaoValorID, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_O_Campo_DataCadastro_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.DataCadastro.Date, Today);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_O_Campo_UsuarioCadastroID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Atualizar_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UltimaAcaoValorID, EAcaoProcessoAutoInfracao.Atualizar_Situação);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTituloID(159)
                .ComValor(100)
                .Criar();
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(159)
                .ComDataRecebimento(Today.AddDays(-61))
                .ComNumeroAR("AR15644613564BR")
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComDataPublicacao(controlePostagem.DataRecebimento.Value)
                .ComUltimoControlePostagem(controlePostagem)
                .AdicionarControlePostagem(controlePostagem)
                .Criar();
            var processoAIConfissaoDividaParcela1 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComValor(100)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComValorPago(100)
                .ComDataPagamento(Today.AddMonths(-2))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var processoAIConfissaoDividaParcela2 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(2)
                .ComValor(100)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var processoAIConfissaoDividaParcela3 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(3)
                .ComValor(100)
                .ComDataVencimento(Today.LastDayOfMonth())
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var processoAIConfissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(300)
                .ComQuantidadeParcela(3)
                .ComTotalParcelaPaga(1)
                .AdicionarParcela(processoAIConfissaoDividaParcela1)
                .AdicionarParcela(processoAIConfissaoDividaParcela2)
                .AdicionarParcela(processoAIConfissaoDividaParcela3)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(1)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTitulo(tituloFinanceiro)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome(_usuarioLogado.Nome)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComEmail(_usuarioLogado.Email)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(1)
                .ComCpfCnpj("89456158900")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var servico = new Servico { ServicoID = 1, Descricao = "Serviço" };
            var historicoNovo = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAreaAtual(areaAtual)
                .ComAreaInteressada(areaAtual)
                .ComServico(servico)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaInteressadaDescricao(areaAtual.Descricao)
                .ComAreaOrigem(areaAtual)
                .ComDataAcao(Today)
                .ComUsuarioAcaoID(_usuarioLogado.UsuarioID)
                .ComDataGeracaoProtocolo(Today.AddDays(-1))
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Externo)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(areaAtual)
                .ComAreaInteressada(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComServico(servico)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Físico)
                .ComNumeroProtocolo("123456")
                .ComDataGeracaoProtocolo(Today.AddDays(-1))
                .AdicionarInteressado(interessado)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Externo)
                .AdicionarHistorico(historicoNovo)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Receber)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .AdicionarDocumento(documento)
                .ComAssunto("Novo Assunto")
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.GERADO)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .AdicionarConfissaoDivida(processoAIConfissaoDivida)
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativoAndamentoAtualizado(string descricao)
        {
            var processoAdministrativo = ProcessoAutoInfracaoValido().ProcessoAdministrativo;
            processoAdministrativo.Descricao = descricao;
            processoAdministrativo.AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Atualizar_o_Andamento, _usuarioLogado.UsuarioID);
            return processoAdministrativo;
        }
    }
}