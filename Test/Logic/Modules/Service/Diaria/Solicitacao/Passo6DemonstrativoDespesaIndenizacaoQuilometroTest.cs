namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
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
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_De_Veículo_Próprio_Com_Deslocamento_E_A_Quilometragem_Não_Exceda_O_Limite_De_25_KM_O_Roteiro_Não_Deve_Possuir_Cálculo_Ativo_De_Indenização_Por_Quilometro_Rodado()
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
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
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
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any()));
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.All(c => c.EspeciePagamento.EspecieValorID != EEspeciePagamento.Indenização_por_quilometro_rodado)));
        }

        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_De_Veículo_Próprio_Com_Deslocamento_Terrestre_O_Roteiro_Deve_Possuir_Cálculo_Ativo_E_Deve_Corresponder_A_Quantidade_De_Dias_Entre_Os_Períodos_Mais_O_Cálculo_De_Indenização()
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
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre + 1)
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
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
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
            Assert.True(solicitacao.RoteirosAtivos.Any(r => roteiroIda.ObterTotalDiasEntrePeriodo(null) == r.CalculosAtivos.First(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria)?.Quantidade));
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado)));
        }

        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_De_Veículo_Próprio_Com_Deslocamento_Terrestre_Com_Cálculo_De_KM_Superior_Ao_Do_Valor_Limite_O_Roteiro_Deve_Possuir_Cálculo_Ativo_Com_O_Valor_Limite()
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
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre + 1)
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
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
                .ComDeslocamentoTerrestre()
                .ComDeslocamentoTerrestre(deslocamentoTerrestre)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            var especiePagamentoIndenizacaoQuilometro = EspeciePagamentoIndenizacaoQuilometro(100, 100, Now.AddDays(5));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(especiePagamentoIndenizacaoQuilometro);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado && c.ValorTotal == especiePagamentoIndenizacaoQuilometro.ValorLimite)));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_De_Uma_Solicitação_De_Diária_De_Veículo_Próprio_Com_Deslocamento_E_A_Quilometragem_Não_Exceda_O_Limite_De_25_KM_O_Roteiro_Não_Deve_Possuir_Cálculo_Ativo_De_Indenização_Por_Quilometro_Rodado()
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
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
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

            solicitacao = _service.InformarDemonstrativoDespesa(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any()));
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.All(c => c.EspeciePagamento.EspecieValorID != EEspeciePagamento.Indenização_por_quilometro_rodado)));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_De_Uma_Solicitação_De_Diária_De_Veículo_Próprio_Com_Deslocamento_Terrestre_O_Roteiro_Deve_Possuir_Cálculo_Ativo_E_Deve_Corresponder_A_Quantidade_De_Dias_Entre_Os_Períodos_Mais_O_Cálculo_De_Indenização()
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
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre + 1)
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
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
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

            solicitacao = _service.InformarDemonstrativoDespesa(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => roteiroIda.ObterTotalDiasEntrePeriodo(null) == r.CalculosAtivos.First(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria).Quantidade));
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado)));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_De_Uma_Solicitação_De_Diária_De_Veículo_Próprio_Com_Deslocamento_Terrestre_Com_Cálculo_De_KM_Superior_Ao_Do_Valor_Limite_O_Roteiro_Deve_Possuir_Cálculo_Ativo_Com_O_Valor_Limite()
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
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre + 1)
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
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
                .ComDeslocamentoTerrestre()
                .ComDeslocamentoTerrestre(deslocamentoTerrestre)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            var especiePagamentoIndenizacaoQuilometro = EspeciePagamentoIndenizacaoQuilometro(100, 100, Now.AddDays(5));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(especiePagamentoIndenizacaoQuilometro);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDemonstrativoDespesa(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado && c.ValorTotal == especiePagamentoIndenizacaoQuilometro.ValorLimite)));
        }

        private DiariaEspeciePagamento EspeciePagamentoIndenizacaoQuilometro(decimal valor, decimal? valorLimite, DateTime? dataValidade)
        {
            var especiePagamento = DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComEspecie(EEspeciePagamento.Indenização_por_quilometro_rodado)
                .ComValor(valor)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();

            especiePagamento.ValorLimite = valorLimite;
            especiePagamento.DataValidade = dataValidade;
            return especiePagamento;
        }
    }
}