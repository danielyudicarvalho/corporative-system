namespace Test.Logic.Modules.Domain.Art
{
    using Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Administracao;
    using Builders.Art;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ArtTest
    {
        [Test]
        public void Dado_Ativar_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_E_Não_Possua_Configuração_De_Módulo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaAtivacao();

            art.Ativar(_usuarioLogado.UsuarioID, null);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
        }

        [Test]
        public void Dado_Ativar_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_E_Possua_Configuração_De_Módulo_Com_O_Campo_Inteiro_Não_Preenchido_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaAtivacao();
            var configuracoes = ConfiguracoesModuloReceituario();
            configuracoes.ToList().ForEach(config => config.Inteiro = null);

            art.Ativar(_usuarioLogado.UsuarioID, configuracoes);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_A_ART_Deve_Possuir_Qtd_Máxima_De_RA_Preenchida()
        {
            var art = ArtValidaParaAtivacao();

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.QtdMaximaRA.HasValue);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_A_ART_Deve_Possuir_Saldo_De_RA_Preenchido()
        {
            var art = ArtValidaParaAtivacao();

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.SaldoRA.HasValue);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_A_ART_Deve_Possuir_Data_De_Validade_De_RA_Preenchida()
        {
            var art = ArtValidaParaAtivacao();

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.DataValidadeSaldoRA.HasValue);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_A_Data_De_Validade_De_RA_Deve_Ser_O_Dia_De_Hoje_Acrescida_De_1_Ano()
        {
            var art = ArtValidaParaAtivacao();
            var dataValidade = Today.AddYears(1);

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.DataValidadeSaldoRA.HasValue);
            Assert.AreEqual(dataValidade, art.DataValidadeSaldoRA);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_A_Qtd_Máxima_De_RA_Deve_Corresponder_Ao_Inteiro_Da_Configuração_De_Módulo()
        {
            var art = ArtValidaParaAtivacao();
            var configuracoes = ConfiguracoesModuloReceituario();

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.DataValidadeSaldoRA.HasValue);
            Assert.AreEqual(configuracoes.First(config => config.TipoValorID == ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_1_ART).Inteiro, art.QtdMaximaRA);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_O_Saldo_De_RA_Deve_Ser_A_Qtd_Máxima_De_RA()
        {
            var art = ArtValidaParaAtivacao();

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.DataValidadeSaldoRA.HasValue);
            Assert.AreEqual(art.QtdMaximaRA, art.SaldoRA);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_O_Profissional_Do_Sistema_Deve_Possuir_Movimento_De_Saldo_De_RA_Valido()
        {
            var art = ArtValidaParaAtivacao();

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Profissional.MovimentosReceitasAgronomicas.Any());
            Assert.True(art.Profissional.MovimentosReceitasAgronomicas.Any(movimento => movimento.ArtID == art.ArtID && movimento.Quantidade == art.QtdMaximaRA && movimento.QuantidadeAtual == art.QtdMaximaRA));
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_E_O_Profissional_Do_Sistema_Já_Possua_Movimento_De_Saldo_De_RA_Anterior_O_Profissional_Do_Sistema_Deve_Possuir_Movimento_De_Saldo_De_RA_Com_A_Soma_Das_Quantidades_Somada_A_Quantidade_Máxima()
        {
            var art = ArtValidaParaAtivacao();
            var movimentoSaldoRA = ProfissionalSistemaMovimentoRABuilder
                .CriarUmNovoMovimentoRA()
                .ComQuantidade(150)
                .Criar();
            art.Profissional.MovimentosReceitasAgronomicas.Add(movimentoSaldoRA);
            var configuracoes = ConfiguracoesModuloReceituario();
            var quantidadeAtual = movimentoSaldoRA.Quantidade + (configuracoes.First(config => config.TipoValorID == ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_1_ART).Inteiro ?? 0);

            art.Ativar(_usuarioLogado.UsuarioID, configuracoes);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Profissional.MovimentosReceitasAgronomicas.Any());
            Assert.True(art.Profissional.MovimentosReceitasAgronomicas.Any(movimento => movimento.ArtID == art.ArtID && movimento.Quantidade == art.QtdMaximaRA && movimento.QuantidadeAtual == quantidadeAtual));
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_E_A_ART_Seja_De_Complementação_A_ART_Não_Deve_Gerar_Saldo_De_RA()
        {
            var art = ArtValidaParaAtivacao();
            art.ArtComplementarID = 10;

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_E_A_ART_Não_Seja_Individual_Não_Deve_Gerar_Saldo_De_RA()
        {
            var art = ArtValidaParaAtivacao();
            art.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTOR;

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Cargo_Função_Em_Que_A_ART_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_A_ART_Não_Deve_Gerar_Saldo_De_RA()
        {
            var art = ArtValidaParaAtivacao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
        }

        [Test]
        public void Ao_Ativar_ART_De_Cargo_Função_De_Substituicao_Que_A_Art_Substituida_Possuir_Quadro_Tecnico_E_O_Cnpj_Do_Contratante_Continua_Igual_O_Numero_E_Art_ID_Devem_Ser_Atualizados_No_Quadro_Tecnico()
        {
            var art = ArtValidaSubstituicaoCargoFuncao();

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
            Assert.AreEqual(art.ArtID, art.ArtSubstituida.QuadrosTecnicos.First().ArtID);
            Assert.AreEqual(art.Numero, art.ArtSubstituida.QuadrosTecnicos.First().NumeroART);
        }



        [Test]
        public void Ao_Ativar_ART_De_Cargo_Função_De_Substituicao_Que_A_Art_Substituida_Possuir_Quadro_Tecnico_E_O_Cnpj_Do_Contratante_Nao_For_Igual_O_Numero_E_Art_ID_Nao_Devem_Ser_Atualizados_No_Quadro_Tecnico()
        {
            var art = ArtValidaSubstituicaoCargoFuncao(false);

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
            Assert.AreNotEqual(art.ArtID, art.ArtSubstituida.QuadrosTecnicos.First().ArtID);
            Assert.AreNotEqual(art.Numero, art.ArtSubstituida.QuadrosTecnicos.First().NumeroART);
            Assert.AreEqual(art.ArtSubstituida.ArtID, art.ArtSubstituida.QuadrosTecnicos.First().ArtID);
            Assert.AreEqual(art.ArtSubstituida.Numero, art.ArtSubstituida.QuadrosTecnicos.First().NumeroART);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Não_Possua_Atividade_Técnica_De_Receituário_Agronômico_Valida_Para_Gerar_Saldo_A_ART_Não_Deve_Gerar_Saldo_De_RA()
        {
            var art = ArtValidaParaAtivacao();
            art.AtividadesTecnicas.First().NivelOperacaoArt.CodigoCONFEA += 157;

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
        }

        [Test]
        public void Dado_Ativar_Realizado_De_ART_De_Obra_Serviço_Em_Que_A_ART_Já_Possua_Saldo_Gerado_Não_Deve_Gerar_Saldo_De_RA()
        {
            var art = ArtValidaParaAtivacao();
            art.QtdMaximaRA = 1;

            art.Ativar(_usuarioLogado.UsuarioID, ConfiguracoesModuloReceituario());

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.False(art.SaldoRA.HasValue);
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
        private Art ArtValidaParaAtivacao()
        {
            var nivelOperacao = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComCodigoCONFEA((int)ENivelOperacaoArtCodigoConfea.Assistência)
                .Criar();
            var atividadeArt = AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComCodigoCONFEA((int)EAtividadeArtCodigoConfea.Assistência)
                .Criar();
            var tipoObraServico = TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComCONFEAID((int)ETipoObraServicoArtCodigoConfea.De_Receituário_Agronômico)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComNivelOperacaoArt(nivelOperacao)
                .ComAtividadeArt(atividadeArt)
                .ComTipoObraServicoArt(tipoObraServico)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();

            return ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComSituacao(ESituacaoART.CONCLUÍDA)
                .ComFaixaContrato(1)
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComProfissional(profissionalSistema)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();
        }

        private Art ArtValidaSubstituicaoCargoFuncao(bool comComCpfCnpjContratante = true)
        {
            
            var contratanteArt = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComCpfCnpjContratante("72761548000165")
                .ComNomeContratante("Empresa")
                .ComTipoContratante(ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO)
                .Criar();

            var contratanteArtSubstituata = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComCpfCnpjContratante(comComCpfCnpjContratante ? "72761548000165" : "32232227000159")
                .ComNomeContratante("Empresa")
                .ComTipoContratante(ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO)
                .Criar();

            var artSubstituida =
                ArtBuilder.CriarUmaNovaArt()
                    .ComArtID(10)
                    .ComNumero($"13{2136456}01")
                    .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                    .ComSituacao(ESituacaoART.SUBSTITUÍDA)
                    .ComFaixaContrato(1)
                    .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
                    .AdicionarContratante(contratanteArtSubstituata)
                    .Criar();

            var qt = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComSituacao(ESituacao.ATIVO)
                .ComArt(artSubstituida)
                .Criar();

            artSubstituida.QuadrosTecnicos.Add(qt);

            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtSubstituida(artSubstituida)
                .ComNumero($"13{9999999999}02")
                .AdicionarContratante(contratanteArt)
                .ComArtID(11)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComSituacao(ESituacaoART.AGUARDANDO_APROVAÇÃO)
                .ComFaixaContrato(1)
                .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
                .Criar();

            artSubstituida.ArtsSubstitutas.Add(art);

            return art;
        }
    }
}