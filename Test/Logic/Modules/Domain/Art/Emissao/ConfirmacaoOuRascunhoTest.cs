namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Art.Cub;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Receituario;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Art.Cub;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Salvar_Rascunho_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.SalvarRascunho(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Rascunho_Em_Que_A_ART_Esteja_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Excluido = true;

            art.SalvarRascunho(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Rascunho_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.SalvarRascunho(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Rascunho_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.SalvarRascunho(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Rascunho_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.ProfissionalID++;

            art.SalvarRascunho(_usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Rascunho_Realizado_De_Cargo_Função_O_Passo_Atual_Deve_Ser_Passo_5________Confirmação_Emissão()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();

            art.SalvarRascunho(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão, (EPassoArtCargoFuncao)art.PassoAtual);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Salvar_Rascunho_Realizado_De_Cargo_Função_O_Maior_Passo_Deve_Ser_Passo_5________Confirmação_Emissão()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();

            art.SalvarRascunho(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão, (EPassoArtCargoFuncao)art.MaiorPasso);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Salvar_Rascunho_Realizado_De_Obra_Serviço_O_Passo_Atual_Deve_Ser_Passo_8________Confirmação_Emissão()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();

            art.SalvarRascunho(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_8________Confirmação_Emissão, (EPassoArtObraServico)art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_8________Confirmação_Emissão.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Salvar_Rascunho_Realizado_De_Obra_Serviço_O_Maior_Passo_Deve_Ser_Passo_8________Confirmação_Emissão()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();

            art.SalvarRascunho(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_8________Confirmação_Emissão, (EPassoArtObraServico)art.MaiorPasso);
            Assert.AreEqual(EPassoArtObraServico.Passo_8________Confirmação_Emissão.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Salvar_Rascunho_Realizado_De_Multipla_Mensal_O_Passo_Atual_Deve_Ser_Passo_6________Confirmação_Emissão()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();

            art.SalvarRascunho(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão, (EPassoArtMultiplaMensal)art.PassoAtual);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Salvar_Rascunho_Realizado_De_Multipla_Mensal_O_Maior_Passo_Deve_Ser_Passo_6________Confirmação_Emissão()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();

            art.SalvarRascunho(_usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão, (EPassoArtMultiplaMensal)art.MaiorPasso);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.ProfissionalID++;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_O_Tipo_Da_ART_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.TipoArtValorID = 0;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_Título_Do_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Titulos.Clear();

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_O_Total_De_Títulos_Da_ART_Não_Corresponda_Aos_Títulos_Validos_Do_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Profissional.Titulos.Remove(art.Profissional.Titulos.Last());

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_Contratante_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Contratantes.Clear();

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_Atividade_Técnica_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.AtividadesTecnicas.Clear();

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Substituição_E_A_ART_Substituída_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(145688)
                .ComSituacao(ESituacaoART.CANCELADA)
                .ComDataConclusao(Today.AddDays(-20))
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Substituição_E_A_ART_Substituída_Possua_Bloco_De_Receita_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            var blocoReceita = BlocoReceitaAgronomicaBuilder
                .CriarUmNovoBlocoReceitaAgronomica()
                .ComSituacao(ESituacaoBlocoReceitaAgronomica.ATIVO)
                .Criar();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(145688)
                .ComSituacao(ESituacaoART.ATIVA)
                .AdicionarBlocoReceitaAgronomica(blocoReceita)
                .ComDataConclusao(Today.AddDays(-20))
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Substituição_E_A_ART_Substituída_Já_Tenha_Sido_Substituída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            var artSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .ComDataConclusao(Today.AddDays(-20))
                .Criar();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(145688)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComDataConclusao(Today.AddDays(-10))
                .Criar();
            art.ArtSubstituida.ArtsSubstitutas.Add(artSubstituida);
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_Número_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.Numero = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_Data_De_Conclusão_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.DataConclusao = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_Data_De_Conclusão_Seja_Invalida_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.DataConclusao = MinValue;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_CPF_Do_Profissional_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.CpfProfissional = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_Nome_Do_Profissional_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.NomeProfissional = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Não_Possua_RNP_Do_Profissional_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.RnpProfissional = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Possua_Entidade_Classe_E_Não_Possua_CNPJ_Da_Entidade_Classe_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.EntidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            art.CnpjEntidadeClasse = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Possua_Entidade_Classe_E_Não_Possua_Razão_Social_Da_Entidade_Classe_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.EntidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            art.RazaoSocialEntidadeClasse = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Possua_Empresa_Contratada_E_Não_Possua_CNPJ_Da_Empresa_Contratada_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            art.CnpjEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Possua_Empresa_Contratada_E_Não_Possua_Razão_Social_Da_Empresa_Contratada_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Possua_Empresa_Contratada_E_A_Mesma_Seja_Órgão_Governamental_E_Não_Tenha_Informado_Se_Concorda_Com_O_Decreto_5296_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            art.Decreto5296 = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Possua_Empresa_Contratada_E_A_Mesma_Seja_Órgão_Governamental_E_Tenha_Informado_Que_Não_Concorda_Com_O_Decreto_5296_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            art.Decreto5296 = false;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        private Art ArtValidaParaConfirmarEmissao()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Titulos = art.Profissional.TitulosValidos.Select(titulo => TituloProfissionalArtBuilder
                .CriarUmNovoTituloProfissionalArt()
                .ComProfissionalTitulo(titulo)
                .ComArt(art)
                .Criar()).ToList();
            var endereco = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(10)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArt(art)
                .ComCpfCnpjContratante("46697157550")
                .ComNomeContratante("Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_FÍSICA)
                .ComContratanteArtID(10)
                .ComEndereco(endereco)
                .Criar();
            art.Contratantes.Add(contratante);
            var grupoArtPai = GrupoArtBuilder
                .CriarUmNovoGrupoArt()
                .ComGrupoArtID(1055)
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComDescricao("Grupo ART Pai")
                .ComNumeroDecisao("1234567")
                .ComSituacao(ESituacaoGrupoArt.ATIVO)
                .Criar();
            var grupoArt = GrupoArtBuilder
                .CriarUmNovoGrupoArt()
                .ComGrupoArtID(105)
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComDescricao("Grupo ART")
                .ComNumeroDecisao("123456")
                .ComSituacao(ESituacaoGrupoArt.ATIVO)
                .ComGrupoArtPai(grupoArtPai)
                .Criar();
            var tipoObraServicoArt = TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(10)
                .ComDescricao("Tipo Obra/Serviço ART")
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComGrupoArt(grupoArt)
                .ComSituacao(ESituacaoTipoObraServicoArt.ATIVO)
                .ComCodigoCONFEA("1")
                .ComCONFEAID(10)
                .Criar();
            var atividadeArt = AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(10)
                .ComDescricao("Atividade ART")
                .ComGrupoAtividadeArtID(EGrupoAtividadeArt.Atividade_01)
                .ComCodigoCONFEA(1)
                .Criar();
            var unidadeMedidaAtividadeArt = UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComDescricao("Unidade Medida Atividade ART")
                .ComUnidadeAtividadeArtID(1055)
                .ComCodigoCONFEA(1)
                .Criar();
            var nivelOperacaoART = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComDescricao("Nível")
                .ComNivelOperacaoArtID(159)
                .ComCodigoCONFEA(1)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(1)
                .ComArt(art)
                .ComAtividadeArt(atividadeArt)
                .ComTipoObraServicoArt(tipoObraServicoArt)
                .ComUnidadeMedidaAtividadeArt(unidadeMedidaAtividadeArt)
                .ComNivelOperacaoArt(nivelOperacaoART)
                .ComQuantidade(100)
                .Criar();
            art.AtividadesTecnicas.Add(atividadeTecnica);
            return art;
        }
        private ReferenciaCalculoCub ReferenciaCalculoCub()
        {
            return ReferenciaCalculoCubBuilder
                .CriarUmaNovaReferenciaCalculoCubBuilder()
                .ComAreaReferencia(1)
                .ComCustoUnitarioBasico(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComValorMinimoContrato(1)
                .Criar();
        }
    }
}