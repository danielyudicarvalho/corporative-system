namespace Core.Logic.Ouvidoria.Poco
{
    using ConstantTypes;
    using System;

    public class ConsultaManifesto
    {
        public string NumeroProtocolo { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public DateTime? DataInicial { get; set; }
        public DateTime? DataFinal { get; set; }
        public bool? Anonima { get; set; }
        public bool? Sigilosa { get; set; }
        public EOrigemManifesto? OrigemManifestoValorID { get; set; }
        public int? AssuntoID { get; set; }
        public ESituacaoManifesto? SituacaoValorID { get; set; }
    }
}
