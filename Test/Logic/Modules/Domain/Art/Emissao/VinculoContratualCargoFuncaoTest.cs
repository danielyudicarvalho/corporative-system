namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Esteja_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.Excluido = true;

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.ProfissionalID++;

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Não_Seja_De_Cargo_Função_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Não_Possua_Contratante_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.Contratantes.Clear();

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_O_Tipo_Do_Vínculo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.TipoVinculoValorID = 0;

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_Data_De_Início_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.DataInicio = MinValue;

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_O_Tipo_Do_Vínculo_Seja_Prestador_De_Serviços_E_A_Data_Da_Previsão_De_Término_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.TipoVinculoValorID = ETipoVinculo.PRESTADOR_DE_SERVIÇOS;
            vinculoContratualTela.PrevisaoTermino = MinValue;

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_Data_Da_Previsão_De_Término_Seja_Menor_Que_A_Data_De_Início_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.PrevisaoTermino = vinculoContratualTela.DataInicio.AddDays(-1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_O_Endereço_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.EnderecoArt = null;

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_Data_De_Início_Seja_Anterior_A_Data_De_Registro_Do_Profissional_E_A_ART_Não_Seja_Aposteriore_Ou_A_UF_Do_Registro_Do_Profissional_Seja_De_MS_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.Profissional.DataRegistro = Today.AddDays(-50);
            art.Profissional.UFRegistroID = EUF.MS;
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.DataInicio = art.Profissional.DataRegistro.Value.AddDays(-1);
            vinculoContratualTela.PrevisaoTermino = vinculoContratualTela.DataInicio.AddDays(1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_Data_De_Início_Seja_Anterior_A_Data_De_Registro_Do_Profissional_E_A_ART_Seja_Aposteriore_E_A_UF_Do_Registro_Do_Profissional_Seja_Diferente_De_MS_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.Profissional.DataRegistro = Today.AddDays(-50);
            art.Profissional.UFRegistroID = EUF.PR;
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.EhAposteriori = true;
            vinculoContratualTela.DataInicio = art.Profissional.DataRegistro.Value.AddDays(-1);
            vinculoContratualTela.PrevisaoTermino = vinculoContratualTela.DataInicio.AddDays(1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_Data_De_Início_Seja_Anterior_A_Data_Mais_Antiga_De_Colação_De_Grau_Do_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.DataInicio = art.Profissional.DataColacaoMaisAntiga.AddDays(-1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComDataConclusao(Today.AddDays(50))
                .Criar();
            art.ArtSubstituida = artOriginal;
            art.ArtSubstituidaID = artOriginal.ArtID;
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.PrevisaoTermino = artOriginal.DataConclusao.Value.AddDays(-1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_E_A_ART_Seja_De_Substituição_Do_Legado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.NumeroArtSubstituida = "123456";
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComDataConclusao(Today.AddDays(50))
                .Criar();
            art.ArtSubstituida = artOriginal;
            art.ArtSubstituidaID = artOriginal.ArtID;
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.PrevisaoTermino = artOriginal.DataConclusao.Value.AddDays(-1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_E_Primeira_ART_Seja_Aposteriore_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComDataConclusao(Today.AddDays(50))
                .Aposteriori()
                .Criar();
            art.ArtSubstituida = artOriginal;
            art.ArtSubstituidaID = artOriginal.ArtID;
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.PrevisaoTermino = artOriginal.DataConclusao.Value.AddDays(-1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_E_Primeira_ART_Seja_Substituição_Do_Sistema_Legado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComDataConclusao(Today.AddDays(50))
                .ComNumeroArtSubstituida("123456")
                .Criar();
            art.ArtSubstituida = artOriginal;
            art.ArtSubstituidaID = artOriginal.ArtID;
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.PrevisaoTermino = artOriginal.DataConclusao.Value.AddDays(-1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Não_Seja_De_Substituição_Do_Legado_E_Não_Seja_Aposteriore_E_A_Data_De_Previsão_De_Término_Seja_Retroativa_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.PrevisaoTermino = Today.AddDays(-1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Seja_Aposteriore_E_A_Data_De_Previsão_De_Término_Seja_Futura_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.EhAposteriori = true;
            vinculoContratualTela.PrevisaoTermino = Today.AddDays(1);

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Seja_Aposteriore_E_A_Data_De_Previsão_De_Término_Seja_O_Dia_Atual_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.EhAposteriori = true;
            vinculoContratualTela.PrevisaoTermino = Today;

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Realizado_O_Campo_EhAposteriori_Da_ART_Deve_Corresponder_Ao_Campo_EhAposteriori_Do_Vínculo_Contratual()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.EhAposteriori = false;

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(vinculoContratualTela.EhAposteriori, art.EhAposteriori);
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Realizado_Os_Dados_Do_Vínculo_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();

            art.InformarVinculoContratualCargoFuncao(vinculoContratualTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(vinculoContratualTela.TipoVinculoValorID, art.Contratantes.First().VinculoContratual.TipoVinculoValorID);
            Assert.AreEqual(vinculoContratualTela.DataInicio, art.Contratantes.First().VinculoContratual.DataInicio);
            Assert.AreEqual(vinculoContratualTela.PrevisaoTermino, art.Contratantes.First().VinculoContratual.PrevisaoTermino);
            Assert.AreEqual(vinculoContratualTela.DesignacaoCargoFuncao, art.Contratantes.First().VinculoContratual.DesignacaoCargoFuncao);
            Assert.AreEqual(vinculoContratualTela.UnidadeAdministrativaID, art.Contratantes.First().VinculoContratual.UnidadeAdministrativaID);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Cep, art.Contratantes.First().VinculoContratual.EnderecoArt.Cep);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Logradouro, art.Contratantes.First().VinculoContratual.EnderecoArt.Logradouro);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Bairro, art.Contratantes.First().VinculoContratual.EnderecoArt.Bairro);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Numero, art.Contratantes.First().VinculoContratual.EnderecoArt.Numero);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.MunicipioID, art.Contratantes.First().VinculoContratual.EnderecoArt.MunicipioID);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Complemento, art.Contratantes.First().VinculoContratual.EnderecoArt.Complemento);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_O_País_Do_Endereço_Deve_Ser_Brasil()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPais.Brasil, (EPais)art.Contratantes.First().VinculoContratual.EnderecoArt.PaisID);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_A_Cidade_Do_Endereço_Deve_Ser_Nula()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.Contratantes.First().VinculoContratual.EnderecoArt.Cidade);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_O_Estado_Do_Endereço_Deve_Ser_Nulo()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.Contratantes.First().VinculoContratual.EnderecoArt.Estado);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_O_Passo_Atual_Deve_Ser_Passo_2_Vínculo_Contratual()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual, (EPassoArtCargoFuncao)art.PassoAtual);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_O_Maior_Passo_Deve_Ser_Passo_2_Vínculo_Contratual()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual, (EPassoArtCargoFuncao)art.MaiorPasso);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Realizado_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_Passo_2_Vínculo_Contratual_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.MaiorPasso = (int)EPassoArtCargoFuncao.Passo_3________Atividade_Técnica;
            art.MaiorPassoDescricao = EPassoArtCargoFuncao.Passo_3________Atividade_Técnica.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;

            art.InformarVinculoContratualCargoFuncao(VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private VinculoContratual VinculoContratualCargoFuncaoTela()
        {
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(100)
                .ComNome("Município")
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var endereco = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            return VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComTipoVinculo(ETipoVinculo.EMPREGADO)
                .ComDataInicio(Today)
                .ComPrevisaoTermino(Today.AddDays(30))
                .ComDesignacaoCargoFuncao("Designação Cargo/Função")
                .ComEnderecoArt(endereco)
                .Criar();
        }
        private Art ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(10)
                .ComArt(art)
                .Criar();

            art.Contratantes.Add(contratante);
            return art;
        }
    }
}