using Domain.Logic.Entities.Anuidade.Poco;

namespace Domain.Logic.Interfaces.Factories.Financeiro.Anuidade
{
    using System.Collections.Generic;
    using System;
    using Entities.Financeiro;

    public interface IParcelaAnuidadeFactory
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="quantidadeParcelas"></param>
        /// <param name="valor"></param>
        /// <param name="dataInicioOperacao"></param>
        /// <returns></returns>
        Dictionary<int, List<ParcelaAnuidadePoco>> MontarParcelas(int quantidadeParcelas, decimal valor, DateTime dataInicioOperacao);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guia"></param>
        /// <param name="usuarioLogadoID"></param>
        /// <param name="quantidadeParcelas"></param>
        /// <param name="dataInicioOperacao"></param>
        /// <returns></returns>
        List<Guia> MontarParcelas(Guia guia, int usuarioLogadoID, int quantidadeParcelas, DateTime dataInicioOperacao);
    }
}