namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Em_Que_A_Solicitação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            var solicitacao = _service.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Demonstrativo_De_Despesa_Ativo()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DisponibilidadesOrcamentariasAtivas.Any());
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Demonstrativo_De_Despesa_Valido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DisponibilidadesOrcamentariasAtivas.Any(x => x.SolicitacaoAnexo.TipoAssinaturaValorID == disponibilidadeOrcamentariaTela.SolicitacaoAnexo.TipoAssinaturaValorID
                 && x.SolicitacaoAnexo.UsuarioDeveAssinarID == disponibilidadeOrcamentariaTela.SolicitacaoAnexo.UsuarioDeveAssinarID
                 && x.SolicitacaoAnexo.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária
                 && x.SolicitacaoAnexo.Ordem == DiariaSolicitacaoDisponibilidadeOrcamentaria.OrdemAnexo
                 && x.SolicitacaoAnexo.SumarioAnexo != null
                 && x.PossuiDisponibilidade == disponibilidadeOrcamentariaTela.PossuiDisponibilidade
                 && x.DiariaMotivoRejeicaoID == disponibilidadeOrcamentariaTela.DiariaMotivoRejeicaoID
                 && x.Observacao == disponibilidadeOrcamentariaTela.Observacao));
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_Em_Que_A_Data_De_Início_Da_Permanência_Seja_Menor_Que_10_Dias_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Bloqueada()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(9);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.BLOQUEADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_Em_Que_O_Meio_De_Transporte_Seja_Aéreo_E_A_Data_De_Início_Do_Voo_Seja_Menor_Que_15_Dias_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Bloqueada()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().MeioTransporteValorID = EMeioTransporte.Aéreo;
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(14);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.BLOQUEADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_Em_Que_Tenha_Sido_Rejeitada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Bloqueada()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();
            disponibilidadeOrcamentariaTela.PossuiDisponibilidade = false;
            disponibilidadeOrcamentariaTela.DiariaMotivoRejeicaoID = 1;
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(1)
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_disponibilidade_orçamentária)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            solicitacao = _service.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.BLOQUEADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Enviar_Disponibilidade_Orçamentária_Que_Ficar_Com_A_Situação_Bloqueada_Bloqueada_Deve_Possuir_Motivo_Preenchido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();
            disponibilidadeOrcamentariaTela.PossuiDisponibilidade = false;
            disponibilidadeOrcamentariaTela.DiariaMotivoRejeicaoID = 1;
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(1)
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_disponibilidade_orçamentária)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            solicitacao = _service.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.BLOQUEADA, solicitacao.SituacaoValorID);
            Assert.True(solicitacao.DiariaMotivoBloqueioID.HasValue);
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Autorização()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());

            solicitacao = _service.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(x => x.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && x.SituacaoValorID == solicitacao.SituacaoValorID));
        }

        private DiariaSolicitacaoDisponibilidadeOrcamentaria DisponibilidadeOrcamentariaTela()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Anexo.pdf")
                .ComSumarioAnexo(new SumarioAnexo {SumarioAnexoID = 15})
                .Criar();
            var sumarioAnexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSumarioAnexoID(15)
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária)
                .ComOrdem(2)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioDeveAssinarID(_usuarioLogado.UsuarioID)
                .ComAnexo(anexo)
                .Criar();
            return DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder
                .CriarUmaNovaDiariaSolicitacaoDisponibilidadeOrcamentaria()
                .ComSolicitacaoAnexo(sumarioAnexo)
                .ComObservacao("Observação")
                .PossuindoDisponibilidade()
                .Criar();
        }
        private Usuario UsuarioAssinatura()
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome(_usuarioLogado.Nome)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .AdicionarPessoaArea(_usuarioLogado.PessoaAreas.First())
                .Criar();
        }
        private DiariaSolicitacao DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var usuarioCadastro = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            var dataInicioPermanencia = Now.AddDays(20);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(dataInicioPermanencia)
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicioPermanencia.AddDays(2))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA)
                .ComPessoaFisica(pessoaFisica)
                .ComProtocolo(protocolo)
                .AdicionarRoteiro(roteiroIda)
                .ComUsuarioCadastro(usuarioCadastro)
                .ComDataConclusao(Today)
                .Criar();
        }
    }
}