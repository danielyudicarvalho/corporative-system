namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Fiscalizacao;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ApresentarRecursoProcessoAIServiceTest : BaseProcessoAIServiceTest
    {
        public ApresentarRecursoProcessoAIServiceTest()
        {
            ConfigurarMock();
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Apresentar_Recurso()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            var processoAutoInfracao = _service.ApresentarRecurso(1, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Com_Situação_Diferente_De_Apresentar_Recurso_Não_Deve_Permitir_Apresentar_Recurso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Em_Que_O_ProcessoAdm_Esteja_Com_Situação_Diferente_De_Ativo_E_A_Apresentação_De_Recurso_Seja_Interna_Não_Deve_Permitir_Apresentar_Recurso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Em_Que_O_Usuário_Logado_Seja_Profissional_Do_Sistema_E_O_CPF_CNPJ_Informado_Seja_Diferente_Do_CPF_CNPJ_Do_Autuado_No_Processo_De_Auto_De_Infração_Não_Deve_Permitir_Apresentar_Recurso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var usuarioLogado = new UsuarioLogado { UsuarioID = 1, PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA, CPF = "74243246599" };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Em_Que_O_Usuário_Logado_Seja_Empresa_Do_Sistema_E_O_CPF_CNPJ_Informado_Seja_Diferente_Do_CPF_CNPJ_Do_Autuado_No_Processo_De_Auto_De_Infração_Não_Deve_Permitir_Apresentar_Recurso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var usuarioLogado = new UsuarioLogado { UsuarioID = 1, PerfilID = (int)EPerfil.EMPRESA_DO_SISTEMA, CNPJ = "74243246599" };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Em_Que_O_Processo_De_Auto_De_Infração_Não_Possua_Julgamento_Ativo_Não_Deve_Permitir_Apresentar_Recurso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Processo_De_Auto_De_Infração_Deve_Possuir_Recurso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Recursos.Any());
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_DataAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_DataAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAutoInfracao.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Interna_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Externa_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Usuário_Do_Sistema()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, null);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UsuarioAtualizacaoID, 1);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_DefesaRecurso_Do_Último_Recurso_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Recursos.Last().DefesaRecurso != null);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_DataCadastro_Do_Último_Recurso_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.Recursos.Last().DataCadastro.Date, Today);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Interna_Realizada_O_Campo_UsuarioCadastroID_Do_Último_Recurso_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.Recursos.Last().UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Externa_Realizada_O_Campo_UsuarioCadastroID_Do_Último_Recurso_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, null);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.Recursos.Last().UsuarioCadastroID, 1);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_SituaçãoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Recurso_Apresentado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.SituacaoValorID, ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_AcaoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_Recurso_Apresentado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.AcaoValorID, EAcaoProcessoAutoInfracao.Recurso_Apresentado);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_SituaçãoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_Recurso_Apresentado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.SituacaoValorID, ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_DataCadastro_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.DataCadastro.Date, Today);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Interna_Realizada_O_Campo_UsuarioCadastroID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_AO_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Externa_Realizada_O_Campo_UsuarioCadastroID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_AO_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, null);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.UsuarioCadastroID, 1);
        }

        [Test]
        public void Dada_Uma_Apresentação_De_Recurso_Realizada_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Recurso_Apresentado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));

            processoAutoInfracao = _service.ApresentarRecurso(processoAutoInfracao.ProcessoAutoInfracaoID, DefesaRecursoTelaValida(), NomeBanco, EnderecoAplicacao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UltimaAcaoValorID, EAcaoProcessoAutoInfracao.Recurso_Apresentado);
        }

        private void ConfigurarMock()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _defesaRecursoService.Setup(_ => _.ApresentarRecursoProcessoAI(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<DefesaRecurso>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(DefesaRecurso(DefesaRecursoTelaValida()));
        }
        private DefesaRecurso DefesaRecursoTelaValida()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[] { 10 })
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .Criar();
            return DefesaRecursoBuilder
                .CriarUmaNovaDefesaRecurso()
                .ComCpfCnpj(CpfCnpjInteressado)
                .ComNome($"Nome {CpfCnpjInteressado}")
                .ComEmail("email@gmail.com")
                .ComJustificativa("Justificativa")
                .ComTipoRegistro(ETipoResponsavelDefesaFiscalizacao.CRMV)
                .ComNumeroRegistro("123456")
                .ComUFRegistro(EUF.PR)
                .AdicionarAnexo(anexo)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj(CpfCnpjInteressado)
                .ComNome($"Interessado {CpfCnpjInteressado}")
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdmInteressadoID(1)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var proximaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var primeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(proximaInstancia)
                .Criar();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO)
                .Criar();
            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(primeiraInstancia)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComRelatorProcesso(relator)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComAnexo(anexo)
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }
        private DefesaRecurso DefesaRecurso(DefesaRecurso defesaRecursoTela)
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComProtocoloID(1)
                .ComTipo("R")
                .ComTipoProtocolo(ETipoProtocolo.Defesa_Recurso)
                .Criar();
            return DefesaRecursoBuilder
                .CriarUmaNovaDefesaRecurso()
                .AdicionarAnexo(anexo)
                .ComCpfCnpj(defesaRecursoTela.CpfCnpj)
                .ComDataDefesa(Today)
                .ComDefesaRecursoID(1)
                .ComEmail(defesaRecursoTela.Email)
                .ComEmpresaPessoaID(defesaRecursoTela.EmpresaPessoaID ?? 0)
                .ComJustificativa(defesaRecursoTela.Justificativa)
                .ComNome(defesaRecursoTela.Nome)
                .ComNumeroRegistro(defesaRecursoTela.NumeroRegistro)
                .ComProfissionalPessoaID(defesaRecursoTela.ProfissionalPessoaID ?? 0)
                .ComTipoRegistro(defesaRecursoTela.TipoRegistroValorID ?? 0)
                .ComUFRegistro(defesaRecursoTela.UFRegistroID ?? 0)
                .ComProtocolo(protocolo)
                .Criar();
        }
    }
}