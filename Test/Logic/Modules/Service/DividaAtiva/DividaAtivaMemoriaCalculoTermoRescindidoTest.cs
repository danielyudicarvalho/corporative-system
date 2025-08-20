namespace Test.Logic.Modules.Service.DividaAtiva
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaMemoriaCalculoTest
    {
        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_Termo_Rescindido_E_Não_For_Possível_Obter_O_Critério_Retornar_Quebra_De_Regra()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(new List<INPC>());

            var calculo = _service.GerarMemoriaCalculoTermoRescindido(ObterDividaTermoRescindido(), _usuarioLogado);

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_Termo_Rescindido_Retornar_O_Valor_Atualizado()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            

            var calculo = _service.GerarMemoriaCalculoTermoRescindido(ObterDividaTermoRescindido(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_Termo_Rescindido_O_Calculo_Deve_Possuir_Um_Acrescimo_De_Atualizacao_Monetaria()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var calculo = _service.GerarMemoriaCalculoTermoRescindido(ObterDividaTermoRescindido(), _usuarioLogado);
            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_Termo_Rescindido_O_Calculo_Deve_Possuir_Um_Acrescimo_De_Juros()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var calculo = _service.GerarMemoriaCalculoTermoRescindido(ObterDividaTermoRescindido(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_Termo_Rescindido_O_Calculo_Deve_Possuir_Um_Multa()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var calculo = _service.GerarMemoriaCalculoTermoRescindido(ObterDividaTermoRescindido(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_Termo_Rescindido_Se_A_Data_Do_Termo_Inicial_For_Igual_A_Atual_Calculo_Não_Deve_Possuir_Um_Acrescimo_De_Jurus()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var tc = ObterDividaTermoRescindido();
            tc.TermoConfissaoRescindido.DataTermoInicial = Today;

            var calculo = _service.GerarMemoriaCalculoTermoRescindido(tc, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.False(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_Termo_Rescindido_Deve_Possuir_Tres_Acrescimos()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var calculo = _service.GerarMemoriaCalculoTermoRescindido(ObterDividaTermoRescindido(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.AreEqual(3, calculo.Acrescimos.Count);
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_Termo_Rescindido_O_Valor_Atualizado_Deve_Ser_A_Somatoria_Dos_Acrescimos_Mais_O_Valor_Original()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var calculo = _service.GerarMemoriaCalculoTermoRescindido(ObterDividaTermoRescindido(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.AreEqual(calculo.ValorAtualizado, calculo.Acrescimos.Sum(x => x.Valor) + calculo.ValorOriginal);
        }


        private DividaAtiva ObterDividaTermoRescindido()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComPessoa(profissional)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComPessoaID(pessoa.PessoaID)
                .ComNome(pessoa.Nome)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(5)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("1234567890")
                .AdicionarInteressado(interessado)
                .Criar();

            var parcela = DividaAtivaParcelaRescindidaBuilder.CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComNumeroParcela(1)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(5)
                .ComDataVencimento(Today.AddMonths(-1))
                .Criar();

            var termoRescindido = DividaAtivaTCRescindidoBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoBuilder()
                .ComDataPrescricao(DateTime.Today.AddYears(5))
                .ComValorDevido(5)
                .ComDataTermoInicial(DateTime.Today.AddYears(-1))
                .ComDividaAtivaID(5)
                .ComValorOriginal(50)
                .ComNaturezaTermoRescindidoValorID(ENaturezaTermoRescindido.Anuidade)
                .ComNumeroTermo("150")
                .ComTotalParcelasOrigem(2)
                .AdicionarParcela(parcela)
                .Criar();

            var divida = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Termo_de_Confissão)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaTCRescindido(termoRescindido)
                .ComProcessoAdministrativo(processoAdm)
                .Criar();

            termoRescindido.DividaAtiva = divida;

            return divida;
        }

    }
}