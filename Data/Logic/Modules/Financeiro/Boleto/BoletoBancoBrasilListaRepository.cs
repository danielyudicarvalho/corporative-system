namespace Data.Logic.Modules.Financeiro.Boleto
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.ConstantTypes.Financeiro.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Lista;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class BoletoBancoBrasilListaRepository : BaseRepositorio<BoletoBancoBrasilLista, ECreaContext>, IBoletoBancoBrasilListaRepository
    {
        public bool InserirLista(List<BoletoBancoBrasilLista> boletos)
        {
            try
            {
                context.BoletoBancoBrasilLista.AddRange(boletos);
                return SalvarAlteracoes();
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                return false;
            }
        }

        public int ObterTotalDeBoletosJaInseridos(ConsultaListaBoletosBB consultaBoleto)
        {
            return ContarSomente(x => x.Consulta.AgenciaBeneficiario == consultaBoleto.agenciaBeneficiario
                && x.Consulta.ContaBeneficiario == consultaBoleto.contaBeneficiario
                && x.Consulta.IndicadorSituacao == consultaBoleto.indicadorSituacao
                && (!consultaBoleto.codigoEstadoTituloCobranca.HasValue || x.CodigoEstadoTituloCobranca == consultaBoleto.codigoEstadoTituloCobranca)
                && (consultaBoleto.dataInicioMovimento == null || x.Consulta.DataInicioMovimento == consultaBoleto.dataInicioMovimento)
                && (consultaBoleto.dataFimMovimento == null || x.Consulta.DataFimMovimento == consultaBoleto.dataFimMovimento));
        }

        public List<BoletoBancoBrasilLista> ObterBoletosAgendadosOuLiquidadosNaoProcessados()
        {
            return ObterSomente(x => !x.Processado && new[] { EEstadoTituloCobrancaBancoBrasil.TITULO_AGENDADO, EEstadoTituloCobrancaBancoBrasil.LIQUIDADO }.Contains(x.CodigoEstadoTituloCobranca)).ToList();
        }
    }
}