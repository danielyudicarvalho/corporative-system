namespace Test.Logic.Modules.Domain.Cadastro.PF.ProfSistema
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class VerificaSePodeEmitirCertidaoProfissionalSistemaTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Emitir_Certidão_De_Um_Profissional_Que_Possua_Recuperação_De_Crédito_Ativa_Com_Todas_As_Parcelas_Em_Aberto_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            profissionalSistema.RecuperacoesCredito.ToList().ForEach(rc =>
            {
                rc.TotalParcelasPagas = 0;
                rc.Parcelas.ToList().ForEach(p =>
                {
                    p.DataPagamento = null;
                    p.ValorPago = null;
                });
            });

            profissionalSistema.VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTitulo();

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Emitir_Certidão_De_Um_Profissional_Que_Possua_Recuperação_De_Crédito_Ativa_Com_Parcelas_Em_Atraso_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            profissionalSistema.RecuperacoesCredito.First().Parcelas.First(p => p.NumeroParcela == 1).DataVencimento = Today.AddDays(-1);
            profissionalSistema.RecuperacoesCredito.First().Parcelas.First(p => p.NumeroParcela == 1).DataPagamento = null;
            profissionalSistema.RecuperacoesCredito.First().Parcelas.First(p => p.NumeroParcela == 1).ValorPago = null;
            profissionalSistema.RecuperacoesCredito.First().TotalParcelasPagas -= 1;

            profissionalSistema.VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTitulo();

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Emitir_Certidão_De_Um_Profissional_Que_Esteja_Totalmente_Valido_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValido();

            profissionalSistema.VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTitulo();

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        private ProfissionalSistema ProfissionalSistemaValido()
        {
            var parcela1RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(1)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var parcela2RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(2)
                .ComDataVencimento(Today.AddMonths(1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var parcela3RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(3)
                .ComDataVencimento(Today.AddMonths(2))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(5)
                .ComNumeroProtocolo($"{Today.Year}{Guid.NewGuid()}")
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComValorDevido(900)
                .ComTotalParcelas(3)
                .ComTotalParcelasPagas(3)
                .AdicionarParcela(parcela1RecuperacaoCredito)
                .AdicionarParcela(parcela2RecuperacaoCredito)
                .AdicionarParcela(parcela3RecuperacaoCredito)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("31636767400")
                .ComNome("Pessoa")
                .ComPessoaID(10)
                .ComEmail("email@gmail.com")
                .ComTelefoneCelular()
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComRg("9999999")
                .ComOrgaoEmissorID(10)
                .ComUfRG(EUF.MS)
                .ComDataEmissaoRG(Today.AddYears(-15))
                .ComDataNascimento(Today.AddYears(-17))
                .ComPaisNacionalidade(EPais.Estados_Unidos)
                .ComPaisNaturalidade(EPais.Estados_Unidos)
                .ComNaturalidade("naturalidade")
                .ComNomeMae("Mãe")
                .ComNomePai("Pai")
                .ComSexo(ETipoSexo.MASCULINO)
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComTipoSanguineo(ETipoSanguineo.AB)
                .ComFatorRH(EFatorRH.NEGATIVO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .ComUfRegistro(EUF.MS)
                .ComNumeroDeRegistro($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComAnuidadeDoExercicioQuitada(Today.Year, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            recuperacaoCredito.Pessoa = profissionalSistema;
            recuperacaoCredito.PessoaID = profissionalSistema.PessoaID;
            profissionalSistema.RecuperacoesCredito.Add(recuperacaoCredito);
            return profissionalSistema;
        }
    }
}