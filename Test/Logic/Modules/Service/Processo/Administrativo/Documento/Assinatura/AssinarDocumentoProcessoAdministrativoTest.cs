namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento.Assinatura
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;

    [TestFixture]
    public class AssinarDocumentoProcessoAdministrativoTest : BaseDocumentoProcessoAdministrativoTest
    {
        private const string NomeBanco = "bdTeste";
        private List<ProcessoAdmControleAssinatura> listaControleDeAssinaturas = new List<ProcessoAdmControleAssinatura>();

        [Test]
        public void Informar_Uma_Lista_Vazia_De_Controle_De_Assinatura_Ao_Assinar_Documento_Retornar_Quebra_De_Regra()
        {

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Informar_Um_Usuario_Logado_Nulo_Ao_Assinar_Documento_Retornar_Quebra_De_Regra()
        {
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .Criar();

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);
            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, null, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Informar_Um_Usuario_Logado_Não_Cadastrado_Ao_Assinar_Documento_Retornar_Quebra_De_Regra()
        {
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .Criar();

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);
            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Informar_Uma_Assinatura_Cujo_O_Tipo_E_Certificado_Digital_E_Não_Informar_A_Anexo_Ao_Assinar_Documento_Retornar_Quebra_De_Regra()
        {
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Informar_Uma_Assinatura_Cujo_O_Tipo_E_Certificado_GovBr_E_Não_Informar_A_Anexo_Ao_Assinar_Documento_Retornar_Quebra_De_Regra()
        {
            
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_GOVBR)
                .Criar();

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Assinar_Documento_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(new Anexo())
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Assinar_Documento_Do_Processo_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.INTERROMPIDO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();


            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(new Anexo())
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Cujo_O_Documento_Não_Pertence_Ao_Processo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(new Anexo())
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Assinar_Documento_Cujo_Processo_Restrito_Que_O_Usuario_Logado_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComAnexo(new Anexo())
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Assinar_Documento_Que_Não_Esta_Ativo_No_Processo_Restrito_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacao(ESituacaoProcessoAdmDocumento.EXCLUÍDO)
                .ComAnexo(new Anexo())
                .Criar();

            var nivelAcesso = ProcessoAdmNivelAcessoBuilder.CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(99)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativoID(processoID)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Assinar_Documento_Que_Não_Possui_Solicitacao_De_Assinatura_Ativa_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .Criar();

            var nivelAcesso = ProcessoAdmNivelAcessoBuilder.CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(99)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativoID(processoID)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Informando_Um_Usuario_Diferente_Da_Solicitacao_De_Assinatura_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(1)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)

                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Informando_Um_Usuario_Que_Seu_Nome_Não_Esta_Preenchido_No_Cadastro_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Informando_Um_Usuario_Que_E_Funcionario_Do_Crea_E_Não_Informou_O_Cargo_Para_Assinar_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .ComCargoDeFiscal()
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Informando_Um_Usuario_Que_E_Funcionario_Do_Crea_E_Informou_Um_Cargo_Que_Não_Ocupa_Mais_Para_Assinar_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .ComCargoDeFiscal()
                .Criar();


            var cargo = new Cargo
            {
                SituacaoValorID = ESituacaoCargo.ATIVO,
                Nome = ECargo.ADVOGADO.Descricao(),
                CargoID = (int)ECargo.ADVOGADO
            };

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(cargo);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, (int)ECargo.ADVOGADO, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Por_Login_Senha_E_Não_Informar_A_Senha_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .ComSenhaMd5("123456")
                .ComCargoDeFiscal()
                .Criar();


            var cargo = new Cargo
            {
                SituacaoValorID = ESituacaoCargo.ATIVO,
                Nome = ECargo.AGENTE_FISCAL.Descricao(),
                CargoID = (int)ECargo.AGENTE_FISCAL
            };

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(cargo);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, (int)ECargo.AGENTE_FISCAL, null, NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Por_Login_Senha_E_Informar_A_Senha_Diferente_Da_Senha_Atual_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .ComSenhaMd5("123456")
                .ComCargoDeFiscal()
                .Criar();


            var cargo = new Cargo
            {
                SituacaoValorID = ESituacaoCargo.ATIVO,
                Nome = ECargo.AGENTE_FISCAL.Descricao(),
                CargoID = (int)ECargo.AGENTE_FISCAL
            };

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(cargo);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, (int)ECargo.AGENTE_FISCAL, "63241458", NomeBanco);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Por_Login_Senha_E_Passou_Pelas_Regras_De_Negócio_Retornar_Sucesso()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .ComSenhaMd5("123456")
                .ComCargoDeFiscal()
                .Criar();


            var cargo = new Cargo
            {
                SituacaoValorID = ESituacaoCargo.ATIVO,
                Nome = ECargo.AGENTE_FISCAL.Descricao(),
                CargoID = (int)ECargo.AGENTE_FISCAL
            };

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(cargo);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, (int)ECargo.AGENTE_FISCAL, "123456", NomeBanco);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Assinar_Documento_Informando_Um_Usuario_Que_E_Funcionario_E_Passou_Pelas_Regras_De_Negócio_Retornar_Sucesso()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .ComCargoDeFiscal()
                .Criar();


            var cargo = new Cargo
            {
                SituacaoValorID = ESituacaoCargo.ATIVO,
                Nome = ECargo.AGENTE_FISCAL.Descricao(),
                CargoID = (int)ECargo.AGENTE_FISCAL
            };

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(cargo);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, (int)ECargo.AGENTE_FISCAL, null, NomeBanco);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Assinar_Documento_Informando_Um_Usuario_Que_Não_E_Funcionario_E_Passou_Pelas_Regras_De_Negócio_Retornar_Sucesso()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));


            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Assinar_Documento_Informando_Um_Usuario_Que_E_Funcionario_E_Solicitada_Assinatura_Certificado_GovBr_E_Passou_Pelas_Regras_De_Negócio_Retornar_Sucesso()
        {
            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Doc Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .ComCargoDeFiscal()
                .Criar();

            var cargo = new Cargo
            {
                SituacaoValorID = ESituacaoCargo.ATIVO,
                Nome = ECargo.AGENTE_FISCAL.Descricao(),
                CargoID = (int)ECargo.AGENTE_FISCAL
            };

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_GOVBR)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(cargo);

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, (int)ECargo.AGENTE_FISCAL, null, NomeBanco);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Assinar_Documento_Informando_Um_Usuario_Que_Não_É_Funcionario_E_Solicitada_Assinatura_Certificado_GovBr_E_Passou_Pelas_Regras_De_Negócio_Retornar_Sucesso()
        {
            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Area Teste")
                .Criar();

            var solicitacaoAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(5)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(UsuarioLogado.UsuarioID)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(5)
                .ComTitulo("Documento Teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .AdicionarControleAssinatura(solicitacaoAssinatura)
                .Criar();

            solicitacaoAssinatura.Documento = documento;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documento)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuário Teste")
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_GOVBR)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            controleAssinatura.Documento = documento;

            listaControleDeAssinaturas.Clear();
            listaControleDeAssinaturas.Add(controleAssinatura);

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            CargoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = Service.AssinarDocumento(listaControleDeAssinaturas, UsuarioLogado, null, null, NomeBanco);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }
    }
}