namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using System;
    public class VisualizarDividaAtivaTermoInscricaoViewModel
    {
        public int DividaAtivaTermoInscricaoID { get; set; }
        public int DividaAtivaID { get; set; }
        public int DividaAtivaLivroID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public  string Numero { get; set; }
        public DateTime DataEmissao { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public string UsuarioAssinador { get; set; }
        public string Situacao { get; set; }
        public string Livro { get; set; }
    }
}
