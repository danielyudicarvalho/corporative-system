namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao.Notificacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {

        [Test]
        public void Ao_Gerar_Demonstrativo_De_Despesa_De_Participacao_De_Evento_Para_Beneficiario_Diferente_De_Conselheiro_Que_Total_De_Diarias_For_Maior_Que_Cinco_Diarias_Nao_Deve_Gerar_Memoria_De_Calculo()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Empregado);
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(12)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(22)
                .ComUnidadeFederativaID((int)EUF.MG)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(6))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddDays(6))
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(Now.AddDays(6).AddHours(8))
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Roteiros.Add(roteiroVolta);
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
            Assert.True(solicitacao.ObterQuantidadeTotalDeDiarias() > LimiteDiariaParticipacaoEventoConselheiro);
            Assert.AreEqual(null, solicitacao.MemoriaCalculoEventoExterno);
            Assert.AreEqual(null, solicitacao.ValorTotalDiariaEventoExterno);
        }

        [Test]
        public void Ao_Gerar_Demonstrativo_De_Despesa_De_Participacao_Diferente_De_Evento_Para_Beneficiario_Conselheiro_Que_Total_De_Diarias_For_Maior_Que_Cinco_Diarias_Nao_Deve_Gerar_Memoria_De_Calculo()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Conselheiro);
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Serviços_de_interesse_do_Sistema_CONFEA__CREA;
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(12)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(22)
                .ComUnidadeFederativaID((int)EUF.MG)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(6))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddDays(6))
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(Now.AddDays(6).AddHours(8))
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Roteiros.Add(roteiroVolta);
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
            Assert.True(solicitacao.ObterQuantidadeTotalDeDiarias() > LimiteDiariaParticipacaoEventoConselheiro);
            Assert.AreEqual(null, solicitacao.MemoriaCalculoEventoExterno);
            Assert.AreEqual(null, solicitacao.ValorTotalDiariaEventoExterno);
        }

        [Test]
        public void Ao_Gerar_Demonstrativo_De_Despesa_De_Participacao_De_Evento_Para_Conselheiro_Que_Total_De_Diarias_For_Menor_Que_Cinco_Nao_Deve_Gerar_Memoria_De_Calculo()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Conselheiro);
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(12)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(22)
                .ComUnidadeFederativaID((int)EUF.MG)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(2))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddDays(2))
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(Now.AddDays(2).AddHours(8))
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Roteiros.Add(roteiroVolta);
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
            Assert.True(LimiteDiariaParticipacaoEventoConselheiro >= solicitacao.ObterQuantidadeTotalDeDiarias());
            Assert.AreEqual(null,solicitacao.MemoriaCalculoEventoExterno);
            Assert.AreEqual(null, solicitacao.ValorTotalDiariaEventoExterno);
        }

        [Test]
        public void Ao_Gerar_Demonstrativo_De_Despesa_De_Participacao_De_Evento_Para_Beneficiario_Conselheiro_Que_Total_De_Diarias_For_Maior_Que_Cinco_Diarias_Deve_Gerar_Memoria_De_Calculo()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Conselheiro);
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.Roteiros.Clear();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(12)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(22)
                .ComUnidadeFederativaID((int)EUF.MG)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(6))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddDays(6))
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(Now.AddDays(6).AddHours(8))
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Roteiros.Add(roteiroVolta);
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
            Assert.True(solicitacao.ObterQuantidadeTotalDeDiarias() > LimiteDiariaParticipacaoEventoConselheiro);
            Assert.True(!string.IsNullOrEmpty(solicitacao.MemoriaCalculoEventoExterno));
            Assert.True(solicitacao.ValorTotalDiariaEventoExterno.HasValue);
        }
    }
}
