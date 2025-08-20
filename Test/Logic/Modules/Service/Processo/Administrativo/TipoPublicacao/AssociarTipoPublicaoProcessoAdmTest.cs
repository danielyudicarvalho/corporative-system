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
    public class AssociarTipoPublicaoProcessoAdmTest : BaseProcessoAdmTipoPublicacaoTest
    {
        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);

            var processoAdministrativo = Service.AssociarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);

            processoAdministrativo = Service.AssociarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Em_Que_O_Usuário_Não_Tenha_Recebido_O_Processo_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.UsuarioRecebimentoAtualID = null;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);

            processoAdministrativo = Service.AssociarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.AreaAtualID = UsuarioLogado.PessoaAreas.First().AreaID + 1;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);

            processoAdministrativo = Service.AssociarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_O_Nível_De_Acesso_Seja_Diferente_De_Externo_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);

            processoAdministrativo = Service.AssociarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Tipo_De_Publicação_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            processoAdministrativo = Service.AssociarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Tipo_De_Publicação_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.CANCELADO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);

            processoAdministrativo = Service.AssociarTipoPublicacao(TipoPublicacaoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Tipo_De_Publicação_Que_Já_Tenha_Sido_Associada_Ao_Processo_E_Que_Esteja_Ativa_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            var tipoPublicacaoTela = TipoPublicacaoTela();
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            var tipoPublicacaoAtiva = ProcessoAdmTipoPublicacaoBuilder
                .CriarUmNovoProcessoAdmTipoPublicacao()
                .ComTipoPublicacaoProcessoAdmID(tipoPublicacaoTela.TipoPublicacaoProcessoAdmID)
                .ComSituacao(ESituacaoProcessoAdmTipoPublicacao.ATIVO)
                .Criar();
            processoAdministrativo.TipoPublicacoes.Add(tipoPublicacaoAtiva);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);

            processoAdministrativo = Service.AssociarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Tipo_De_Publicação_Que_Já_Tenha_Sido_Associada_Ao_Processo_E_Que_Esteja_Pendente_Não_Deve_Permitir_Associar_O_Tipo_De_Publicação()
        {
            var tipoPublicacaoTela = TipoPublicacaoTela();
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            var tipoPublicacaoPendente = ProcessoAdmTipoPublicacaoBuilder
                .CriarUmNovoProcessoAdmTipoPublicacao()
                .ComTipoPublicacaoProcessoAdmID(tipoPublicacaoTela.TipoPublicacaoProcessoAdmID)
                .ComSituacao(ESituacaoProcessoAdmTipoPublicacao.PENDENTE)
                .Criar();
            processoAdministrativo.TipoPublicacoes.Add(tipoPublicacaoPendente);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);

            processoAdministrativo = Service.AssociarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Associação_De_Tipo_De_Publicação_Realizada_O_Campo_Situação_Do_Tipo_De_Publicação_Associada_Deve_Ser_Igual_A_Pendente()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AssociarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(tipoPublicacao.SituacaoValorID, ESituacaoProcessoAdmTipoPublicacao.PENDENTE);
        }

        [Test]
        public void Dada_Uma_Associação_De_Tipo_De_Publicação_Realizada_O_Campo_DataCadastro_Do_Tipo_De_Publicação_Associada_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AssociarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(tipoPublicacao.DataCadastro.Date, Today);
        }

        [Test]
        public void Dada_Uma_Associação_De_Tipo_De_Publicação_Realizada_O_Campo_UsuarioCadastroID_Do_Tipo_De_Publicação_Associada_Deve_Corresponder_Ao_Usuario_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AssociarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(tipoPublicacao.UsuarioCadastroID, UsuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Associação_De_Tipo_De_Publicação_Realizada_O_Campo_AreaCadastroID_Do_Tipo_De_Publicação_Associada_Deve_Corresponder_A_Área_Atual_Do_ProcessoAdministrativo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var tipoPublicacaoProcessoAdm = TipoPublicacaoProcessoAdmBuilder
                .CriarUmNovoTipoPublicacaoProcessoAdm()
                .ComDescricao("Tipo Publicação")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            TipoPublicacaoProcessoAdmRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tipoPublicacaoProcessoAdm);
            var tipoPublicacaoTela = TipoPublicacaoTela();

            processoAdministrativo = Service.AssociarTipoPublicacao(tipoPublicacaoTela, UsuarioLogado);
            var tipoPublicacao = processoAdministrativo.TipoPublicacoes.Last(t => t.TipoPublicacaoProcessoAdmID == tipoPublicacaoTela.TipoPublicacaoProcessoAdmID);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(tipoPublicacao.AreaCadastroID, processoAdministrativo.AreaAtualID);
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
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Externo)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .Criar();
        }
    }
}