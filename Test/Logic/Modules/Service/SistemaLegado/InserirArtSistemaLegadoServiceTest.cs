namespace Test.Logic.Modules.Service.SistemaLegado
{
    using Builders.SistemaLegado.Art;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Galera;
    using global::Domain.Logic.Entities.Galera;
    using Moq;
    using Newtonsoft.Json;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ArtSistemaLegadoServiceTest
    {
        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_Crea_Deve_Retornar_Quebra_De_Regra()
        {
            _usuarioLogado.GrupoAcessoID = (int)EGrupoAcesso.EXTERNO;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(ArtTelaInserir(), _usuarioLogado);

            _usuarioLogado.GrupoAcessoID = (int)EGrupoAcesso.CREA;
            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Em_Que_O_Número_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var artTela = ArtTelaInserir();
            artTela.NumeroArt = string.Empty;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Em_Que_O_Profissional_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var artTela = ArtTelaInserir();
            artTela.ProfissionalID = 0;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Em_Que_O_Tipo_Do_Registro_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var artTela = ArtTelaInserir();
            artTela.TipoRegistro = 0;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Realizado_Os_Campos_Devem_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var artTela = ArtTelaInserir();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.NumeroArt, art.NumeroArt);
            Assert.AreEqual(artTela.ProfissionalID, art.ProfissionalID);
            Assert.AreEqual(artTela.TituloProfissionalSistema, art.TituloProfissionalSistema);
            Assert.AreEqual(artTela.EmpresaID, art.EmpresaID);
            Assert.AreEqual(artTela.EmailProfissionalSistema, art.EmailProfissionalSistema);
            Assert.AreEqual(artTela.TelefoneProfissionalSistema.RemoveMascara(), art.TelefoneProfissionalSistema);
            Assert.AreEqual(artTela.Sistema, art.Sistema);
            Assert.AreEqual(artTela.NumeroArtVinculada, art.NumeroArtVinculada);
            Assert.AreEqual(artTela.MotivoSituacaoAtual, art.MotivoSituacaoAtual);
            Assert.AreEqual(artTela.ObjetoContrato, art.ObjetoContrato);
            Assert.AreEqual(artTela.Honorario, art.Honorario);
            Assert.AreEqual(artTela.Observacao, art.Observacao);
            Assert.AreEqual(artTela.Contratante, art.Contratante);
            Assert.AreEqual(artTela.CpfCnpjContratante.RemoveMascara(), art.CpfCnpjContratante);
            Assert.AreEqual(artTela.CepContratante.RemoveMascara(), art.CepContratante);
            Assert.AreEqual(artTela.BairroContratante, art.BairroContratante);
            Assert.AreEqual(artTela.EnderecoContratante, art.EnderecoContratante);
            Assert.AreEqual(artTela.TelefoneContratante.RemoveMascara(), art.TelefoneContratante);
            Assert.AreEqual(artTela.NomeProprietario, art.NomeProprietario);
            Assert.AreEqual(artTela.CpfCnpjProprietario.RemoveMascara(), art.CpfCnpjProprietario);
            Assert.AreEqual(artTela.TelefoneProprietario.RemoveMascara(), art.TelefoneProprietario);
            Assert.AreEqual(artTela.BairroObra, art.BairroObra);
            Assert.AreEqual(artTela.CepObra.RemoveMascara(), art.CepObra);
            Assert.AreEqual(artTela.LogradouroObra, art.LogradouroObra);
            Assert.AreEqual(artTela.TelefoneObra.RemoveMascara(), art.TelefoneObra);
            Assert.AreEqual(artTela.AreaTotal, art.AreaTotal);
            Assert.AreEqual(artTela.Atribuicao, art.Atribuicao);
            Assert.AreEqual(artTela.Autarquia, art.Autarquia);
            Assert.AreEqual(artTela.Entidade, art.Entidade);
            Assert.AreEqual(artTela.DataART, art.DataART);
            Assert.AreEqual(artTela.DataBaixa, art.DataBaixa);
            Assert.AreEqual(artTela.DataPagamento, art.DataPagamento);
            Assert.AreEqual(artTela.DataSituacao, art.DataSituacao);
            Assert.AreEqual(artTela.SituacaoAtual, art.SituacaoAtual);
            Assert.AreEqual(artTela.TipoRegistro, art.TipoRegistro);
            Assert.AreEqual(artTela.TipoArt, art.TipoArt);
            Assert.AreEqual(artTela.TipoParticipacao, art.TipoParticipacao);
            Assert.AreEqual(artTela.TipoVinculo, art.TipoVinculo);
            Assert.AreEqual(artTela.ModeloArt, art.ModeloArt);
            Assert.AreEqual(artTela.ValorContrato, art.ValorContrato);
            Assert.AreEqual(artTela.ValorPago, art.ValorPago);
            Assert.AreEqual(artTela.Setor, art.Setor);
            Assert.AreEqual(artTela.CidadeContratante, art.CidadeContratante);
            Assert.AreEqual(artTela.CidadeEnderecoObra, art.CidadeEnderecoObra);
            Assert.True(artTela.Atividades.All(a => art.Atividades.Any(at => at.ToString() == a.ToString())));
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Realizado_O_Número_De_Registro_Visto_Do_Profissional_Na_ART_Deve_Ser_O_Do_Profissional_Informado()
        {
            var profissionalSistema = ProfissionalSistema();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(ArtTelaInserir(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual($"{profissionalSistema.NumeroRegistro ?? profissionalSistema.NumeroVisto}{profissionalSistema.TipoProfissional}", art.NumeroRegistroVistoProfissionalSistema);
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Realizado_O_Número_De_Registro_Da_Empresa_Na_ART_Deve_Ser_O_Da_Empresa_Contratada_Informada()
        {
            var empresaSistema = EmpresaSistema();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(empresaSistema);

            var art = _service.Inserir(ArtTelaInserir(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(empresaSistema.NumeroRegistro, art.NumeroRegistroEmpresaSistema);
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Realizado_A_ART_Deve_Possuir_Log_De_Inserção_Valido()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(ArtTelaInserir(), _usuarioLogado);

            var jsonOriginal = JsonConvert.SerializeObject(art);
            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ArtSistemaLegadoLog.AcaoIncluir, art.Logs.Last().Acao);
            Assert.AreEqual(art.Profissional?.CPF.RemoveMascara(), art.Logs.Last().CpfProfissional);
            Assert.AreEqual(art.NumeroArt, art.Logs.Last().NumeroART);
            Assert.AreEqual(jsonOriginal, art.Logs.Last().JsonOriginal);
            Assert.AreEqual(null, art.Logs.Last().JsonAtualizado);
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Realizado_A_ART_Deve_Possuir_Código_De_Verificação_Gerado()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(ArtTelaInserir(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(art.CodigoVerificacao));
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Realizado_A_ART_Deve_Possuir_Data_De_Cadastro_Valida()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(ArtTelaInserir(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, art.DataCadastro.Date);
        }

        [Test]
        public void Dado_Inserir_Art_Do_Sistema_Legado_Realizado_A_ART_Deve_Possuir_Usuario_De_Cadastro_Do_eCrea_Valido()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema());
            _empresaSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistema());

            var art = _service.Inserir(ArtTelaInserir(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.Nome, art.NomeUsuarioCadastroeCrea);
            Assert.AreEqual(_usuarioLogado.UsuarioID, art.UsuarioCadastroeCrea);
        }

        private ArtSistemaLegado ArtTelaInserir()
        {
            var atividadeTecnica = ArtAtividadeSistemaLegadoBuilder
                .CriarUmaNovaAtividadeTecnica()
                .ComAtividade(10)
                .ComCodigo("A123")
                .ComNivel(10)
                .ComQuantidade(100)
                .ComUnidade(10)
                .Criar();

            return ArtSistemaLegadoBuilder
                .CriarUmaNovaArt()
                .ComNumeroArt("12345678910")
                .ComArtID(100)
                .ComProfissionalID(10)
                .ComTituloProfissionalSistema(10)
                .ComEmpresaID(10)
                .ComTelefoneProfissionalSistema("6799999999")
                .ComEmailProfissionalSistema("teste@gmail.com")
                .ComSistema("S")
                .ComContratante("Contratante")
                .ComCpfCnpjContratante("555.142.973-30")
                .ComTelefoneContratante("6708907897987")
                .ComCepContratante("79072246")
                .ComEnderecoContratante("Endereço Contratante")
                .ComBairroContratante("Bairro Contratante")
                .ComCidadeContratante(1)
                .ComCpfCnpjProprietario("555.142.973-30")
                .ComNomeProprietario("Proprietário")
                .ComTelefoneProprietario("6709878977896786")
                .ComModeloArt(EModeloARTGalera.ART)
                .ComTipoArt(ETipoArtGalera.CARGO_FUNÇÃO)
                .ComSetor(ESetorArtSistemaLegado.Não_Informado)
                .ComAtribuicao(EAtribuicaoArtSistemaLegado.Dentro_das_Atribuiçöes)
                .ComAutarquia(EAutarquiaArtSistemaLegado.Estadual)
                .ComTipoParticipacao(ETipoParticipacaoArtSistemaLegado.CO___AUTOR)
                .ComTipoVinculo(ETipoVinculoArtSistemaLegado.AUTÔNOMO)
                .ComTipoRegistro(ETipoRegistroArtSistemaLegado.COMPLEMENTAÇÃO)
                .ComEntidade(10)
                .ComNumeroArtVinculada("43'5476314732")
                .ComLogradouroObra("Logradouro")
                .ComBairroObra("Bairro Obra")
                .ComCepObra("79072246")
                .ComTelefoneObra("6708990890890")
                .ComCidadeEnderecoObra(1)
                .ComValorPago(100)
                .ComValorContrato(5000)
                .ComHonorario("3798")
                .ComAreaTotal(10)
                .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                .ComDataART(Today)
                .ComDataBaixa(Today)
                .ComDataCadastro(Today)
                .ComDataPagamento(Today)
                .ComDataSituacao(Today)
                .ComMotivoSituacaoAtual("Motivo")
                .ComObservacao("Observação")
                .ComObjetoContrato("Objeto")
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();
        }
    }
}