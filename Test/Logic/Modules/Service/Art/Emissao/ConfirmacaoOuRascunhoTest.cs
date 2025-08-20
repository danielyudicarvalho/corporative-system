namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Builders.Art;
    using Builders.Art.Cub;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Art.Cub;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using Test.Logic.Builders.Administracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using System.Collections.Generic;
    using static System.DateTime;

    public partial class EmissaoArtTest
    {
        private const string _numeroARTGeracao = "1345322135655";

        [Test]
        public void Dado_Confirmar_Emissão_Em_Que_A_ART_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var art = service.ConfirmarEmissao(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Em_Que_Não_Seja_Possível_Gerar_A_Numeração_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>()));
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_A_ART_Deve_Possuir_Número_Gerado()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(art.Numero));
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_A_ART_Deve_Possuir_Faixa_De_Contrato_Preenchida()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.FaixaContrato.HasValue);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_A_ART_Deve_Possuir_Faixa_De_Critério_De_Cobrança_Preenchido()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.FaixaCriterioCobrancaID.HasValue);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_A_ART_Deve_Possuir_Faixa_De_Pagamento_Preenchida()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art = ArtValidaParaConfirmarEmissaoComTituloFinanceiro(art, true);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.FaixaPagamento.HasValue);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_O_Título_Financeiro_Não_Possua_Saldo_A_Situação_Da_ART_Deve_Ser_Ativa()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.ATIVA, art.SituacaoValorID);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_O_Título_Financeiro_Possua_Saldo_A_Situação_Da_ART_Deve_Ser_Concluída()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art = ArtValidaParaConfirmarEmissaoComTituloFinanceiro(art, true);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.CONCLUÍDA, art.SituacaoValorID);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_Aposteriore_A_Situação_Da_ART_Deve_Ser_Concluída()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.DataCadastro = Now.AddDays(-1);
            art.EhAposteriori = true;
            art.Contratantes.First().ObraServicoArt.PrevisaoTermino = art.DataCadastro.AddDays(-1);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.CONCLUÍDA, art.SituacaoValorID);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_Substituição_Do_Sistema_Legado_A_Situação_Da_ART_Deve_Ser_Aguardando_Aprovação()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.NumeroArtSubstituida = "1315985655";
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.AGUARDANDO_APROVAÇÃO, art.SituacaoValorID);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_De_Cargo_Função_O_Passo_Atual_Deve_Ser_Passo_5________Confirmação_Emissão()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão, (EPassoArtCargoFuncao)art.PassoAtual);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_De_Cargo_Função_O_Maior_Passo_Deve_Ser_Passo_5________Confirmação_Emissão()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão, (EPassoArtCargoFuncao)art.MaiorPasso);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_De_Obra_Serviço_O_Passo_Atual_Deve_Ser_Passo_8________Confirmação_Emissão()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_8________Confirmação_Emissão, (EPassoArtObraServico)art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_8________Confirmação_Emissão.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_De_Obra_Serviço_O_Maior_Passo_Deve_Ser_Passo_8________Confirmação_Emissão()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_8________Confirmação_Emissão, (EPassoArtObraServico)art.MaiorPasso);
            Assert.AreEqual(EPassoArtObraServico.Passo_8________Confirmação_Emissão.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_De_Multipla_Mensal_O_Passo_Atual_Deve_Ser_Passo_6________Confirmação_Emissão()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            var multiplaMensal = ObraServicoArtMultiplaMensalBuilder
                .CriarUmaNovaArtDeObraServico()
                .ComContratanteArtID(10)
                .ComDataInicio(Today.AddDays(-50))
                .ComNumeroDocumento("1564646")
                .ComPrevisaoTermino(Today)
                .ComValorContrato(1520)
                .ComTipoDocumento(ETipoDocumento.CONTRATO)
                .ComContratante(art.Contratantes.First())
                .Criar();
            var quantidade = ArtQuantidadeAtividadeContratanteBuilder
                .CriarUmaNovaArtQuantidadeAtividadeContratante()
                .ComQuantidade(10)
                .ComAtividadeTecnicaArt(art.AtividadesTecnicas.First())
                .Criar();
            multiplaMensal.ContratanteArt.QuantidadeAtividades.Add(quantidade);
            art.Contratantes.ToList().ForEach(contratante => contratante.ObraServicoArtMultiplaMensal = multiplaMensal);
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComCnpj("64755185000127")
                .ComRazaoSocial("Razão Social")
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddYears(-1))
                .ComProfissionalSistema(art.Profissional)
                .ComEmpresaPessoaID(empresaContratada.PessoaID)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            empresaContratada.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            art.EmpresaContratada = empresaContratada;
            art.EmpresaContratadaID = empresaContratada.PessoaID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão, (EPassoArtMultiplaMensal)art.PassoAtual);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_De_Multipla_Mensal_O_Maior_Passo_Deve_Ser_Passo_6________Confirmação_Emissão()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            var multiplaMensal = ObraServicoArtMultiplaMensalBuilder
                .CriarUmaNovaArtDeObraServico()
                .ComContratanteArtID(10)
                .ComDataInicio(Today.AddDays(-50))
                .ComNumeroDocumento("1564646")
                .ComPrevisaoTermino(Today)
                .ComValorContrato(1520)
                .ComTipoDocumento(ETipoDocumento.CONTRATO)
                .ComContratante(art.Contratantes.First())
                .Criar();
            var quantidade = ArtQuantidadeAtividadeContratanteBuilder
                .CriarUmaNovaArtQuantidadeAtividadeContratante()
                .ComQuantidade(10)
                .ComAtividadeTecnicaArt(art.AtividadesTecnicas.First())
                .Criar();
            multiplaMensal.ContratanteArt.QuantidadeAtividades.Add(quantidade);
            art.Contratantes.ToList().ForEach(contratante => contratante.ObraServicoArtMultiplaMensal = multiplaMensal);
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComCnpj("64755185000127")
                .ComRazaoSocial("Razão Social")
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddYears(-1))
                .ComProfissionalSistema(art.Profissional)
                .ComEmpresaPessoaID(empresaContratada.PessoaID)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            empresaContratada.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            art.EmpresaContratada = empresaContratada;
            art.EmpresaContratadaID = empresaContratada.PessoaID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão, (EPassoArtMultiplaMensal)art.MaiorPasso);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_E_Possua_Mais_De_Uma_Substituição_A_ART_Deve_Ser_Colocada_Em_Análise()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComNumeroSubstituicoes(1)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            _artSubstituicaoService.Verify(_ => _.GerarAnaliseDeSubstituicao(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_De_Uma_Outra_Substituição_A_ART_Deve_Ser_Colocada_Em_Análise()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            art.ArtSubstituida.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(15442)
                .ComDataConclusao((art.ArtSubstituida.DataConclusao ?? Today).AddDays(-5))
                .AdicionarContratante(art.Contratantes.First())
                .Criar();
            art.ArtSubstituida.ArtSubstituidaID = art.ArtSubstituida.ArtSubstituida.ArtID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            _artSubstituicaoService.Verify(_ => _.GerarAnaliseDeSubstituicao(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_E_O_Nome_Do_Contratante_Seja_Alterado_A_ART_Deve_Ser_Colocada_Em_Análise()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First().Clone())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            art.ArtSubstituida.Contratantes.First().NomeContratante = "Teste Teste Teste Teste Teste";
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            _artSubstituicaoService.Verify(_ => _.GerarAnaliseDeSubstituicao(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_E_O_CPF_CNPJ_Do_Contratante_Seja_Alterado_A_ART_Deve_Ser_Colocada_Em_Análise()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First().Clone())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            art.ArtSubstituida.Contratantes.First().CpfCnpjContratante = "26678246284";
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            _artSubstituicaoService.Verify(_ => _.GerarAnaliseDeSubstituicao(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_E_O_Endereço_Da_Obra_Serviço_Seja_Alterado_A_ART_Deve_Ser_Colocada_Em_Análise()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First().Clone())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            art.ArtSubstituida.Contratantes.First().ObraServicoArt.Enderecos.First().Cep = "795426585";
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            _artSubstituicaoService.Verify(_ => _.GerarAnaliseDeSubstituicao(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_E_Não_Seja_Colocada_Em_Análise_O_Número_Se_Substituições_Deve_Estar_Preenchido()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First().Clone())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.NumeroSubstituicoes.HasValue);
            _gerarTituloFinanceiroArtService.Verify(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_E_Não_Seja_Colocada_Em_Análise_A_Situação_Da_ART_Substituída_Deve_Ser_Substituída()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First().Clone())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.SUBSTITUÍDA, art.ArtSubstituida.SituacaoValorID);
            _gerarTituloFinanceiroArtService.Verify(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_E_Não_Seja_Colocada_Em_Análise_E_O_Título_Não_Possua_Saldo_A_Situação_Da_ART_Deve_Ser_Ativa()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First().Clone())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.ATIVA, art.SituacaoValorID);
            _gerarTituloFinanceiroArtService.Verify(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }


        [Test]
        public void Ao_Confirmar_Emissão_Da_ART_De_Receituario_E_Nao_For_Possivel_Obter_Configuracao_Do_Sistem_Retornar_Quebra_De_Regra()
        {

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtReceituario());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            configuracaoModuloRepository.Setup(x => x.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>()));
            var art = service.ConfirmarEmissao(10, _usuarioLogado);

            Assert.False(art.EhValido,art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Emissão_Da_ART_De_Receituario_E_Nao_Gerar_Financeiro_A_Mesma_Deve_Ficar_Ativa_E_Gerar_Saldo_De_Receita()
        {

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtReceituario());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            configuracaoModuloRepository.Setup(x => x.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());


            var art = service.ConfirmarEmissao(10, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.SaldoRA.HasValue);
            Assert.True(art.SaldoRA > 0);
            Assert.AreEqual(ESituacaoART.ATIVA,art.SituacaoValorID);
            Assert.AreEqual(art.SaldoRA, art.QtdMaximaRA);
        }


        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Seja_De_Substituição_E_Não_Seja_Colocada_Em_Análise_E_O_Título_Possua_Saldo_A_Situação_Da_ART_Deve_Ser_Concluída()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(art.TipoArtValorID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(art.Profissional)
                .ComArtID(145665)
                .ComDataConclusao(Today.AddDays(-5))
                .AdicionarContratante(art.Contratantes.First().Clone())
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            art = ArtValidaParaConfirmarEmissaoComTituloFinanceiro(art, true);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.CONCLUÍDA, art.SituacaoValorID);
            _gerarTituloFinanceiroArtService.Verify(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_O_Campo_CPFProfissional_Deve_Corresponder_Ao_CPF_Do_Profissional()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.Cpf, art.CpfProfissional);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_O_Campo_NomeProfissional_Deve_Corresponder_Ao_Nome_Do_Profissional()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.Nome, art.NomeProfissional);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_O_Campo_RnpProfissional_Deve_Corresponder_Ao_Rnp_Do_Profissional()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.RegistroNacionalProfissional, art.RnpProfissional);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_O_Campo_NumeroRegistroProfissional_Deve_Corresponder_Ao_Número_Do_Registro_Do_Profissional()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual($"{art.Profissional.UFRegistroID.Descricao()}{art.Profissional.NumeroRegistro}", art.NumeroRegistroProfissional);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_O_Campo_NumeroVistoProfissional_Deve_Corresponder_Ao_Número_Do_Visto_Do_Profissional()
        {
            var art = ArtValidaParaConfirmarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.NumeroVisto, art.NumeroVistoProfissional);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_CnpjEntidadeClasse_Deve_Corresponder_Ao_CNPJ_Da_Entidade_De_Classe()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.EntidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EntidadeClasse.CpfCnpj, art.CnpjEntidadeClasse);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_RazaoSocialEntidadeClasse_Deve_Corresponder_A_Razão_Social_Da_Entidade_De_Classe()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.EntidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EntidadeClasse.RazaoSocial, art.RazaoSocialEntidadeClasse);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_NomeEntidadeClasse_Deve_Corresponder_Ao_Nome_Da_Entidade_De_Classe()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.EntidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .ComNome("Nome")
                .Criar();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EntidadeClasse.Nome, art.NomeEntidadeClasse);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_CnpjEmpresaContratada_Deve_Corresponder_Ao_CNPJ_Da_Empresa_Contratada()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            art.EmpresaContratadaID = art.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.CpfCnpj, art.CnpjEmpresaContratada);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_RazaoSocialEmpresaContratada_Deve_Corresponder_A_Razão_Social_Da_Empresa_Contratada()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            art.EmpresaContratadaID = art.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.RazaoSocial, art.RazaoSocialEmpresaContratada);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_NomeEmpresaContratada_Deve_Corresponder_Ao_Nome_Da_Empresa_Contratada()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .ComNome("Nome")
                .Criar();
            art.EmpresaContratadaID = art.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.RazaoSocial, art.RazaoSocialEmpresaContratada);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_NumeroRegistroEmpresaContratada_Deve_Corresponder_Ao_Número_Do_Registro_Da_Empresa_Contratada()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .ComNome("Nome")
                .ComNumeroRegistro("1596522")
                .Criar();
            art.EmpresaContratadaID = art.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.NumeroRegistro, art.NumeroRegistroEmpresaContratada);
        }

        [Test]
        public void Dado_Confirmar_Emissão_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_NumeroVistoEmpresaContratada_Deve_Corresponder_Ao_Número_Do_Visto_Da_Empresa_Contratada()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .ComNome("Nome")
                .ComNumeroVisto("445646465")
                .Criar();
            art.EmpresaContratadaID = art.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            art = service.ConfirmarEmissao(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.NumeroVisto, art.NumeroVistoEmpresaContratada);
        }

        private Art ArtValidaParaConfirmarEmissao()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.PossuiContratosSubEmpreitada = true;
            art.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.INDIVIDUAL;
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
            var obraServicoArt = ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComNumeroContrato("123456")
                .ComCustoObraValorContrato(1000)
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComDataInicio(Today.AddDays(-9))
                .ComPrevisaoTermino(Today)
                .ComFinalidade("Finalidade")
                .ComNomeProprietario("Nome Proprietário")
                .ComCpfCnpjProprietario("63378735643")
                .ComTipoProprietario(ETipoContratante.PESSOA_FÍSICA)
                .AdicionarEndereco(endereco)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArt(art)
                .ComObraServico(obraServicoArt)
                .ComCpfCnpjContratante("46697157550")
                .ComNomeContratante("Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_FÍSICA)
                .ComContratanteArtID(10)
                .ComEndereco(endereco)
                .Criar();
            obraServicoArt.ContratanteArt = contratante;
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
                .ComAtividadeTecnicaArtID(10)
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
        private Art ArtValidaParaConfirmarEmissaoComFaixaContrato(Art art)
        {
            art.ConfigurarCamposConclusao(_numeroARTGeracao, _usuarioLogado.UsuarioID);
            art.Numero = _numeroARTGeracao;
            art.FaixaContrato = 1;
            art.FaixaCriterioCobrancaID = 10;
            return art;
        }
        private Art ArtValidaParaConfirmarEmissaoComTituloFinanceiro(Art art, bool comSaldo)
        {
            art = ArtValidaParaConfirmarEmissaoComFaixaContrato(art);
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(10)
                .ComValor(_valorFaixa1ObraServico)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(10)
                .ComCriterioCobrancaID(157)
                .ComValor(boleto.Valor)
                .ComBoleto(boleto)
                .Criar();
            art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(guia.Valor)
                .ComSaldo(comSaldo ? guia.Valor : 0)
                .AdicionarGuia(guia)
                .Criar();
            art.TituloFinanceiroID = art.TituloFinanceiro.TituloID;
            return art;
        }

        private Art ArtReceituario()
        {

            var atividade = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComQuantidade(1)
                .ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArtBuilder
                    .CriarUmaNovaUnidadeAtividadeArt()
                    .ComUnidadeAtividadeArtID(1)
                    .ComCodigoCONFEA(1)
                    .Criar())
                .ComNivelOperacaoArt(NivelOperacaoArtBuilder
                    .CriarUmNovoNivelOperacaoArt()
                    .ComNivelOperacaoArtID(1)
                    .ComCodigoCONFEA((int) ENivelOperacaoArtCodigoConfea.Assistência)
                    .Criar())
                .ComAtividadeArt(AtividadeArtBuilder
                    .CriarUmaNovaAtividadeArt()
                    .ComAtividadeArtID(1)
                    .ComCodigoCONFEA((int) EAtividadeArtCodigoConfea.Assistência)
                    .Criar())
                .ComTipoObraServicoArt(TipoObraServicoArtBuilder
                    .CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(1)
                    .ComCONFEAID((int) ETipoObraServicoArtCodigoConfea.De_Receituário_Agronômico)
                    .Criar())
                .Criar();

            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComContratosSubEmpreitada()
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComSituacao(ESituacaoART.PENDENTE)
                .ComFaixaContrato(1)
                .AdicionarContratante(ArtValidaParaConfirmarEmissao().Contratantes.First())
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComProfissional(ProfissionalSistemaValido())
                .AdicionarAtividadeTecnica(atividade)
                .Criar();

            atividade.Art = art;

            return art;
        }
        private List<ConfiguracaoModulo> ConfiguracoesModuloReceituario()
        {
            var configuracaoModuloFaixa1 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_1_ART)
                .ComInteiro(51)
                .Criar();
            var configuracaoModuloFaixa2 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_2_ART)
                .ComInteiro(90)
                .Criar();
            var configuracaoModuloFaixa3 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_3_ART)
                .ComInteiro(136)
                .Criar();

            return new List<ConfiguracaoModulo> { configuracaoModuloFaixa1, configuracaoModuloFaixa2, configuracaoModuloFaixa3 };
        }
    }
}