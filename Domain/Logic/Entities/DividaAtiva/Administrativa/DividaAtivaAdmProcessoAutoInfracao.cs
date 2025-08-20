namespace Domain.Logic.Entities.DividaAtiva
{
    using System;

    public partial class DividaAtiva
    {
        public bool EstadoValidoGerarDividaAutoInfracao(DateTime dataRecebimentoAROuDataPublicacaoDiarioOficial)
        {
            EstadoValido();
            DividaAtivaAI.EstadoValido(dataRecebimentoAROuDataPublicacaoDiarioOficial);
            if (DividaAtivaAI.EhValido) return EhValido;

            AdicionarQuebrasDeRegra(DividaAtivaAI.ObterMensagens());
            return EhValido;
        }
    }
}