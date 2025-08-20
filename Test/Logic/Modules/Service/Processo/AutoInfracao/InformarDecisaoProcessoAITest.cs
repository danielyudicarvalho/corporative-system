namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InformarDecisaoProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 0;
            var usuarioAssinadorID = 0;

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Cujo_Julgamento_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {

            var usuarioAssinadorID = 0;

            var processoAutoInfracaoID = 1;

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(1)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Cujo_Julgamento_Não_Esta_Ativo_Ao_Processo_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var processoAIInstanciaJulgadoraID = 2;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacaoProcessoAIJulgamento.CANCELADO)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Cujo_Assinador_Da_Decisao_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {

            var usuarioAssinadorID = 0;

            var processoAutoInfracaoID = 1;

            var processoAIInstanciaJulgadoraID = 2;

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Cujo_Assinador_Da_Decisao_Não_É_Coordenador_De_Câmara_Ou_Adjunto_Retornar_Quebra_De_Regra()
        {

            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var processoAIInstanciaJulgadoraID = 2;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .Criar();


            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_E_Não_Informar_O_Documento_Anexo_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var processoAIInstanciaJulgadoraID = 2;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_E_Não_For_Possível_Obter_O_Documento_Automático_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var processoAIInstanciaJulgadoraID = 2;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .Criar();

            documentoAutomatico.AdicionarQuebraDeRegra("Documento não encontrado!");

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_E_Não_For_Possível_Anexar_O_Documento_No_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var processoAIInstanciaJulgadoraID = 2;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(processoAIInstanciaJulgadoraID)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .Criar();

            processoAdmAnexoRetorno.AdicionarQuebraDeRegra("Não foi possível anexar o documento!");

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Cuja_A_Situação_E_Diferente_De_Aguardando_Decisao_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Cuja_A_Situação_Do_Processo_Adm_E_Diferente_De_Ativo_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Sem_Informar_O_Numero_Da_Sessao_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Sem_Informar_O_Exercício_Da_Sessao_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(5)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Com_O_Exercício_Da_Sessao_Superior_Ao_Exercício_Vigente_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(5)
                .ComExercicioSessao(Today.AddYears(1).Year)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Sem_Informar_O_Tipo_Da_Sessao_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComExercicioSessao(Today.Year)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(5)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Sem_Informar_Documento_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComExercicioSessao(Today.Year)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(0)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Sem_Informar_Data_Da_Decisao_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComExercicioSessao(Today.Year)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Com_Data_Da_Decisão_Futura_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today.AddDays(1))
                .ComExercicioSessao(Today.Year)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Com_Data_Da_Decisão_Menor_Que_A_Data_Do_Relato_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComDataConclusaoRelator(Today.AddDays(-5))
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today.AddDays(-6))
                .ComExercicioSessao(Today.Year)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Sem_Informar_Situação_Da_Penalidade_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Informando_Situação_Da_Penalidade_Como_Nulidade_E_Não_Informando_Motivo_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;
            var processoAutoInfracaoID = 1;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();
            var usuarioAssinadorBD = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();
            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Nulidade)
                .ComAnexo(anexo)
                .Criar();
            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();
            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Informando_Situação_Da_Penalidade_Como_Nulidade_E_Informando_Motivo_Inativo_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;
            var processoAutoInfracaoID = 1;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();
            var usuarioAssinadorBD = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComDescricao("Motivo")
                .ComSituacao(ESituacao.INATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.NULIDADE)
                .Criar();
            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Nulidade)
                .ComProcessoMotivo(processoMotivo)
                .ComAnexo(anexo)
                .Criar();
            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();
            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Informando_Situação_Da_Penalidade_Como_Nulidade_E_Informando_Motivo_Inválido_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;
            var processoAutoInfracaoID = 1;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();
            var usuarioAssinadorBD = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComDescricao("Motivo")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Nulidade)
                .ComProcessoMotivo(processoMotivo)
                .ComAnexo(anexo)
                .Criar();
            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();
            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Informando_Situação_Da_Penalidade_Como_Arquivamento_E_Não_Informando_Motivo_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;
            var processoAutoInfracaoID = 1;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();
            var usuarioAssinadorBD = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();
            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Arquivamento)
                .ComAnexo(anexo)
                .Criar();
            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();
            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Informando_Situação_Da_Penalidade_Como_Arquivamento_E_Informando_Motivo_Inativo_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;
            var processoAutoInfracaoID = 1;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();
            var usuarioAssinadorBD = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComDescricao("Motivo")
                .ComSituacao(ESituacao.INATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO)
                .Criar();
            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Arquivamento)
                .ComProcessoMotivo(processoMotivo)
                .ComAnexo(anexo)
                .Criar();
            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();
            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Informando_Situação_Da_Penalidade_Como_Arquivamento_E_Informando_Motivo_Inválido_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;
            var processoAutoInfracaoID = 1;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();
            var usuarioAssinadorBD = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComDescricao("Motivo")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Arquivamento)
                .ComProcessoMotivo(processoMotivo)
                .ComAnexo(anexo)
                .Criar();
            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();
            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_E_Não_For_Possível_Solicitar_A_Assinatura_Do_Documento_Retornar_Quebra_De_Regra()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Manter_em_grau_mínimo)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();


            var processoAdmAssinaturaRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .Criar();

            processoAdmAssinaturaRetorno.AdicionarQuebraDeRegra("Não foi possível solicitar a assinatura!");

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                    It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoAdmAssinaturaRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Que_Satisfaça_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var usuarioAssinadorID = 25;

            var processoAutoInfracaoID = 1;

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();

            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();

            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();

            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Manter_em_grau_mínimo)
                .ComAnexo(anexo)
                .Criar();

            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();

            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();

            var processoAdmAssinaturaRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .Criar();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);

            _documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);

            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                    It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoAdmAssinaturaRetorno);

            _documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);

            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Instancia_Julgadora_Diferente_De_Confea_Validar_Se_Os_Campos_Foram_Atualizados_Corretamente()
        {
            var usuarioAssinadorID = 25;
            var processoAutoInfracaoID = 1;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .ComJustificativa("Justificativa")
                .ComProcessoMotivoID(10)
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(area.AreaID)
                .ComCargoID((int)ECargo.COORDENADOR)
                .Criar();
            var usuarioAssinadorBD = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComDescricao("Motivo")
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.NULIDADE)
                .Criar();
            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Nulidade)
                .ComProcessoMotivo(processoMotivo)
                .ComAnexo(anexo)
                .Criar();
            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();
            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();
            var processoAdmAssinaturaRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinadorBD);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAssinaturaRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, usuarioAssinadorID, NomeBanco, _usuarioLogado);
            var decisaoBd = processoAutoInfracao.Julgamentos.Last();
            var historico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(decisaoInstancia.NumeroSessao, decisaoBd.NumeroSessao);
            Assert.AreEqual(decisaoInstancia.TipoSessaoValorID, decisaoBd.TipoSessaoValorID);
            Assert.AreEqual(decisaoInstancia.DataDecisaoInstancia, decisaoBd.DataDecisaoInstancia);
            Assert.AreEqual(documentoProcessoAnexo.ProcessoAdmDocumentoID, decisaoBd.ProcessoAdmDocumentoID);
            Assert.AreEqual(decisaoInstancia.SituacaoPenalidadeValorID, decisaoBd.SituacaoPenalidadeValorID);
            Assert.AreEqual(decisaoInstancia.ProcessoMotivoID, decisaoBd.ProcessoMotivoID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA, processoAutoInfracao.SituacaoValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA, historico.SituacaoValorID);
            Assert.False(processoAutoInfracao.ProcessoMotivoID.HasValue);
            Assert.True(string.IsNullOrEmpty(processoAutoInfracao.Justificativa));
        }

        [Test]
        public void Ao_Informar_Decisao_Da_Instancia_Do_Processo_De_Auto_De_Infração_Instancia_Julgadora_For_Confea_Validar_Se_Os_Campos_Foram_Atualizados_Corretamente()
        {
            var processoAutoInfracaoID = 1;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComProcessoAIJulgamentoID(445)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .ComJustificativa("Teste")
                .ComProcessoMotivoID(15)
                .Criar();
            var anexo = AnexoBuilder.CriarUmNovoAnexo()
                .ComArquivo(new byte[1])
                .ComNomeArquivo("Arquivo teste")
                .Criar();
            var decisaoInstancia = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(5)
                .ComProcessoAIJulgamentoID(445)
                .ComNumeroSessao(12)
                .ComTipoSessao(ETipoSessao.Ordinária)
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Manter_em_grau_mínimo)
                .ComAnexo(anexo)
                .Criar();
            var documentoAutomatico = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(2)
                .Criar();
            var documentoProcessoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDocumentoID(1)
                .ComProcessoAdmDocumentoID(1)
                .Criar();
            var processoAdmAnexoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(documentoProcessoAnexo)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmAnexoRetorno);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomatico);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            var processoAutoInfracao = _service.InformarDecisaoInstancia(processoAutoInfracaoID, decisaoInstancia, 0, NomeBanco, _usuarioLogado);
            var decisaoBd = processoAutoInfracao.Julgamentos.Last();
            var historico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(decisaoInstancia.NumeroSessao, decisaoBd.NumeroSessao);
            Assert.AreEqual(decisaoInstancia.TipoSessaoValorID, decisaoBd.TipoSessaoValorID);
            Assert.AreEqual(decisaoInstancia.DataDecisaoInstancia, decisaoBd.DataDecisaoInstancia);
            Assert.AreEqual(documentoProcessoAnexo.ProcessoAdmDocumentoID, decisaoBd.ProcessoAdmDocumentoID);
            Assert.AreEqual(decisaoInstancia.SituacaoPenalidadeValorID, decisaoBd.SituacaoPenalidadeValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.JULGADO, processoAutoInfracao.SituacaoValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.JULGADO, historico.SituacaoValorID);
            Assert.False(processoAutoInfracao.ProcessoMotivoID.HasValue);
            Assert.True(string.IsNullOrEmpty(processoAutoInfracao.Justificativa));
        }
    }
}