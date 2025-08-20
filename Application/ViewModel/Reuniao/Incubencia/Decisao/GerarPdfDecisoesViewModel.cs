namespace Application.ViewModel.Reuniao.Incubencia.Decisao
{
    using System;
    using Base;
    using Domain.Logic.ConstantTypes.Reuniao;
    public class GerarPdfDecisoesViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public ETipoProcessoReuniaoConfiguradorPauta TipoProcesso { get; set; }
        public byte[] NovoPdf { get; set; }
    }
}
