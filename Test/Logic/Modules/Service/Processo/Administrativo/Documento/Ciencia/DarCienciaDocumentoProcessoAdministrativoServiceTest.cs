namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento.Ciencia
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class CienciaDocumentoProcessoAdministrativoServiceTest : BaseDocumentoProcessoAdministrativoTest
    {
        private readonly ICienciaDocumentoProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdmDocumentoCienciaRepository> _processoAdmDocumentoCienciaRepository;
        private const string Senha = "123456";

        public CienciaDocumentoProcessoAdministrativoServiceTest()
        {
            var processoAdmDocumentoRepository = new Mock<IProcessoAdmDocumentoRepository>();
            _processoAdmDocumentoCienciaRepository = new Mock<IProcessoAdmDocumentoCienciaRepository>();
            var areaRepository = new Mock<IAreaRepository>();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdmDocumentoCiencia>())).Returns(true);

            _service = new CienciaDocumentoProcessoAdministrativoService(_processoAdmDocumentoCienciaRepository.Object, ProcessoRepository.Object, UsuarioRepository.Object, Email.Object, processoAdmDocumentoRepository.Object, areaRepository.Object, NotificacaoService.Object, MensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Dar_Ciência()
        {
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            var processoAdmDocumentoCiencia = _service.DarCiencia(new ProcessoAdmDocumentoCiencia(), Senha, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Dar_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.SituacaoValorID = ESituacaoProcessoAdmDocumentoCiencia.EXCLUÍDO;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Que_Não_Informou_O_Usuário_Logado_Não_Deve_Permitir_Dar_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, string.Empty, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Que_Não_Informou_A_Senha_Do_Usuário_Não_Deve_Permitir_Dar_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, string.Empty, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Que_Informou_A_Senha_Do_Usuário_Incorreta_Não_Deve_Permitir_Dar_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, "1234567", UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Em_Que_O_ProcessoAdmDocumento_Esteja_Com_A_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Dar_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.SituacaoValorID = ESituacaoProcessoAdmDocumento.EXCLUÍDO;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Em_Que_O_ProcessoAdministrativo_Esteja_Com_A_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Dar_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Em_Que_O_ProcessoAdministrativo_Seja_Restrito_E_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_Dar_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.NivelAcessos = new List<ProcessoAdmNivelAcesso>();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Em_Que_O_ProcessoAdministrativo_Seja_Restrito_E_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Como_Ativo_Não_Deve_Permitir_Dar_Ciência()
        {
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.CANCELADO)
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.NivelAcessos.Add(nivelAcesso);
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Que_Já_Tenha_Sido_Realizada_Anteriormente_Não_Deve_Permitir_Dar_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.DataVisto = Now;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ciência_Realizada_A_Data_Do_Visto_Deve_Estar_Preenchida()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.DataVisto.HasValue);
        }

        [Test]
        public void Dada_Uma_Ciência_Realizada_A_Data_Do_Visto_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.DataVisto.HasValue);
            Assert.AreEqual(processoAdmDocumentoCiencia.DataVisto.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Ciência_Realizada_O_Usuário_Do_Visto_Deve_Estar_Preenchido()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.UsuarioVistoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Ciência_Realizada_O_Usuário_Do_Visto_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.UsuarioVistoID.HasValue);
            Assert.AreEqual(processoAdmDocumentoCiencia.UsuarioVistoID, UsuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Ciência_Realizada_De_Um_Documento_Que_Ainda_Necessite_De_Outras_Ciências_A_Data_Do_Visto_Do_Documento_Não_Deve_Possuir_Valor()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID + 10)
                .Criar();
            var processoAdmDocumentoCienciaNova = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .ComUsuarioNotificado(usuario)
                .Criar();
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Ciencias.Add(processoAdmDocumentoCienciaNova);
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.False(processoAdmDocumentoCiencia.ProcessoAdmDocumento.DataVisto.HasValue);
        }

        [Test]
        public void Dada_Uma_Ciência_Realizada_De_Um_Documento_Que_Não_Necessite_De_Outras_Ciências_A_Data_Do_Visto_Do_Documento_Deve_Estar_Preenchida()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.ProcessoAdmDocumento.DataVisto.HasValue);
        }

        [Test]
        public void Dada_Uma_Ciência_Realizada_De_Um_Documento_Que_Não_Necessite_De_Outras_Ciências_A_Data_Do_Visto_Do_Documento_Deve_Ser_A_Maior_Data_De_Visto_Das_Ciências()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterUsuarioCiencia());

            processoAdmDocumentoCiencia = _service.DarCiencia(processoAdmDocumentoCiencia, Senha, UsuarioLogado);
            var maiorData = processoAdmDocumentoCiencia.ProcessoAdmDocumento.CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).OrderBy(c => c.DataVisto).Last().DataVisto;

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.ProcessoAdmDocumento.DataVisto.HasValue);
            Assert.AreEqual(processoAdmDocumentoCiencia.ProcessoAdmDocumento.DataVisto.Value.Date, maiorData.Value.Date);
        }

        private ProcessoAdmDocumentoCiencia ProcessoAdmDocumentoCienciaValida()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .ComAreaCadastro(areaAtual)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .AdicionarDocumento(documento)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .ComUsuarioNotificado(usuario)
                .ComAreaNotificada(areaAtual)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .Criar();
            processoAdmDocumento.Ciencias.Add(processoAdmDocumentoCiencia);

            return processoAdmDocumentoCiencia;
        }
        private Usuario ObterUsuarioCiencia()
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSenhaMd5(Senha)
                .Criar();
        }
    }
}