namespace Domain.Logic.Entities.DividaAtiva.MemoriaCalculo
{
    using Architecture;
    using Financeiro;

    public class DividaAtivaMemoriaCalculoAcrescimo : BaseEntity
    {
        public DividaAtivaMemoriaCalculoAcrescimo() { }

        public DividaAtivaMemoriaCalculoAcrescimo(AcrescimoDecrescimo acrescimoDecrescimo, decimal valor)
        {
            AcrescimoDecrescimo = acrescimoDecrescimo;
            AcrescimoDecrescimoID = acrescimoDecrescimo?.AcrescimoDecrescimoID ?? 0;
            Valor = valor;
        }

        public int DividaAtivaMemoriaCalculoAcrescimoID { get; set; }
        public int DividaAtivaMemoriaCalculoID { get; set; }
        public int AcrescimoDecrescimoID { get; set; }
        public decimal Valor { get; set; }

        public virtual DividaAtivaMemoriaCalculo MemoriaCalculo { get; set; }
        public virtual AcrescimoDecrescimo AcrescimoDecrescimo { get; set; }

        public override bool EstadoValido()
        {
            if (Valor <= 0)
                AdicionarQuebraDeRegra("Informe o Valor!");

            if (AcrescimoDecrescimo == null || AcrescimoDecrescimoID <= 0)
                AdicionarQuebraDeRegra("Informe o Acréscimo/Descréscimo!");

            return EhValido;
        }
    }
}