namespace Test.Logic.Modules.Service.Processo.Administrativo.Postagem
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.Postagem;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.Postagem;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ProcessoAdmPostagemInformarDevolucaoARRecebidoTest : BaseProcessoAdmPostagemServiceTest
    {
        private const string NomeBancoArquivo = "bdArqTeste";

        public ProcessoAdmPostagemInformarDevolucaoARRecebidoTest()
        {
            ConfigurarMock();
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_O_Processo_Adm_Postagem_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdmPostagem = _service.InformarDevolucaoARRecebido(0, ReceberTeste(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Realizada_A_Data_E_Usuário_De_Devolução_Deve_Estar_Preenchidos()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.DataDevolucao = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarDevolucaoARRecebido(postagem.ProcessoAdmPostagemID, receber, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.UltimoControlePostagem.DataDevolucao.HasValue);
            Assert.True(processoAdmPostagem.UltimoControlePostagem.UsuarioDevolucaoID.HasValue);
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Realizada_A_Situação_De_Postagem_Do_Processo_Adm_Postagem_Deve_Ser_Devolvido_Após_Entrega()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.DataDevolucao = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarDevolucaoARRecebido(postagem.ProcessoAdmPostagemID, receber, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA, processoAdmPostagem.SituacaoPostagemValorID);
        }

        private void ConfigurarMock()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Arquivo.pdf")
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(anexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComProcessoAdmDocumentoID(10)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(processoAdmDocumento)
                .Criar();
            var motivoDevolucao = MotivoDevolucaoARBuilder
                .CriarUmNovoMotivoDevolucaoAR()
                .ComMotivoDevolucaoARID(EMotivoDevolucaoAR.Devolvido_após_recebimento_do_AR)
                .Criar();

            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivoDevolucao);
        }
        private Documento Documento()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(20)
                .ComDescricao("Documento")
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_Administrativo)
                .Criar();
        }
        private ReceberAR ReceberTeste()
        {
            return new ReceberAR
            {
                ControlePostagemID = 2,
                Anexo = new Anexo
                {
                    Arquivo = new byte[5],
                    NomeArquivo = "Ar.pdf"
                },
                DataRecebimento = Today
            };
        }
        private ProcessoAdmPostagem ProcessoAdmPostagemValido()
        {
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(Now.AddDays(-1))
                .ComDataRecebimento(Now.AddDays(-1))
                .ComUsuarioCadastroID(5)
                .ComCep("79037100")
                .ComBairro("Bairro")
                .ComNome("Nome")
                .ComNumero("150")
                .ComMunicipioID(150)
                .ComLogradouro("Logradouro")
                .ComNumeroAR("JT158504897BR")
                .ComBairro("Bairro")
                .ComUsuarioCadastroID(15)
                .ComComplemento("Complemento")
                .ComDataPostagem(Today.AddDays(-10))
                .Criar();
            var pessoa = Pessoa();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(159)
                .ComPessoa(pessoa)
                .ComNome(pessoa.Nome)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            processoAdministrativo.Interessados.Add(interessado);
            return ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComAreaCadastro(area)
                .ComUltimoControlePostagem(controle)
                .ComPessoa(pessoa)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.RECEBIDO_AR)
                .Criar();
        }
        private Pessoa Pessoa()
        {
            return PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("76686842630")
                .ComNome("Interessado")
                .ComPessoaID(105)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
        }
    }
}