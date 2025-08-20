namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Empresa
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using NUnit.Framework;

    [TestFixture]
    public class RenegociarAnuidadeEmpresaFaixa4Test : BaseRenegociacaoEmpresaTest
    {
        [Test]
        public void RenegociacaoAnuidadeEmpresaFaixa4_Dada_Empresa_Com_Desconto_50_Porcento_Com_Um_Exercício_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_Apos_Março()
        {
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa4, PorcentagemDesconto50PorCento), PorcentagemMulta);
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.PR)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void RenegociacaoAnuidadeEmpresaFaixa4_Dada_Empresa_Sem_Desconto_50_Porcento_Com_Um_Exercício_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_Apos_Março()
        {
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa4, PorcentagemMulta);
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void RenegociacaoAnuidadeEmpresaFaixa4_Dada_Empresa_Com_Desconto_50_Porcento_Com_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Apos_Março()
        {
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa4, PorcentagemDesconto50PorCento), PorcentagemMulta) * 2;
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.PR)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void RenegociacaoAnuidadeEmpresaFaixa4_Dada_Empresa_Sem_Desconto_50_Porcento_Com_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Apos_Março()
        {
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa4, PorcentagemMulta) * 2;
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Com_10_Porcento_De_Desconto_Na_Anuidade_Do_Exercício_Sem_Multa_Em_Janeiro()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa4, PorcentagemMulta);
            var valorExercicioCorrente = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa4, PorcentagemDescontoJaneiro);
            var valorAnuidade = valorComMulta + valorExercicioCorrente;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade.ValorMenosDesconto(DataUltimoDiaJaneiro), valorAnuidade);
        }

        [Test]
        public void Dada_Empresa_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Com_5_Porcento_De_Desconto_Na_Anuidade_Do_Exercício_Sem_Multa_Em_Fevereiro()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa4, PorcentagemMulta);
            var valorExercicioCorrente = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa4, PorcentagemDescontoFevereiro);
            var valorAnuidade = valorComMulta + valorExercicioCorrente;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(decimal.Round(anuidade.ValorMenosDesconto(DataUltimoDiaFevereiro), 1), decimal.Round(valorAnuidade, 1));
        }

        [Test]
        public void Dada_Empresa_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Sem_Multa_Na_Anuidade_Do_Exercício_Em_Março()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa4, PorcentagemMulta);
            var valorAnuidade = valorComMulta + ValorAnuidadeFaixa4;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaMarco, UsuarioLogado);

            Assert.AreEqual(anuidade.ValorMenosDesconto(), valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Unica_RenegociacaoAnuidadeEmpresaFaixa4_Dada_Empresa_Com_Desconto_50_Porcento_Com_Três_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComTrêsAnuidadesEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.PR)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        /*
        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Mais_De_Uma_Parcela_RenegociacaoAnuidadeEmpresaFaixa4_Dada_Empresa_Com_Desconto_50_Porcento_Com_Três_Exercícios_Em_Aberto_Não_Deve_Gerar_Renegociacao()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComTrêsAnuidadesEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.PR)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();

            var view = RenegociarAnuidadePoco(empresa);
            view.QuantidadeDeParcelas = 2;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
        */

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Mais_De_Uma_Parcela_RenegociacaoAnuidadeEmpresaFaixa4_Dada_Empresa_Com_Desconto_50_Porcento_Com_Mais_De_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComTrêsAnuidadesEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade)
                .ComUnidadeFederativaCartorioJunta(EUF.PR)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa4)
                .Criar();

            var view = RenegociarAnuidadePoco(empresa);
            view.QuantidadeDeParcelas = 3;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
    }
}