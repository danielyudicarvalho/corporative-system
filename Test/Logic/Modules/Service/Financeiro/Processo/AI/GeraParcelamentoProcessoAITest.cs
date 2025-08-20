using System;
using System.Linq;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Financeiro;
using Moq;
using NUnit.Framework;

namespace Test.Logic.Modules.Service.Financeiro.Processo.AI
{
    [TestFixture]
    public class GeraParcelamentoProcessoAITest : BaseGeraTituloProcessoAITest
    {
        [Test]
        public void Ao_Gerar_Um_Parcelamento_Informando_A_Quantidade_De_Parcelas_Menor_Que_Dois_Retornar_Quebra_De_Regra()
        {

            var titulo = _service.GerarParcelamento(ProcessoAutoInfracaoValido(), 1, _usuarioLogado);
            Assert.False(titulo.EhValido,titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Informando_A_Quantidade_De_Parcelas_Superior_A_Doze_Retornar_Quebra_De_Regra()
        {

            var titulo = _service.GerarParcelamento(ProcessoAutoInfracaoValido(), 13, _usuarioLogado);
            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_CriterioCobranca_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));

            var titulo = _service.GerarParcelamento(processoAutoInfracao,5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_CriterioCobranca_Não_Possua_Valor_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(0, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo, ETipoPessoa.FÍSICA);
            criterioCobranca.Valor = null;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao,5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_CriterioCobranca_Não_Possua_AcrescimoDescrescimo_De_Atualização_monetária_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Remove(criterioCobranca.AcrescimosDecrescimos.FirstOrDefault(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária));
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao,5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_AcrescimoDescrescimo_De_Atualização_monetária_Não_Possua_Critério_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Where(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária).ToList().ForEach(ad =>
            {
                ad.CriterioID = null;
                ad.Criterio = null;
            });
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao,5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_AcrescimoDescrescimo_De_Atualização_monetária_Não_Possua_NaturezaFinanceira_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo,
                ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos
                .Where(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária).ToList()
                .ForEach(ad =>
                {
                    ad.NaturezaFinanceiraID = null;
                    ad.NaturezaFinanceira = null;
                });
            _criterioCobrancaRepository
                .Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao,5,_usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_CriterioCobranca_Não_Possua_AcrescimoDescrescimo_De_Multa_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Remove(criterioCobranca.AcrescimosDecrescimos.FirstOrDefault(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa));
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_AcrescimoDescrescimo_De_Multa_Não_Possua_Critério_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Where(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa).ToList().ForEach(ad =>
            {
                ad.CriterioID = null;
                ad.Criterio = null;
            });
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_AcrescimoDescrescimo_De_Multa_Não_Possua_NaturezaFinanceira_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo,
                ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos
                .Where(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa).ToList()
                .ForEach(ad =>
                {
                    ad.NaturezaFinanceiraID = null;
                    ad.NaturezaFinanceira = null;
                });
            _criterioCobrancaRepository
                .Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_CriterioCobranca_Não_Possua_AcrescimoDescrescimo_De_Juros_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Remove(criterioCobranca.AcrescimosDecrescimos.FirstOrDefault(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros));
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_AcrescimoDescrescimo_De_Juros_Não_Possua_Critério_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Where(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros).ToList().ForEach(ad =>
            {
                ad.CriterioID = null;
                ad.Criterio = null;
            });
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_O_AcrescimoDescrescimo_De_Juros_Não_Possua_NaturezaFinanceira_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo,
                ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos
                .Where(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária).ToList()
                .ForEach(ad =>
                {
                    ad.NaturezaFinanceiraID = null;
                    ad.NaturezaFinanceira = null;
                });
            _criterioCobrancaRepository
                .Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_Atenda_Todas_As_Regras_Retornar_Sucesso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo,
                ETipoPessoa.FÍSICA,processoAutoInfracao.DataAutuacao.Year);
            _criterioCobrancaRepository
                .Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(criterioCobranca);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_A_Atualização_Monetaria_For_Negativa_Não_Gerar_Guia_De_Atualizacao()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo,
                ETipoPessoa.FÍSICA, processoAutoInfracao.DataAutuacao.Year);
            _criterioCobrancaRepository
                .Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(criterioCobranca);

            _inpcService.Setup(x => x.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(-1);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());

            Assert.False(titulo.Guias.Any(g => g.CriterioCobrancaID == criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária).CriterioID), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Em_Que_A_Atualização_Monetaria_For_Positiva_Gerar_Guia_De_Atualizacao()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo,
                ETipoPessoa.FÍSICA, processoAutoInfracao.DataAutuacao.Year);
            _criterioCobrancaRepository
                .Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(criterioCobranca);

            _inpcService.Setup(x => x.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns((decimal)2.54);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());

            Assert.True(titulo.Guias.Any(g => g.CriterioCobrancaID == criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária).CriterioID), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_Validar_Se_Não_Existe_Guia_De_Juros_Na_Primeira_Parcela()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo,
                ETipoPessoa.FÍSICA, processoAutoInfracao.DataAutuacao.Year);
            _criterioCobrancaRepository
                .Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(criterioCobranca);

            _inpcService.Setup(x => x.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns((decimal)2.54);

            var titulo = _service.GerarParcelamento(processoAutoInfracao, 5, _usuarioLogado);

            Assert.True(titulo.EhValido,titulo.ObterMensagensPorExtenso());

            Assert.False(titulo.Guias.Any(g => g.NumeroParcela == 1 && g.CriterioCobrancaID == criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros).CriterioID), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.Any(g => g.NumeroParcela != 1 && g.CriterioCobrancaID == criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros).CriterioID), titulo.ObterMensagensPorExtenso());
        }

    }
}
