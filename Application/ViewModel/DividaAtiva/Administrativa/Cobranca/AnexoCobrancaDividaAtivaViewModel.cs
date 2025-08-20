namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes.DividaAtiva;

    public class AnexoCobrancaDividaAtivaViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public NovoAnexoViewModel Anexo { get; set; }

        public void AdicionarRelatorio(byte[] relatorio, ETipoCobrancaDividaAtiva tipoCobrancaDividaAtiva)
        {
            Anexo = new NovoAnexoViewModel
            {
                Arquivo = relatorio,
                NomeArquivo = $"{tipoCobrancaDividaAtiva.ToString()}_{DividaAtivaID}.pdf"
            };
        }
    }
}