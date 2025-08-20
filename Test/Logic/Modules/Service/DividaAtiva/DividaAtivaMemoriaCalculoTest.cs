namespace Test.Logic.Modules.Service.DividaAtiva
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Services.DividaAtiva.MemoriaCalculo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaMemoriaCalculoTest : BaseServiceTest
    {
        private readonly IDividaAtivaMemoriaCalculoService _service;
        private readonly Mock<ICriterioCobrancaRepository> _criterioRepository;
        private readonly Mock<IINPCRepository> _inpcRepository;

        public DividaAtivaMemoriaCalculoTest()
        {
            var repository = new Mock<IDividaAtivaMemoriaCalculoRepository>();
            _criterioRepository = new Mock<ICriterioCobrancaRepository>();
            _inpcRepository = new Mock<IINPCRepository>();

            _service = new DividaAtivaMemoriaCalculoService(repository.Object, _criterioRepository.Object, _inpcRepository.Object);
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Processo_AI_E_Não_For_Possível_Obter_O_Critério_Retornar_Quebra_De_Regra()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(new List<INPC>());

            var calculo = _service.GerarMemoriaCalculoProcessoAI(DividaAtivaAITeste(), _usuarioLogado);

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Processo_AI_E_Não_For_Possível_Obter_O_Inpc_Retornar_Quebra_De_Regra()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(new List<INPC>());

            var calculo = _service.GerarMemoriaCalculoProcessoAI(DividaAtivaAITeste(), _usuarioLogado);

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Processo_AI_Retornar_O_Valor_Atualizado()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));

            var calculo = _service.GerarMemoriaCalculoProcessoAI(DividaAtivaAITeste(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Processo_AI_O_Cálculo_Deve_Possuir_Um_Acréscimo_De_Atualizacao_Monetaria()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));

            var calculo = _service.GerarMemoriaCalculoProcessoAI(DividaAtivaAITeste(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Processo_AI_Em_Que_Tenha_Transcorrido_45_Dias_Do_Termo_Inicial_O_Cálculo_Deve_Possuir_Um_Acréscimo_De_Juros()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));

            var calculo = _service.GerarMemoriaCalculoProcessoAI(DividaAtivaAITeste(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Processo_AI_Em_Que_Não_Tenha_Transcorrido_45_Dias_Do_Termo_Inicial_O_Cálculo_Não_Deve_Possuir_Um_Acréscimo_De_Juros()
        {
            var dividaAtiva = DividaAtivaAITeste();
            dividaAtiva.DividaAtivaAI.DataTermoInicial = Today;
            dividaAtiva.DividaAtivaAI.DataInicioJuros = dividaAtiva.DividaAtivaAI.DataTermoInicial.AddDays(46);
            var inpcs = INPCBuilder
                .CriarUmNovoInpcBuilder()
                .CriarUmaListaPorPeriodo(dividaAtiva.DividaAtivaAI.DataTermoInicial, Today);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(inpcs);

            var calculo = _service.GerarMemoriaCalculoProcessoAI(dividaAtiva, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.False(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Processo_AI_Deve_Possuir_Dois_Acrescimos()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));

            var calculo = _service.GerarMemoriaCalculoProcessoAI(DividaAtivaAITeste(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.AreEqual(2, calculo.Acrescimos.Count);
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Processo_AI_O_Valor_Atualizado_Deve_Ser_A_Somatoria_Dos_Acrescimos_Mais_O_Valor_Original()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));

            var calculo = _service.GerarMemoriaCalculoProcessoAI(DividaAtivaAITeste(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.AreEqual(calculo.ValorAtualizado, calculo.Acrescimos.Sum(x => x.Valor) + calculo.ValorOriginal);
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Anuidade_E_Não_For_Possível_Obter_O_Critério_Retornar_Quebra_De_Regra()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(new List<INPC>());

            var calculo = _service.GerarMemoriaCalculoProcessoAnuidade(DividaAtivaAnuidadeTeste(), DividaAtivaAnuidadeTeste().Anuidades.First(), _usuarioLogado);

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Anuidade_E_Não_For_Possível_Obter_O_Inpc_Retornar_Quebra_De_Regra()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(new List<INPC>());

            var calculo = _service.GerarMemoriaCalculoProcessoAnuidade(DividaAtivaAnuidadeTeste(), DividaAtivaAnuidadeTeste().Anuidades.First(), _usuarioLogado);

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Anuidade_Retornar_O_Valor_Atualizado()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));

            var calculo = _service.GerarMemoriaCalculoProcessoAnuidade(DividaAtivaAnuidadeTeste(), DividaAtivaAnuidadeTeste().Anuidades.First(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Anuidade_O_Cálculo_Deve_Possuir_Um_Acréscimo_De_Atualizacao_Monetaria()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));

            var calculo = _service.GerarMemoriaCalculoProcessoAnuidade(DividaAtivaAnuidadeTeste(), DividaAtivaAnuidadeTeste().Anuidades.First(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Anuidade_O_Cálculo_Deve_Possuir_Um_Acréscimo_De_Juros()
        {
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            var inpcs = INPCBuilder
                .CriarUmNovoInpcBuilder()
                .CriarUmaListaPorPeriodo(dataInicio, Today);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(inpcs);

            var calculo = _service.GerarMemoriaCalculoProcessoAnuidade(DividaAtivaAnuidadeTeste(), DividaAtivaAnuidadeTeste().Anuidades.First(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Anuidade_O_Cálculo_Deve_Possuir_Um_Acréscimo_De_Multa()
        {
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            var inpcs = INPCBuilder
                .CriarUmNovoInpcBuilder()
                .CriarUmaListaPorPeriodo(dataInicio, Today);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(inpcs);

            var calculo = _service.GerarMemoriaCalculoProcessoAnuidade(DividaAtivaAnuidadeTeste(), DividaAtivaAnuidadeTeste().Anuidades.First(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Anuidade_Deve_Possuir_Tres_Acrescimos()
        {
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            var inpcs = INPCBuilder
                .CriarUmNovoInpcBuilder()
                .CriarUmaListaPorPeriodo(dataInicio, Today);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(inpcs);

            var calculo = _service.GerarMemoriaCalculoProcessoAnuidade(DividaAtivaAnuidadeTeste(), DividaAtivaAnuidadeTeste().Anuidades.First(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.AreEqual(3, calculo.Acrescimos.Count);
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Cálculo_Anuidade_O_Valor_Atualizado_Deve_Ser_A_Somatoria_Dos_Acrescimos_Mais_O_Valor_Original()
        {
            var dataInicio = new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth();
            var inpcs = INPCBuilder
                .CriarUmNovoInpcBuilder()
                .CriarUmaListaPorPeriodo(dataInicio, Today);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(inpcs);

            var calculo = _service.GerarMemoriaCalculoProcessoAnuidade(DividaAtivaAnuidadeTeste(), DividaAtivaAnuidadeTeste().Anuidades.First(), _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.AreEqual(calculo.ValorAtualizado, calculo.Acrescimos.Sum(x => x.Valor) + calculo.ValorOriginal);
        }

        private CriterioCobranca CriterioCobrancaTeste()
        {
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(0)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();
            var acrescimoDecrescimoAtualizacaoMonetaria = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(2)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(0)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária)
                .Criar();
            var acrescimoDecrescimoMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(2)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .Criar();
            var acrescimoDecrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(1.0m)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .Criar();
            var acrescimoDecrescimoJuros2Via = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(1.0m)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComQuantidadeDiasAVencer(15)
                .ComQuantidadeMaximaParcelamento(12)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoINPC)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoAtualizacaoMonetaria)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoMulta)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoJuros)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoJuros2Via)
                .Criar();
            return criterioCobranca;
        }
        private DividaAtiva DividaAtivaAnuidadeTeste()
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
            var dividaAtivaAnuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComValorDevido(514.44m)
                .ComDataTermoInicial(new DateTime(Today.AddYears(-2).Year,EMes.ABRIL.ToInt16(),1))
                .ComExercicio(Today.AddYears(-2).Year)
                .Criar();
            var dividaAtivaAnuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComValorDevido(614.44m)
                .ComDataTermoInicial(new DateTime(Today.AddYears(-1).Year, EMes.ABRIL.ToInt16(), 1))
                .ComExercicio(Today.AddYears(-1).Year)
                .Criar();

            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .AdicionarAnuidade(dividaAtivaAnuidade1)
                .AdicionarAnuidade(dividaAtivaAnuidade2)
                .ComProcessoAdministrativo(processoAdm)
                .Criar();
        }
        private DividaAtiva DividaAtivaAITeste()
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
            var dividaAtivaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComValorDevido(514.44m)
                .ComDataTermoInicial(new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth())
                .ComDataInicioJuros(new DateTime(2017, (int)EMes.MARÇO, 1).LastDayOfMonth().AddDays(46))
                .Criar();

            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaAI(dividaAtivaAI)
                .ComProcessoAdministrativo(processoAdm)
                .Criar();
        }
    }
}