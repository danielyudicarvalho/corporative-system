namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Empresa
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using NUnit.Framework;

    [TestFixture]
    public class RenegociarAnuidadeEmpresaFaixa2Test : BaseRenegociacaoEmpresaTest
    {
        [Test]
        public void RenegociacaoAnuidadeEmpresaFaixa2_Dada_Empresa_Com_Desconto_50_Porcento_Com_Um_Exercício_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_Apos_Março()
        {
            var valorAnuidade = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa2, PorcentagemMulta), PorcentagemDesconto50PorCento);
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.PR)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(titulo.Valor, valorAnuidade, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void RenegociacaoAnuidadeEmpresaFaixa2_Dada_Empresa_Sem_Desconto_50_Porcento_Com_Um_Exercício_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_Apos_Março()
        {
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa2, PorcentagemMulta);
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(titulo.Valor, valorAnuidade, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void RenegociacaoAnuidadeEmpresaFaixa2_Dada_Empresa_Com_Desconto_50_Porcento_Com_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Apos_Março()
        {
            var valorAnuidade = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa2, PorcentagemMulta), PorcentagemDesconto50PorCento) * 2;
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.PR)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(titulo.Valor, valorAnuidade, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void RenegociacaoAnuidadeEmpresaFaixa2_Dada_Empresa_Sem_Desconto_50_Porcento_Com_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Apos_Março()
        {
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa2, PorcentagemMulta) * 2;
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(titulo.Valor, valorAnuidade, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Com_10_Porcento_De_Desconto_Na_Anuidade_Do_Exercício_Sem_Multa_Em_Janeiro()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa2, PorcentagemMulta);
            var valorExercicioCorrente = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa2, PorcentagemDescontoJaneiro);
            var valorAnuidade = valorComMulta + valorExercicioCorrente;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(titulo.ValorMenosDesconto(DataUltimoDiaJaneiro), valorAnuidade);
        }

        [Test]
        public void Dada_Empresa_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Com_5_Porcento_De_Desconto_Na_Anuidade_Do_Exercício_Sem_Multa_Em_Fevereiro()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa2, PorcentagemMulta);
            var valorExercicioCorrente = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa2, PorcentagemDescontoFevereiro);
            var valorAnuidade = valorComMulta + valorExercicioCorrente;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(titulo.ValorMenosDesconto(DataUltimoDiaFevereiro), valorAnuidade);
        }

        [Test]
        public void Dada_Empresa_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Sem_Multa_Na_Anuidade_Do_Exercício_Em_Março()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa2, PorcentagemMulta);
            var valorAnuidade = valorComMulta + ValorAnuidadeFaixa2;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaMarco, UsuarioLogado);

            Assert.AreEqual(titulo.ValorMenosDesconto(), valorAnuidade, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Unica_Empresa_Com_Três_Exercícios_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        /*
        [Test]
        public void Ao_Renegociar_Anuidade_Em_Mais_De_Uma_Parcela_Empresa_Com_Três_Exercícios_Em_Aberto_Nao_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 2;

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaMarco, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }
        */

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Mais_De_Uma_Parcela_Empresa_Com_Mais_De_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeFaixa2, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa2)
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 3;

            var titulo = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

    }
}