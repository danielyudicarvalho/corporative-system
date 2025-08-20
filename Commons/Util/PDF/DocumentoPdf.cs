namespace Commons.Util.PDF
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class DocumentoPdf
    {
        public string NomeDocumento { get; set; }
        public byte[] Arquivo { get; set; }
        public DateTime Data { get; set; }
        public ETipoExtensaoDocumentoMergePdf TipoExtensaoDocumento { get; set; }
        public bool EhCapa { get; set; }
        public bool PossuiCompleto { get; set; }
        public List<DocumentoPdf> Complementares { get; set; } = new List<DocumentoPdf>();
        public int DocumentoID { get; set; }
        public int? DocumentoOriginalID { get; set; }
        public string CodigoVerificador { get; set; }
        public string Usuario { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        public string MontarUrlConsulta(string urlBase)
        {
            return $"{ urlBase}{CodigoVerificador}";
        }
    }
}