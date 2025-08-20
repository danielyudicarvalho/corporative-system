namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto
{
    using Architecture;
    using ConstantTypes.Financeiro;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Entities.Financeiro.Poco.Boleto;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public interface IBoletoRepository : IBaseRepositorio<Boleto>
    {
        long RetornaSequenciaNossoNumero();
        IQueryable<Boleto> ObterManuaisPorTipoCriterioPagadorPessoaID(ETipoCriterioCobranca[] tiposCriterioCobranca, int pessoaID);
        IQueryable<Boleto> ObterBoletosBaixadosPorTiposDeCriteriosEPeriodo(List<int> tiposDeCriterioCobranca, DateTime periodoBaixaInicial, DateTime periodoBaixaFinal);
        IQueryable<Boleto> ObterBoletosAguardandoTransmissao(ConsultaBoletoTransmissao consultaBoletoTransmissaoCaixa);
        IQueryable<Boleto> ObterBoletosEmTransmissao();
        IQueryable<Boleto> ObterBoletosEmTransmissaoCujoTempoLimtiteEsgotou(EBanco banco);
        int ContarBoletosAguardandoTransmissao(ConsultaBoletoTransmissao consultaBoletoTransmissaoCaixa);
        Boleto ObterPorNossoNumero(string nossoNumero);
        IQueryable<Boleto> ObterBoletosPendentesParaImpressaoAnuidadeEmpresaPorExercicio(int exercicio);
        List<int> ObterBoletosPendentesParaImpressaoAnuidadeProfissionalPorExercicio(int exercicio);
        Boleto ObterPorNossoNumeroComBoletoID(string nossoNumero, int boletoID);
        IQueryable<Boleto> ObterBoletosBaixadosPorRetornoOnlineParaBaixarParcelaAnuidade();
        Boleto ObterParaConsultaPublica(int boletoID, string nossoNumero);
        List<ContaBancaria> ObterContasBancariasDeBoletosPendentesNaoVencidosDoBancoDoBrasil();
        IQueryable<Boleto> ObterBoletoEmAberto(int pagadorID);
    }
}