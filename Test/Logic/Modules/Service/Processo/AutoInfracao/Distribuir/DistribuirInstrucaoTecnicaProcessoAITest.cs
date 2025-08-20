namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Distribuir
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class DistribuirInstrucaoTecnicaProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 0;
            var processoAIJulgamentoID = 0;
            var analistaTecnicoPessoaID = 1;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_Nao_For_Possivel_Receber_Processo_ADM_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();
            processoBD.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;

            var processoRecebimentoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            processoRecebimentoRetorno.AdicionarQuebraDeRegra("Não foi possível receber o processo ADM!");
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoRecebimentoRetorno);

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_Nao_Nao_Possuir_Julgamento_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();

            processoBD.Julgamentos.First().SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_O_Mesmo_Estiver_Bloqueado_Para_Outro_Usuario_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();

            processoBD.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID + 1;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_Nao_Informar_O_Analista_Tecnico_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_A_Situacao_For_Gerado_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();

            processoBD.SituacaoValorID = ESituacaoProcessoAutoInfracao.GERADO;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_O_Analista_Nao_Estiver_Na_Area_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();

            processoBD.ProcessoAdministrativo.AreaAtual.PessoasAreas.Clear();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_O_Analista_Nao_Tiver_Autorizacao_Para_Parecer_Tecnico_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var analista = AnalistaTecnicoBD();

            analista.AutorizacoesAnalistaTecnicos.First().DataFinal = DateTime.Today;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoBD());
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(analista);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_O_Processo_ADM_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();
            processoBD.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_E_O_Processo_E_A_Area_Da_Instancia_Julgadora_Nao_For_O_Mesmo_Do_Processo_ADM_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();
            processoBD.Julgamentos.First().ProcessoAIInstanciaJulgadora.AreaID = EArea.PLENÁRIO.ToInt32();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoBD());
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            _atribuirProcessoAdministrativoService
                .Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar);

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_Que_Esteja_Bloqueado_Para_O_Usuario_Ao_Final_Da_Distribuicao_O_Bloqueio_Deve_Ser_Removido()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();
            processoBD.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            _atribuirProcessoAdministrativoService
                .Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar);

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(null, processoAutoInfracao.UsuarioBloqueioDistribuicaoID);
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_A_Situacao_Do_Processo_Ao_Final_Deve_Ser_AGUARDANDO_INSTRUÇÃO()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();
            processoBD.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            _atribuirProcessoAdministrativoService
                .Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar);

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO, processoAutoInfracao.SituacaoValorID);
            Assert.AreEqual(analistaTecnicoPessoaID, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID);
        
        }


        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_Mesmo_E_O_Mesmo_Possuir_O_Campo_Analista_Tecnico_Preenchido___O_Historioco_Deve_Ser_Do_Novo_Analista()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();
            processoBD.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID;
            processoBD.ProcessoAIJulgamentoValido.InstrucaoTecnica = ProcessoAIJulgamentoInstrucaoTecnicaBuilder.CriarUmaNovaInstrucaoTecnica().ComSituacao(ESituacaoProcessoAIJulgamentoInstrucaoTecnica.PENDENTE)
                .ComAnalistaTecnicoPessoaID(66).Criar();

            processoBD.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator().ComRelatorPessoaID(77).Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            _atribuirProcessoAdministrativoService
                .Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar);

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(analistaTecnicoPessoaID, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID);
            Assert.AreEqual(analistaTecnicoPessoaID, processoAutoInfracao.Historicos.Last().RelatorPessoaID);
        }


        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infracao_Para_Instrucao_Tecnica_O_Historico_Deve_Ser_Preenchido()
        {
            var processoAutoInfracaoID = 1;
            var processoAIJulgamentoID = 1;
            var analistaTecnicoPessoaID = 5;

            var processoBD = ProcessoAutoInfracaoBD();
            processoBD.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar());

            _atribuirProcessoAdministrativoService
                .Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar);

            var processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracaoID, processoAIJulgamentoID, analistaTecnicoPessoaID, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO, processoAutoInfracao.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Distribuído, processoAutoInfracao.Historicos.Last().AcaoValorID);
            Assert.AreEqual(analistaTecnicoPessoaID, processoAutoInfracao.Historicos.Last().RelatorPessoaID);
        }

        [Test]
        public void Dado_Distribuir_Para_Instrução_Técnica_Realizado_Os_Campos_AnalistaRelatorDiligenciaImpedimentoPessoaID_E_TipoDiligenciaImpedimentoValorID_Do_Processo_Não_Devem_Estar_Preenchidos()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoBD();
            processoAutoInfracao.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID;
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(AnalistaTecnicoBD());
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);

            processoAutoInfracao = _service.DistribuirInstrucaoTecnica(processoAutoInfracao.ProcessoAutoInfracaoID, processoAutoInfracao.ProcessoAIJulgamentoValidoID ?? 0, 5, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.AnalistaRelatorDiligenciaImpedimentoPessoaID.HasValue);
            Assert.False(processoAutoInfracao.TipoDiligenciaImpedimentoValorID.HasValue);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoBD()
        {
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(AreaBuilder
                    .CriarUmaNovaArea()
                    .ComDescricao("Area")
                    .ComAreaID(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA.ToInt32())
                    .Criar())
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            processoAdm.AreaAtual.PessoasAreas = AnalistaTecnicoBD().PessoasAreas;
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComAreaID(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA.ToInt32())
                .ComProcessoAIInstanciaJulgadoraID(9)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO)
                .AdicionarJulgamento(processoJulgamento)
                .ComTipoDiligenciaImpedimento(ETipoDiligenciaImpedimentoProcessoAutoInfracao.Instrução_Técnica)
                .ComAnalistaRelatorDiligenciaImpedimentoPessoaID(_usuarioLogado.PessoaID)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();

            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;

            return processoAutoInfracaoBD;
        }
        private ProfissionalSistema AnalistaTecnicoBD()
        {
            var analista = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(5)
                .ComNome("Analísta Tesste")
                .AdicionarAutorizacaoAnalistaTecnico(ProfissionalSistemaAnalistaTecnicoBuilder
                    .CriarUmaNovaProfissionalSistemaAnalistaTecnicoBuilder()
                    .ComDataInicio(DateTime.Today)
                    .ComTipoAutorizacaoValorID(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI)
                    .Criar())
                .Criar();

            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(5)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA.ToInt32())
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComDataInicio(DateTime.Today)
                .ComPessoa(analista)
                .Criar();
            analista.PessoasAreas = new List<PessoaArea> { pessoaArea };
            analista.Usuarios = new List<Usuario> { usuarioRelator };

            return analista;
        }
    }
}