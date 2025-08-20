namespace Test.Logic.Modules.Domain.DividaAtiva.Administrativa
{
    using Builders.Anuidade.Cobranca;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarDividaAtivaAdministrativaAnuidadeTest
    {
        [Test]
        public void Dada_Uma_Geração_De_Dívida_Ativa_Por_Cobrança_De_Anuidade_Profissional_Em_Que_A_Anuidade_Não_Seja_De_Parcelamento_A_Dívida_Ativa_Não_Deve_Possuir_Parcelas_De_Anuidade()
        {
            var anuidadeCobranca = AnuidadeCobrancaProfissional();

            var dividaAtiva = new DividaAtiva(anuidadeCobranca, _usuarioLogado.UsuarioID);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(false, dividaAtiva.AnuidadesAtivas.Any(a => a.Parcelas.Any()));
        }

        [Test]
        public void Dada_Uma_Geração_De_Dívida_Ativa_Por_Cobrança_De_Anuidade_Profissional_Em_Que_A_Anuidade_Seja_De_Parcelamento_Sem_Pagamento_A_Dívida_Ativa_Não_Deve_Possuir_Parcelas_De_Anuidade()
        {
            var anuidadeCobranca = AnuidadeCobrancaProfissionalParcelamento();

            var dividaAtiva = new DividaAtiva(anuidadeCobranca, _usuarioLogado.UsuarioID);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(false, dividaAtiva.AnuidadesAtivas.Any(a => a.Parcelas.Any()));
        }

        [Test]
        public void Dada_Uma_Geração_De_Dívida_Ativa_Por_Cobrança_De_Anuidade_Profissional_Em_Que_A_Anuidade_Seja_De_Parcelamento_Com_Pagamento_A_Dívida_Ativa_Deve_Possuir_Parcelas_De_Anuidade()
        {
            var anuidadeCobranca = AnuidadeCobrancaProfissionalParcelamento();
            anuidadeCobranca.ExerciciosAtivos.ToList().ForEach(exercicio =>
            {
                exercicio.AnuidadeCobranca.ProfissionalSistema.AnuidadesProfissionalValidas.ToList().ForEach(anuidadeProfissional =>
                {
                    anuidadeProfissional.TotalParcelasPagas = 1;
                    anuidadeProfissional.DataPagamento = Today;
                    anuidadeProfissional.ParcelasValidas.First().DataPagamento = Today;
                    anuidadeProfissional.ParcelasValidas.First().ValorPago = anuidadeProfissional.ParcelasValidas.First().Boleto.Valor;
                });
            });

            var dividaAtiva = new DividaAtiva(anuidadeCobranca, _usuarioLogado.UsuarioID);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(true, dividaAtiva.AnuidadesAtivas.Any(a => a.Parcelas.Any()));
        }

        [Test]
        public void Dada_Uma_Geração_De_Dívida_Ativa_Por_Cobrança_De_Anuidade_Profissional_Em_Que_A_Anuidade_Seja_De_Parcelamento_Com_Pagamento_A_Dívida_Ativa_Deve_Possuir_Parcelas_De_Anuidade_Com_O_Total_De_Parcelas_Em_Aberto()
        {
            var anuidadeCobranca = AnuidadeCobrancaProfissionalParcelamento();
            anuidadeCobranca.ExerciciosAtivos.ToList().ForEach(exercicio =>
            {
                exercicio.AnuidadeCobranca.ProfissionalSistema.AnuidadesProfissionalValidas.ToList().ForEach(anuidadeProfissional =>
                {
                    anuidadeProfissional.TotalParcelasPagas = 1;
                    anuidadeProfissional.DataPagamento = Today;
                    anuidadeProfissional.ParcelasValidas.First().DataPagamento = Today;
                    anuidadeProfissional.ParcelasValidas.First().ValorPago = anuidadeProfissional.ParcelasValidas.First().Boleto.Valor;
                });
            });

            var dividaAtiva = new DividaAtiva(anuidadeCobranca, _usuarioLogado.UsuarioID);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(true, dividaAtiva.AnuidadesAtivas.Any(a => a.Parcelas.Any() && a.Parcelas.Count == a.AnuidadeProfissional.ParcelasValidas.Count(p => !p.ParcelaEstaPaga)));
        }

        private AnuidadeCobranca AnuidadeCobrancaProfissional()
        {
            var profissionalSistema = ProfissionalSistema();
            var criterioCobranca = CriterioCobrancaProfissionalSistema();
            var boletoAnuidade1Parc1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(profissionalSistema)
                .Criar();
            var guiaAnuidade1Parc1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(2)
                .ComNumeroDeParcela(1)
                .ComBoleto(boletoAnuidade1Parc1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boletoAnuidade1Parc1.Valor)
                .ComDataVencimento(boletoAnuidade1Parc1.DataVencimento)
                .Criar();
            boletoAnuidade1Parc1.Guias.Add(guiaAnuidade1Parc1);
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1Parc1.DataVencimento)
                .ComTipoCriterioCobranca(criterioCobranca.TipoCriterioCobranca)
                .ComValor(boletoAnuidade1Parc1.Valor)
                .ComSaldo(boletoAnuidade1Parc1.Valor)
                .ComTotalDeParcelas(1)
                .ComPessoa(profissionalSistema)
                .AdicionarGuia(guiaAnuidade1Parc1)
                .Criar();
            var boletoAnuidade2Parc1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(profissionalSistema)
                .Criar();
            var guiaAnuidade2Parc1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(6)
                .ComNumeroDeParcela(1)
                .ComBoleto(boletoAnuidade2Parc1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boletoAnuidade2Parc1.Valor)
                .ComDataVencimento(boletoAnuidade2Parc1.DataVencimento)
                .Criar();
            boletoAnuidade2Parc1.Guias.Add(guiaAnuidade2Parc1);
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2Parc1.DataVencimento)
                .ComTipoCriterioCobranca(criterioCobranca.TipoCriterioCobranca)
                .ComValor(boletoAnuidade2Parc1.Valor)
                .ComSaldo(boletoAnuidade2Parc1.Valor)
                .ComPessoa(profissionalSistema)
                .ComTotalDeParcelas(1)
                .AdicionarGuia(guiaAnuidade2Parc1)
                .Criar();
            var anuidade1Parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(guiaAnuidade1Parc1.NumeroParcela)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(guiaAnuidade1Parc1.DataVencimento)
                .ComValorPago(guiaAnuidade1Parc1.Valor)
                .ComBoleto(boletoAnuidade1Parc1)
                .Criar();
            var anuidade1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(tituloAnuidade1.TotalParcelas)
                .ComTitulo(tituloAnuidade1)
                .ComAno(Today.Year - 3)
                .ComAnuidadeProfissionalID(20)
                .ComProfissionalSistema(profissionalSistema)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .AdicionarParcela(anuidade1Parcela1)
                .Criar();
            var anuidade2Parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(guiaAnuidade2Parc1.NumeroParcela)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(guiaAnuidade2Parc1.DataVencimento)
                .ComValorPago(guiaAnuidade2Parc1.Valor)
                .ComBoleto(boletoAnuidade2Parc1)
                .Criar();
            var anuidade2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(tituloAnuidade2.TotalParcelas)
                .ComTitulo(tituloAnuidade2)
                .ComAno(Today.Year - 2)
                .ComAnuidadeProfissionalID(40)
                .ComProfissionalSistema(profissionalSistema)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .AdicionarParcela(anuidade2Parcela1)
                .Criar();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(147)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(anuidade1.Ano)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(148)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(anuidade2.Ano)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            profissionalSistema.AnuidadesProfissional.Add(anuidade1);
            profissionalSistema.AnuidadesProfissional.Add(anuidade2);
            anuidadeCobrancaExercicio1.AnuidadeCobranca = anuidadeCobranca;
            anuidadeCobrancaExercicio2.AnuidadeCobranca = anuidadeCobranca;
            return anuidadeCobranca;
        }
        private AnuidadeCobranca AnuidadeCobrancaProfissionalParcelamento()
        {
            var profissionalSistema = ProfissionalSistema();
            var criterioCobranca = CriterioCobrancaProfissionalSistema();
            var boletoAnuidade1Parc1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(profissionalSistema)
                .Criar();
            var guiaAnuidade1Parc1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(2)
                .ComNumeroDeParcela(1)
                .ComBoleto(boletoAnuidade1Parc1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boletoAnuidade1Parc1.Valor)
                .ComDataVencimento(boletoAnuidade1Parc1.DataVencimento)
                .Criar();
            boletoAnuidade1Parc1.Guias.Add(guiaAnuidade1Parc1);
            var boletoAnuidade1Parc2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(3)
                .ComDataVencimento(boletoAnuidade1Parc1.DataVencimento.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(profissionalSistema)
                .Criar();
            var guiaAnuidade1Parc2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(4)
                .ComNumeroDeParcela(2)
                .ComBoleto(boletoAnuidade1Parc2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boletoAnuidade1Parc2.Valor)
                .ComDataVencimento(boletoAnuidade1Parc2.DataVencimento)
                .Criar();
            boletoAnuidade1Parc2.Guias.Add(guiaAnuidade1Parc2);
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1Parc2.DataVencimento)
                .ComTipoCriterioCobranca(criterioCobranca.TipoCriterioCobranca)
                .ComValor(boletoAnuidade1Parc1.Valor + boletoAnuidade1Parc2.Valor)
                .ComSaldo(boletoAnuidade1Parc1.Valor + boletoAnuidade1Parc2.Valor)
                .ComTotalDeParcelas(2)
                .ComPessoa(profissionalSistema)
                .AdicionarGuia(guiaAnuidade1Parc1)
                .AdicionarGuia(guiaAnuidade1Parc2)
                .Criar();
            var boletoAnuidade2Parc1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(profissionalSistema)
                .Criar();
            var guiaAnuidade2Parc1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(6)
                .ComNumeroDeParcela(1)
                .ComBoleto(boletoAnuidade2Parc1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boletoAnuidade2Parc1.Valor)
                .ComDataVencimento(boletoAnuidade2Parc1.DataVencimento)
                .Criar();
            boletoAnuidade2Parc1.Guias.Add(guiaAnuidade2Parc1);
            var boletoAnuidade2Parc2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(7)
                .ComDataVencimento(boletoAnuidade2Parc1.DataVencimento.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(profissionalSistema)
                .Criar();
            var guiaAnuidade2Parc2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(8)
                .ComNumeroDeParcela(1)
                .ComBoleto(boletoAnuidade2Parc2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boletoAnuidade2Parc2.Valor)
                .ComDataVencimento(boletoAnuidade2Parc2.DataVencimento)
                .Criar();
            boletoAnuidade2Parc2.Guias.Add(guiaAnuidade2Parc2);
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2Parc2.DataVencimento)
                .ComTipoCriterioCobranca(criterioCobranca.TipoCriterioCobranca)
                .ComValor(boletoAnuidade2Parc1.Valor + boletoAnuidade2Parc2.Valor)
                .ComSaldo(boletoAnuidade2Parc1.Valor + boletoAnuidade2Parc2.Valor)
                .ComPessoa(profissionalSistema)
                .ComTotalDeParcelas(2)
                .AdicionarGuia(guiaAnuidade2Parc1)
                .AdicionarGuia(guiaAnuidade2Parc2)
                .Criar();
            var anuidade1Parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(guiaAnuidade1Parc1.NumeroParcela)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(guiaAnuidade1Parc1.DataVencimento)
                .ComValorPago(guiaAnuidade1Parc1.Valor)
                .ComBoleto(boletoAnuidade1Parc1)
                .Criar();
            var anuidade1Parcela2 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(20)
                .ComNumeroParcela(guiaAnuidade1Parc2.NumeroParcela)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(guiaAnuidade1Parc2.DataVencimento)
                .ComValorPago(guiaAnuidade1Parc2.Valor)
                .ComBoleto(boletoAnuidade1Parc2)
                .Criar();
            var anuidade1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(tituloAnuidade1.TotalParcelas)
                .ComTitulo(tituloAnuidade1)
                .ComAno(Today.Year - 3)
                .ComAnuidadeProfissionalID(20)
                .ComProfissionalSistema(profissionalSistema)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .AdicionarParcela(anuidade1Parcela1)
                .AdicionarParcela(anuidade1Parcela2)
                .SendoDeParcelamento()
                .Criar();
            var anuidade2Parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(guiaAnuidade2Parc1.NumeroParcela)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(guiaAnuidade2Parc1.DataVencimento)
                .ComValorPago(guiaAnuidade2Parc1.Valor)
                .ComBoleto(boletoAnuidade2Parc1)
                .Criar();
            var anuidade2Parcela2 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(guiaAnuidade2Parc2.NumeroParcela)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(guiaAnuidade2Parc2.DataVencimento)
                .ComValorPago(guiaAnuidade2Parc2.Valor)
                .ComBoleto(boletoAnuidade2Parc2)
                .Criar();
            var anuidade2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(tituloAnuidade2.TotalParcelas)
                .ComTitulo(tituloAnuidade2)
                .ComAno(Today.Year - 2)
                .ComAnuidadeProfissionalID(40)
                .ComProfissionalSistema(profissionalSistema)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .AdicionarParcela(anuidade2Parcela1)
                .AdicionarParcela(anuidade2Parcela2)
                .SendoDeParcelamento()
                .Criar();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(147)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(anuidade1.Ano)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(148)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(anuidade2.Ano)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            profissionalSistema.AnuidadesProfissional.Add(anuidade1);
            profissionalSistema.AnuidadesProfissional.Add(anuidade2);
            anuidadeCobrancaExercicio1.AnuidadeCobranca = anuidadeCobranca;
            anuidadeCobrancaExercicio2.AnuidadeCobranca = anuidadeCobranca;
            return anuidadeCobranca;
        }
        private ProfissionalSistema ProfissionalSistema()
        {
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaProfissionalSistema()
        {
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .ComDescricao(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior.Descricao())
                .Criar();
            return CriterioCobrancaBuilder
                 .CriarUmNovoCriterio()
                 .ComCriterioCobrancaID(159875)
                 .ComSituacao(ESituacao.ATIVO)
                 .ComAnoReferencia(Today.Year)
                 .ComTipoCriterioCobranca(tipoCriterioCobranca)
                 .Criar();
        }
    }
}