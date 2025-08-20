namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento.Ciencia
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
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

    public class ExcluirCienciaDocumentoProcessoAdministrativoServiceTest : BaseDocumentoProcessoAdministrativoTest
    {
        private readonly ICienciaDocumentoProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdmDocumentoCienciaRepository> _processoAdmDocumentoCienciaRepository;

        public ExcluirCienciaDocumentoProcessoAdministrativoServiceTest()
        {
            var areaRepository = new Mock<IAreaRepository>();
            _processoAdmDocumentoCienciaRepository = new Mock<IProcessoAdmDocumentoCienciaRepository>();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdmDocumentoCiencia>())).Returns(true);

            _service = new CienciaDocumentoProcessoAdministrativoService(_processoAdmDocumentoCienciaRepository.Object, ProcessoRepository.Object, UsuarioRepository.Object, Email.Object, ProcessoAdmDocumentoRepository.Object, areaRepository.Object, NotificacaoService.Object, MensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdmDocumentoCiencia = _service.ExcluirCiencia(1, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Em_Que_O_ProcessoAdmDocumento_Esteja_Com_A_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.SituacaoValorID = ESituacaoProcessoAdmDocumento.EXCLUÍDO;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Que_Esteja_Excluída_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.SituacaoValorID = ESituacaoProcessoAdmDocumentoCiencia.EXCLUÍDO;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Em_Que_O_Usuário_Já_Tenha_Dado_Ciência_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.DataVisto = Today;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Em_Que_A_Área_Atual_Do_Processo_Não_Seja_A_Área_De_Cadastro_Da_Solicitação_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.AreaCadastroID = processoAdmDocumentoCiencia.AreaCadastroID + 10;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Em_Que_O_ProcessoAdministrativo_Esteja_Com_A_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Em_Que_O_ProcessoAdministrativo_Seja_Restrito_E_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.NivelAcessos = new List<ProcessoAdmNivelAcesso>();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Em_Que_O_ProcessoAdministrativo_Seja_Restrito_E_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Como_Ativo_Não_Deve_Permitir_Excluir_A_Ciência()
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

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Em_Que_O_ProcessoAdministrativo_Não_Tenha_Sido_Recebido_O_Processo_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.UsuarioRecebimentoAtualID = null;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_De_Ciência_Em_Que_A_Área_Atual_Do_ProcessoAdministrativo_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_Excluir_A_Ciência()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.AreaAtualID = UsuarioLogado.PessoaAreas.First().AreaID + 1;
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.False(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Exlusão_De_Solicitação_De_Ciência_Realizada_De_Um_ProcessoAdmDocumento_Que_Tenha_Outras_Solicitações_Ativas_Sem_Ciência_De_Usuário_A_DataVisto_Do_ProcessoAdmDocumento_Não_Deve_Estar_Preenchida()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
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
            var processoAdmDocumentoCienciaNova = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .ComUsuarioNotificado(usuario)
                .ComAreaNotificada(areaAtual)
                .ComProcessoAdmDocumento(processoAdmDocumentoCiencia.ProcessoAdmDocumento)
                .ComProcessoAdmDocumentoCienciaID(50)
                .ComAreaCadastro(areaAtual)
                .Criar();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Ciencias.Add(processoAdmDocumentoCienciaNova);
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCienciaNova.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.False(processoAdmDocumentoCiencia.ProcessoAdmDocumento.DataVisto.HasValue);
        }

        [Test]
        public void Dada_Uma_Exlusão_De_Solicitação_De_Ciência_Realizada_De_Um_ProcessoAdmDocumento_Que_Não_Tenha_Outras_Solicitações_Ativas_Sem_Ciência_De_Usuário_A_DataVisto_Do_ProcessoAdmDocumento_Deve_Estar_Preenchida()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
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
            var processoAdmDocumentoCienciaComVisto = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .ComUsuarioNotificado(usuario)
                .ComAreaNotificada(areaAtual)
                .ComProcessoAdmDocumento(processoAdmDocumentoCiencia.ProcessoAdmDocumento)
                .ComProcessoAdmDocumentoCienciaID(50)
                .ComAreaCadastro(areaAtual)
                .ComDataVisto(Today)
                .Criar();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Ciencias.Add(processoAdmDocumentoCienciaComVisto);
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.ProcessoAdmDocumento.DataVisto.HasValue);
        }

        [Test]
        public void Dada_Uma_Exlusão_De_Solicitação_De_Ciência_Realizada_De_Um_ProcessoAdmDocumento_Que_Não_Tenha_Outras_Solicitações_Ativas_Sem_Ciência_De_Usuário_A_DataVisto_Do_ProcessoAdmDocumento_Deve_Corresponder_A_Data_Mais_Antiga()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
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
            var processoAdmDocumentoCienciaComVisto = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .ComUsuarioNotificado(usuario)
                .ComAreaNotificada(areaAtual)
                .ComProcessoAdmDocumento(processoAdmDocumentoCiencia.ProcessoAdmDocumento)
                .ComProcessoAdmDocumentoCienciaID(50)
                .ComAreaCadastro(areaAtual)
                .ComDataVisto(Today)
                .Criar();
            var processoAdmDocumentoCienciaComVistoAntigo = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .ComUsuarioNotificado(usuario)
                .ComAreaNotificada(areaAtual)
                .ComProcessoAdmDocumento(processoAdmDocumentoCiencia.ProcessoAdmDocumento)
                .ComProcessoAdmDocumentoCienciaID(60)
                .ComAreaCadastro(areaAtual)
                .ComDataVisto(Today.AddDays(10))
                .Criar();
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Ciencias.Add(processoAdmDocumentoCienciaComVisto);
            processoAdmDocumentoCiencia.ProcessoAdmDocumento.Ciencias.Add(processoAdmDocumentoCienciaComVistoAntigo);
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.ProcessoAdmDocumento.DataVisto.HasValue);
            Assert.AreEqual(processoAdmDocumentoCiencia.ProcessoAdmDocumento.DataVisto, processoAdmDocumentoCiencia.ProcessoAdmDocumento.CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).OrderBy(x => x.DataVisto).Last().DataVisto);
        }

        [Test]
        public void Dada_Uma_Exlusão_De_Solicitação_De_Ciência_Realizada_O_Campo_SituaçãoValorID_Deve_Estar_Igual_A_Excluída()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdmDocumentoCiencia.SituacaoValorID, ESituacaoProcessoAdmDocumentoCiencia.EXCLUÍDO);
        }

        [Test]
        public void Dada_Uma_Exlusão_De_Solicitação_De_Ciência_Realizada_O_Campo_DataAtualizacao_Deve_Estar_Preenchido()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Exlusão_De_Solicitação_De_Ciência_Realizada_O_Campo_DataAtualizacao_Deve_Coresponder_Ao_Dia_De_Hoje()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAdmDocumentoCiencia.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Exlusão_De_Solicitação_De_Ciência_Realizada_O_Campo_UsuarioAtualizacao_Deve_Estar_Preenchidos()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Exlusão_De_Solicitação_De_Ciência_Realizada_O_Campo_UsuarioAtualizacao_Deve_Coresponder_Ao_Usuario_Logado()
        {
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaValida();
            _processoAdmDocumentoCienciaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumentoCiencia);

            processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCiencia.ProcessoAdmDocumentoID, UsuarioLogado);

            Assert.True(processoAdmDocumentoCiencia.EhValido, processoAdmDocumentoCiencia.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumentoCiencia.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(processoAdmDocumentoCiencia.UsuarioAtualizacaoID, UsuarioLogado.UsuarioID);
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
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmDocumentoCiencia = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .ComUsuarioNotificado(usuario)
                .ComAreaNotificada(areaAtual)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAdmDocumentoCienciaID(1)
                .ComAreaCadastro(areaAtual)
                .Criar();
            processoAdmDocumento.Ciencias.Add(processoAdmDocumentoCiencia);

            return processoAdmDocumentoCiencia;
        }
    }
}