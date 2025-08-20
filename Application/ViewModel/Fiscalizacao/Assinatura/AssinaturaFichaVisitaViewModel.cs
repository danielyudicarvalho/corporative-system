namespace Application.ViewModel.Fiscalizacao.Assinatura
{
    using Base;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Entities.Poco;
    using System.Collections.Generic;
    public class AssinaturaFichaVisitaViewModel : BaseViewModel
    {
        public int  FichaVisitaID { get; set; }
        public int ResponsavelFichaVisitaID { get; set; }
        public NovoAnexoViewModel Anexo { get; private set; }
        public List<Firma> Firmas { get; set; }
        public void InformarAnexo(byte[] anexo)
        {
            Anexo = new NovoAnexoViewModel {Arquivo = anexo, NomeArquivo = $"Ficha Visita - Responsável id {ResponsavelFichaVisitaID}.pdf"};
        }

    }
}
