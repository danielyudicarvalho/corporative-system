namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.Collections.Generic;
    using System.Linq;

    public class DividaAtivaAdmFisicaMenuViewModel
    {
        public int DividaAtivaID { get; set; }
        public EPassoDividaAtiva Passo { get; set; }
        public List<EPassoDividaAtiva> PassosCadastrados { get; set; }

        public bool JaCadastrouOpasso(EPassoDividaAtiva passo)
        {
            return PassosCadastrados != null && PassosCadastrados.Any(x => x == passo);
        }
    }
}