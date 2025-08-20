namespace Domain.Logic.Entities.Poco.Reuniao
{
    using Architecture;
    using System;
    using System.Collections.Generic;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes.Reuniao;
    public class GerarPdfDecisoesPoco : BaseEntity
    {
        public GerarPdfDecisoesPoco() { }

        public GerarPdfDecisoesPoco(Guid codigo, ETipoProcessoReuniaoConfiguradorPauta tipoProcesso)
        {
            Codigo = codigo;
            TipoProcesso = tipoProcesso;
        }

        public Guid Codigo { get; set; }
        public ETipoProcessoReuniaoConfiguradorPauta TipoProcesso { get; set; }
        public List<DocumentoPdf> DocumentosPDF { get; set; } = new List<DocumentoPdf>();
        public byte[] NovoPdf { get; set; }
        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
