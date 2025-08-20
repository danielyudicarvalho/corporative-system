namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using System;

    public interface ICalculoDataTermoInicialDividaAtivaAIService
    {
        DateTime CalcularDataTermoInicialDividaAtivaAI(DateTime data);
    }
}