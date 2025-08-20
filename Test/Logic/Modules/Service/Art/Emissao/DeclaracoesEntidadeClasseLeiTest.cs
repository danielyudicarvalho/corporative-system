namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Cadastro;
    using Moq;
    using NUnit.Framework;

    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_A_ART_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = DeclaracoesEntidadeClasseLeiTela();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.EntidadeClasseID, art.EntidadeClasseID);
            Assert.AreEqual(artTela.Observacao, art.Observacao);
            Assert.AreEqual(artTela.Decreto5296, art.Decreto5296);
            Assert.AreEqual(artTela.Lei9307, art.Lei9307);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_As_Informações_Da_Entidade_Classe_Devem_Ser_Copiadas_Para_A_ART()
        {
            var art = ArtValidaParaContinuarEmissao();
            var entidadeClasse = EntidadeClasse();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(entidadeClasse);

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(entidadeClasse.CpfCnpj, art.CnpjEntidadeClasse);
            Assert.AreEqual(entidadeClasse.Nome, art.NomeEntidadeClasse);
            Assert.AreEqual(entidadeClasse.RazaoSocial, art.RazaoSocialEntidadeClasse);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_Em_Que_Nenhuma_Entidade_Classe_Seja_Informada_As_Informações_Da_Entidade_Classe_Devem_Ser_Nulas()
        {
            var art = ArtValidaParaContinuarEmissao();
            var declaracoesEntidadeClasseLeiTela = DeclaracoesEntidadeClasseLeiTela();
            declaracoesEntidadeClasseLeiTela.EntidadeClasseID = null;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            art = service.InformarDeclaracoesEntidadeClasseLei(declaracoesEntidadeClasseLeiTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.CnpjEntidadeClasse);
            Assert.AreEqual(null, art.NomeEntidadeClasse);
            Assert.AreEqual(null, art.RazaoSocialEntidadeClasse);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Cargo_Função_O_Passo_Atual_Deve_Ser_Passo_4_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_4________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04, (EPassoArtCargoFuncao)art.PassoAtual);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_4________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Cargo_Função_O_Maior_Passo_Deve_Ser_Passo_4_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_4________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04, (EPassoArtCargoFuncao)art.MaiorPasso);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_4________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Cargo_Função_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_4_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.MaiorPasso = (int)EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão;
            art.MaiorPassoDescricao = EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Multipla_Mensal_O_Passo_Atual_Deve_Ser_Passo_5_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04, (EPassoArtMultiplaMensal)art.PassoAtual);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Multipla_Mensal_O_Maior_Passo_Deve_Ser_Passo_5_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04, (EPassoArtMultiplaMensal)art.MaiorPasso);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Multipla_Mensal_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_5_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.MaiorPasso = (int)EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão;
            art.MaiorPassoDescricao = EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Obra_Serviço_O_Passo_Atual_Deve_Ser_Passo_6_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_6________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04, (EPassoArtObraServico)art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_6________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Obra_Serviço_O_Maior_Passo_Deve_Ser_Passo_6_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_6________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04, (EPassoArtObraServico)art.MaiorPasso);
            Assert.AreEqual(EPassoArtObraServico.Passo_6________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_De_Obra_Serviço_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_6_Observação_Entidade_Classe_Declaração_Lei_9307_96_E_Decreto_5296_04_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.MaiorPasso = (int)EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA;
            art.MaiorPassoDescricao = EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            _entidadeClasseRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            art = service.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private Art DeclaracoesEntidadeClasseLeiTela()
        {
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComEntidadeClasseID(EntidadeClasse().PessoaID)
                .ComObservacao("Observação")
                .ComDecreto5296()
                .ComLei9307()
                .Criar();
        }
        private EntidadeClasse EntidadeClasse()
        {
            return EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComPessoaID(10)
                .ComNome("Nome Entidade Classe")
                .ComRazaoSocial("Razão Social Entidade Classe")
                .ComCnpj("05438154000183")
                .Criar();
        }
    }
}