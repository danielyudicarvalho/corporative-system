namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao.Notificacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_Com_Deslocamento_Terrestre_E_A_Quilometragem_Não_Exceda_O_Limite_De_25_KM_O_Roteiro_Não_Deve_Possuir_Cálculo_De_Deslocamento_Terrestre()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var deslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComMunicipioOrigem(municipioOrigem)
                .ComMunicipioDestino(municipioDestino)
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre - 1)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComDeslocamentoTerrestre()
                .ComDeslocamentoTerrestre(deslocamentoTerrestre)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(EspeciePagamentoIndenizacaoQuilometro(100, 100, Now.AddDays(5)));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado)));
        }

        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_O_Roteiro_Deve_Possuir_Cálculo_Ativo_De_Diária_Inteira()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any()));
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.All(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria)));
        }

        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_Com_O_Período_Final_No_Mesmo_Dia_Do_Inicial_O_Roteiro_Não_Deve_Possuir_Cálculo_Ativo_De_Meia_Diária()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddHours(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => !r.CalculosAtivos.Any()));
        }

        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_O_Roteiro_Deve_Possuir_Cálculo_Ativo_E_Deve_Corresponder_A_Quantidade_De_Dias_Entre_Os_Períodos()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => roteiroIda.ObterTotalDiasEntrePeriodo(null) == r.CalculosAtivos.First().Quantidade));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_De_Uma_Solicitação_De_Diária_Com_Deslocamento_Terrestre_E_A_Quilometragem_Não_Exceda_O_Limite_De_25_KM_O_Roteiro_Não_Deve_Possuir_Cálculo_De_Deslocamento_Terrestre()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var deslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComMunicipioOrigem(municipioOrigem)
                .ComMunicipioDestino(municipioDestino)
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre - 1)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComDeslocamentoTerrestre()
                .ComDeslocamentoTerrestre(deslocamentoTerrestre)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(EspeciePagamentoIndenizacaoQuilometro(100, 100, Now.AddDays(5)));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(ConfiguracoesModuloDiaria().First(c => c.TipoValorID == ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre));
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDemonstrativoDespesa(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado)));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_De_Uma_Solicitação_De_Diária_O_Roteiro_Deve_Possuir_Cálculo_Ativo_De_Diária_Inteira()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(ConfiguracoesModuloDiaria().First(c => c.TipoValorID == ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre));
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDemonstrativoDespesa(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any()));
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.All(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria)));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_De_Uma_Solicitação_De_Diária_Com_O_Período_Final_No_Mesmo_Dia_Do_Inicial_O_Roteiro_Não_Deve_Possuir_Cálculo_Ativo_De_Meia_Diária()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddHours(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(ConfiguracoesModuloDiaria().First(c => c.TipoValorID == ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre));
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDemonstrativoDespesa(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => !r.CalculosAtivos.Any()));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_De_Uma_Solicitação_De_Diária_O_Roteiro_Deve_Possuir_Cálculo_Ativo_E_Deve_Corresponder_A_Quantidade_De_Dias_Entre_Os_Períodos()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(ConfiguracoesModuloDiaria().First(c => c.TipoValorID == ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre));
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDemonstrativoDespesa(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => roteiroIda.ObterTotalDiasEntrePeriodo(null) == r.CalculosAtivos.First().Quantidade));
        }

        private DiariaEspeciePagamento EspeciePagamentoDiaria(EUF uf, ETipoBeneficiario tipoBeneficiario, decimal valor)
        {
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUnidadeFederativaID((int)uf)
                .ComUf(uf.Descricao())
                .Criar();
            return DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComEspecie(EEspeciePagamento.Diária)
                .ComTipoBeneficiario(tipoBeneficiario)
                .ComValor(valor)
                .AdicionarUF(unidadeFederativa)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}