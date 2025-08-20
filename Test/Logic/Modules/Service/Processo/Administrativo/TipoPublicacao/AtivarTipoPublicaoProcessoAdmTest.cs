namespace Test.Logic.Modules.Service.Processo.Administrativo.TipoPublicacao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AtivarTipoPublicaoProcessoAdmTest : BaseProcessoAdmTipoPublicacaoTest
    {
        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_Ativar_O_Tipo_De_Publicação()
        {
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdministrativo = Service.AtivarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Ativar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = Service.AtivarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Em_Que_O_Usuário_Não_Tenha_Recebido_O_Processo_Não_Deve_Permitir_Ativar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.UsuarioRecebimentoAtualID = null;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = Service.AtivarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_Ativar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.AreaAtualID = UsuarioLogado.PessoaAreas.First().AreaID + 1;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = Service.AtivarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_O_Nível_De_Acesso_Seja_Diferente_De_Externo_Não_Deve_Permitir_Ativar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacao = TipoPublicacaoTela();

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacao, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Associação_De_Tipo_De_Publicação_Que_Não_Esteja_Associada_Ao_Processo_Não_Deve_Permitir_Ativar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacao = TipoPublicacaoTela();
            tipoPublicacao.TipoPublicacaoProcessoAdmID = 10;

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacao, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Associação_De_Tipo_De_Publicação_Que_Não_Esteja_Associada_Ao_Processo_Com_A_Situação_Pendente_Não_Deve_Permitir_Ativar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.TipoPublicacoes.ToList().ForEach(t => t.SituacaoValorID = ESituacaoProcessoAdmTipoPublicacao.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacao = TipoPublicacaoTela();

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacao, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Associação_De_Tipo_De_Publicação_Em_Que_A_Área_De_Cadastro_Não_Seja_A_Área_Atual_Do_Processo_Não_Deve_Permitir_Ativar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.TipoPublicacoes.ToList().ForEach(t => t.AreaCadastroID = processoAdministrativo.AreaAtualID + 10);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacao = TipoPublicacaoTela();

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacao, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Ativação_De_Tipo_De_Publicação_Realizada_O_Campo_Situação_Do_Tipo_De_Publicação_Associada_Deve_Ser_Igual_A_Ativo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(tipoPublicacao.SituacaoValorID, ESituacaoProcessoAdmTipoPublicacao.ATIVO);
        }

        [Test]
        public void Dada_Uma_Ativação_De_Tipo_De_Publicação_Realizada_O_Campo_DataAtualizacao_Do_Tipo_De_Publicação_Associada_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(tipoPublicacao.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Ativação_De_Tipo_De_Publicação_Realizada_O_Campo_DataAtualizacao_Do_Tipo_De_Publicação_Associada_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(tipoPublicacao.DataAtualizacao.HasValue);
            Assert.AreEqual(tipoPublicacao.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Ativação_De_Tipo_De_Publicação_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Tipo_De_Publicação_Associada_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(tipoPublicacao.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Ativação_De_Tipo_De_Publicação_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Tipo_De_Publicação_Associada_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AtivarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(tipoPublicacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(tipoPublicacao.UsuarioAtualizacaoID, UsuarioLogado.UsuarioID);
        }

        private ProcessoAdmTipoPublicacao TipoPublicacaoTela()
        {
            return ProcessoAdmTipoPublicacaoBuilder
                .CriarUmNovoProcessoAdmTipoPublicacao()
                .ComTipoPublicacaoProcessoAdmID(1)
                .ComProcessoAdministrativoID(1)
                .Criar();
        }
        private ProcessoAdministrativo ObterProcessoAdministrativoValido()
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
            var processoAdmTipoPublicacao = ProcessoAdmTipoPublicacaoBuilder
                .CriarUmNovoProcessoAdmTipoPublicacao()
                .ComTipoPublicacaoProcessoAdm(new TipoPublicacaoProcessoAdm { TipoPublicacaoProcessoAdmID = 1, Descricao = "Tipo Publicação" })
                .ComSituacao(ESituacaoProcessoAdmTipoPublicacao.PENDENTE)
                .ComAreaCadastro(areaAtual)
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Externo)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .AdicionarTipoPublicacao(processoAdmTipoPublicacao)
                .Criar();
        }
    }
}