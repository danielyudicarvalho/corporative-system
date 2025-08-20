namespace Test.Logic.Modules.Service.Receituario.Externa
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Receituario.Credenciamento;
    using Builders.Receituario.Externa;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Receituario.Externa;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ReceberReceitaAgroExternaServiceTest : BaseReceitaAgroExternaServiceTest
    {
        private const string chaveAcesso = "chaveAcesso";
        private const string url = "url";

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Credenciado_Não_Esteja_Ativo_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            var usuarioCredenciado = UsuarioWbsCredenciado();
            usuarioCredenciado.Credenciados.ToList().ForEach(c => c.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(usuarioCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Credenciado_não_está_ativo));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Profissional_Não_Pertença_Ao_Credenciado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            var usuarioCredenciado = UsuarioWbsCredenciado();
            usuarioCredenciado.Credenciados.ToList().ForEach(c => c.Profissionais.Clear());
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(usuarioCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Profissional_Do_Credenciado_Não_Esteja_Ativo_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            var usuarioCredenciado = UsuarioWbsCredenciado();
            usuarioCredenciado.Credenciados.ToList().ForEach(c => c.Profissionais.ToList().ForEach(p => p.SituacaoValorID = ESituacaoReceitaAgroCredenciamentoProfissional.CANCELADO));
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(usuarioCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Cpf_Do_Profissional_Do_Credenciado_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.CpfProfissional = string.Empty;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.CPF_do_Profissional_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Cpf_Do_Profissional_Do_Credenciado_Esteja_Inválido_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.CpfProfissional = "99999999999";
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.CPF_do_Profissional_inválido));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Nome_Do_Profissional_Do_Credenciado_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.NomeProfissional = string.Empty;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Nome_do_Profissional_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Nome_Do_Profissional_Do_Credenciado_Tenha_Sido_Informado_Com_Mais_De_200_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.NomeProfissional = "Nomeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee";
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Nome_do_Profissional_aceita_no_máximo_200_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Número_Da_Receita_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.NumeroReceita = string.Empty;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Número_da_Receita_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Número_Da_Receita_Tenha_Sido_Informado_Com_Mais_De_20_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.NumeroReceita = "NumeroReceitaNumeroRe";
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Número_da_Receita_aceita_no_máximo_20_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Data_Da_Emissão_Da_Receita_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.DataEmissao = MinValue;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Data_de_Emissão_da_Receita_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Local_De_Descarte_Da_Emabalagem_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.LocalDescarteEmbalagemID = 0;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Local_de_Descarte_da_Embalagem_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Cultura_Da_IAGRO_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.CulturaIDIAGRO = 0;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Cultura_da_IAGRO_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_CpfCnpj_Do_Produtor_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.CpfCnpjProdutor = string.Empty;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.CPF__CNPJ_do_Produtor_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_CpfCnpj_Do_Produtor_Esteja_Inválido_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.CpfCnpjProdutor = "99999999999";
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.CPF__CNPJ_do_Produtor_inválido));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Nome_Do_Produtor_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.NomeProdutor = string.Empty;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Nome_do_Produtor_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Nome_Do_Produtor_Tenha_Sido_Informado_Com_Mais_De_156_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.NomeProdutor = "Nomeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee";
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Nome_do_Produtor_aceita_no_máximo_156_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Localização_Da_Propriedade_Rural_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.LocalizacaoPropriedadeRural = string.Empty;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Localização_da_Propriedade_Rural_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Localização_Da_Propriedade_Rural_Tenha_Sido_Informado_Com_Mais_De_156_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.LocalizacaoPropriedadeRural = "Localizaçãooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooo";
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Localização_da_Propriedade_Rural_aceita_no_máximo_156_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Código_IBGE_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.CodigoIBGE = 0;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Código_do_IBGE_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Nome_Da_Propriedade_Rural_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.NomePropriedade = string.Empty;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Nome_da_Propriedade_Rural_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Nome_Da_Propriedade_Rural_Tenha_Sido_Informado_Com_Mais_De_96_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.NomePropriedade = "Nomeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee";
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Nome_da_Propriedade_Rural_aceita_no_máximo_96_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Inscrição_Estadual_Tenha_Sido_Informado_Com_Mais_De_9_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.InscricaoEstadual = "1234567899";
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Inscrição_Estadual_aceita_no_máximo_9_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Chave_Da_Receita_Já_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            var receitaAgroExterna = service.Inserir(chaveAcesso, url, ReceitaAgroExternaValida());

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Número_da_Receita_Agronômica_já_existe_na_base_de_dados));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_As_Recomendações_Não_Tenha_Sido_Informadas_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.Clear();
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExterna.Recomendação_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Diagnóstico_IAGRO_Da_Recomendação_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.DiagnosticoIDIAGRO = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Diagnóstico_IAGRO_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Nome_Popular_Diagnóstico_Da_Recomendação_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.NomePopularDiagnostico = string.Empty);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Nome_Popular_Diagnóstico_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Nome_Popular_Diagnóstico_Da_Recomendação_Tenha_Sido_Informado_Com_Mais_De_100_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.NomePopularDiagnostico = "NomePopularDiagnosticoNomePopularDiagnosticoNomePopularDiagnosticoNomePopularDiagnosticoNomePopularDi");
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Nome_Popular_Diagnóstico_aceita_no_máximo_100_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Produto_IAGRO_Da_Recomendação_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.ProdutoIDIAGRO = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Produto_IAGRO_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Área_Tratar_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.AreaTratar = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Área_Tratar_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Dose_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.Dose = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Dose_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Unidade_De_Medida_Da_Dose_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.UnidadeMedidaDoseID = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Unidade_de_Medida_da_Dose_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Intervalo_De_Segurança_Da_Recomendação_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.IntervaloSeguranca = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Intervalo_de_Segurança_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Quantidade_Total_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.QuantidadeTotal = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Quantidade_Total_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Unidade_De_Medida_Da_Quantidade_Total_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.UnidadeMedidaTotalID = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Unidade_de_Medida_da_Quantidade_Total_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Volume_De_Calda_Da_Recomendação_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.VolumeCalda = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Volume_de_Calda_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Unidade_De_Medida_Do_Volume_De_Calda_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.UnidadeMedidaVolumeCaldaID = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);
            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Unidade_de_Medida_do_Volume_de_Calda_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Modalidade_IAGRO_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.ModalidadeIDIAGRO = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Modalidade_IAGRO_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_O_Número_De_Aplicação_Da_Recomendação_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.NumeroAplicacao = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Número_Aplicação_não_informado));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Época_Da_Aplicação_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.EpocaAplicacao = string.Empty);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Época_Aplicação_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Época_Da_Aplicação_Da_Recomendação_Tenha_Sido_Informada_Com_Mais_De_100_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.EpocaAplicacao = "EpocaAplicacaoEpocaAplicacaoEpocaAplicacaoEpocaAplicacaoEpocaAplicacaoEpocaAplicacaoEpocaAplicacaoEpo");
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Época_Aplicação_aceita_no_máximo_100_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Observação_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.Observacao = string.Empty);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Observação_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Observação_Da_Recomendação_Tenha_Sido_Informada_Com_Mais_De_200_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.Observacao = "ObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoObservacaoO");
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Observação_aceita_no_máximo_200_caracteres));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Classe_Agronômica_IAGRO_Da_Recomendação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.ClasseAgronomicaIDIAGRO = 0);
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Classe_Agronômica_IAGRO_não_informada));
        }

        [Test]
        public void Dada_Uma_Receita_Em_Que_A_Instruções_Aplicação_Aérea_Da_Recomendação_Tenha_Sido_Informada_Com_Mais_De_256_Caracteres_Não_Deve_Permitir_Inserir_A_Receita_Agronômica()
        {
            var receitaAgroExterna = ReceitaAgroExternaValida();
            receitaAgroExterna.Recomendacoes.ToList().ForEach(r => r.InstrucoesAplicacaoAerea = "InstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicacaoAereaInstrucoesAplicac");
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            receitaAgroExterna = service.Inserir(chaveAcesso, url, receitaAgroExterna);

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.ObterMensagens().Any(m => m.CodigoMensagem == (int)EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Instruções_Aplicação_Aérea_aceita_no_máximo_256_caracteres));
        }

        [Test]
        public void Dada_Uma_Inserção_Não_Realizada_O_CodigoMensagem_Deve_Ser_Não_foi_Possível_Realizar_A_Operação()
        {
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(false);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var receitaAgroExterna = service.Inserir(chaveAcesso, url, ReceitaAgroExternaValida());

            Assert.False(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.AreEqual(EMensagemValidacao.Não_foi_possível_realizar_a_operação, (EMensagemValidacao)receitaAgroExterna.CodigoMensagem);
        }

        [Test]
        public void Dada_Uma_Inserção_Realizada_O_Campo_SituaçãoValorID_Da_Receita_Agronômica_Externa_Deve_Ser_Aguardando_Processamento()
        {
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var receitaAgroExterna = service.Inserir(chaveAcesso, url, ReceitaAgroExternaValida());

            Assert.True(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO, receitaAgroExterna.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Inserção_Realizada_O_Campo_ReceitaAgroCredenciamentoProfissionalID_Da_Receita_Agronômica_Externa_Deve_Ser_O_ID_Do_Profissional_Credenciado()
        {
            var usuarioWbs = UsuarioWbsCredenciado();
            var receitaAgroCredenciamentoProfissionalID = usuarioWbs.ObterCredenciadoAtivo().ProfissionaisAtivos.First().ReceitaAgroCredenciamentoProfissionalID;
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var receitaAgroExterna = service.Inserir(chaveAcesso, url, ReceitaAgroExternaValida());

            Assert.True(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.AreEqual(receitaAgroCredenciamentoProfissionalID, receitaAgroExterna.ReceitaAgroCredenciamentoProfissionalID);
        }

        [Test]
        public void Dada_Uma_Inserção_Realizada_O_Campo_DataCadastro_Da_Receita_Agronômica_Externa_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var receitaAgroExterna = service.Inserir(chaveAcesso, url, ReceitaAgroExternaValida());

            Assert.True(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, receitaAgroExterna.DataCadastro.Date);
        }

        [Test]
        public void Dada_Uma_Inserção_Realizada_A_Receita_Agronômica_Externa_Deve_Possuir_Histórico_De_Situação_Aguardando_Processamento()
        {
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var receitaAgroExterna = service.Inserir(chaveAcesso, url, ReceitaAgroExternaValida());

            Assert.True(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.SituacoesReceita.Any(s => s.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO));
        }

        [Test]
        public void Dada_Uma_Inserção_Realizada_A_Receita_Agronômica_Externa_Deve_Possuir_Recomendações()
        {
            usuarioWbsService.Setup(_ => _.ValidarChaveAcessoEUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioWbsCredenciado);
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var receitaAgroExterna = service.Inserir(chaveAcesso, url, ReceitaAgroExternaValida());

            Assert.True(receitaAgroExterna.EhValido, receitaAgroExterna.ObterMensagensPorExtenso());
            Assert.True(receitaAgroExterna.Recomendacoes.Any());
        }

        private ReceitaAgroExterna ReceitaAgroExternaValida()
        {
            var profissionalSistemaCredenciado = UsuarioWbsCredenciado().ObterCredenciadoAtivo().ProfissionaisAtivos.First();

            var recomendacao = ReceitaAgroExternaRecomendacaoTecnicaBuilder
                .CriarUmaNovaReceitaAgroExternaRecomendacaoTecnica()
                .ComAreaTratar(10)
                .ComClasseAgronomicaIDIAGRO(10)
                .ComDiagnosticoIDIAGRO(10)
                .ComDose(10)
                .ComEpocaAplicacao("Época Aplicação")
                .ComIntervaloSeguranca(1)
                .ComModalidadeIDIAGRO(10)
                .ComNomePopularDiagnostico("Nome Popular Diagnóstico")
                .ComNumeroAplicacao(1)
                .ComObservacao("Observação")
                .ComProdutoIDIAGRO(10)
                .ComUnidadeMedidaDoseID(20)
                .ComQuantidadeTotal(10)
                .ComUnidadeMedidaTotalID(20)
                .ComVolumeCalda(10)
                .ComUnidadeMedidaVolumeCaldaID(20)
                .Criar();
            return ReceitaAgroExternaBuilder
                .CriarUmaNovaReceitaAgroExterna()
                .ComCodigoIBGE(10)
                .ComCpfCnpjProdutor("43664267000196")
                .ComNomeProdutor("Nome Produtor")
                .ComNomePropriedade("Nome Propriedade")
                .ComLocalizacaoPropriedadeRural("Localização Propriedade Rural")
                .ComInscricaoEstadual("123456789")
                .ComCulturaIDIAGRO(10)
                .ComDataEmissao(Today)
                .ComLocalDescarteEmbalagemID(10)
                .ComNomeProfissional(profissionalSistemaCredenciado.ProfissionalSistema.Nome)
                .ComCpfProfissional(profissionalSistemaCredenciado.ProfissionalSistema.Cpf)
                .ComNumeroReceita($"{Today.Year}123456789")
                .AdicionarRecomendacao(recomendacao)
                .Criar();
        }
        private UsuarioWbs UsuarioWbsCredenciado()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComNome("Pessoa")
                .ComCpfCnpj("42125645211")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var urlWbs = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl(url)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var prifissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .ComNome("Profissional Sistema")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComCpf("50184915902")
                .Criar();
            var proffiosnal = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO)
                .ComReceitaAgroCredenciamentoProfissionalID(10)
                .ComProfissionalSistema(prifissionalSistema)
                .Criar();
            var credenciado = ReceitaAgroCredenciamentoBuilder
                .CriarUmaNovaReceitaAgroCredenciamento()
                .ComReceitaAgroCredenciamentoID(10)
                .ComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO)
                .AdicionarProfissional(proffiosnal)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioWbsID(10)
                .ComPessoa(pessoa)
                .AdicionarUrl(urlWbs)
                .AdicionarCredenciado(credenciado)
                .Criar();
            credenciado.UsuarioWbs = usuarioWbs;
            return usuarioWbs;
        }
    }
}