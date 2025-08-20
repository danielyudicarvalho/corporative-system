namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_A_ART_Esteja_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Excluido = true;

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.ProfissionalID++;

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_A_ART_Seja_De_Cargo_Função_Com_Contratante_Sendo_Orgão_Governamental_E_Não_Concordar_Com_O_Decreto_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            var declaracoesEntidadeClasseLeiTela = DeclaracoesEntidadeClasseLeiTela();
            declaracoesEntidadeClasseLeiTela.Decreto5296 = false;
            var pessoaJuridicaContratante = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .Criar();

            art.InformarDeclaracoesEntidadeClasseLei(declaracoesEntidadeClasseLeiTela, pessoaJuridicaContratante, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_A_ART_Seja_De_Cargo_Função_Com_O_Tipo_Do_Vínculo_Seja_Empregado_Público_E_Não_Concordar_Com_O_Decreto_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            var declaracoesEntidadeClasseLeiTela = DeclaracoesEntidadeClasseLeiTela();
            declaracoesEntidadeClasseLeiTela.Decreto5296 = false;
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(10)
                .ComArt(art)
                .Criar();
            contratante.VinculoContratual = VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComTipoVinculo(ETipoVinculo.EMPREGADO_PÚBLICO)
                .Criar();
            art.Contratantes.Add(contratante);

            art.InformarDeclaracoesEntidadeClasseLei(declaracoesEntidadeClasseLeiTela, null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Em_Que_A_ART_Seja_De_Cargo_Função_Com_O_Tipo_Do_Vínculo_Seja_Servidor_Público_E_Não_Concordar_Com_O_Decreto_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            var declaracoesEntidadeClasseLeiTela = DeclaracoesEntidadeClasseLeiTela();
            declaracoesEntidadeClasseLeiTela.Decreto5296 = false;
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(10)
                .ComArt(art)
                .Criar();
            contratante.VinculoContratual = VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComTipoVinculo(ETipoVinculo.SERVIDOR_PÚBLICO)
                .Criar();
            art.Contratantes.Add(contratante);

            art.InformarDeclaracoesEntidadeClasseLei(declaracoesEntidadeClasseLeiTela, null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissao();
            var declaracoesEntidadeClasseLeiTela = DeclaracoesEntidadeClasseLeiTela();

            art.InformarDeclaracoesEntidadeClasseLei(declaracoesEntidadeClasseLeiTela, null, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(declaracoesEntidadeClasseLeiTela.EntidadeClasseID, art.EntidadeClasseID);
            Assert.AreEqual(declaracoesEntidadeClasseLeiTela.Observacao, art.Observacao);
            Assert.AreEqual(declaracoesEntidadeClasseLeiTela.Decreto5296, art.Decreto5296);
            Assert.AreEqual(declaracoesEntidadeClasseLeiTela.Lei9307, art.Lei9307);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_As_Informações_Da_Entidade_Classe_Devem_Ser_Copiadas_Para_A_ART()
        {
            var art = ArtValidaParaContinuarEmissao();
            var declaracoesEntidadeClasseLeiTela = DeclaracoesEntidadeClasseLeiTela();

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(declaracoesEntidadeClasseLeiTela.EntidadeClasse.CpfCnpj, art.CnpjEntidadeClasse);
            Assert.AreEqual(declaracoesEntidadeClasseLeiTela.EntidadeClasse.Nome, art.NomeEntidadeClasse);
            Assert.AreEqual(declaracoesEntidadeClasseLeiTela.EntidadeClasse.RazaoSocial, art.RazaoSocialEntidadeClasse);
        }

        [Test]
        public void Dado_Informar_Declarações_Entidade_Classe_Lei_Realizado_Em_Que_Nenhuma_Entidade_Classe_Seja_Informada_As_Informações_Da_Entidade_Classe_Devem_Ser_Nulas()
        {
            var art = ArtValidaParaContinuarEmissao();
            var declaracoesEntidadeClasseLeiTela = DeclaracoesEntidadeClasseLeiTela();
            declaracoesEntidadeClasseLeiTela.EntidadeClasse = null;
            declaracoesEntidadeClasseLeiTela.EntidadeClasseID = null;

            art.InformarDeclaracoesEntidadeClasseLei(declaracoesEntidadeClasseLeiTela, null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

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

            art.InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiTela(), null, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private Art DeclaracoesEntidadeClasseLeiTela()
        {
            var entidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComPessoaID(10)
                .ComNome("Nome Entidade Classe")
                .ComRazaoSocial("Razão Social Entidade Classe")
                .ComCnpj("05438154000183")
                .Criar();
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComEntidadeClasse(entidadeClasse)
                .ComObservacao("Observação")
                .ComDecreto5296()
                .ComLei9307()
                .Criar();
        }
    }
}