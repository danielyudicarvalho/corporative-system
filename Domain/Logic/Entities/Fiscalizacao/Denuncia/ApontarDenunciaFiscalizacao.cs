namespace Domain.Logic.Entities.Fiscalizacao.Denuncia
{
    using ConstantTypes;
    using System;

    public class ApontarDenunciaFiscalizacao
    {
        public int DenunciaFiscalizacaoID { get; set; }
        public DateTime? DataOcorrencia { get; set; }
        public ESituacaoApontarDenunciaFiscalizacao? SituacaoValorID { get; set; }
        public EBoleano? RealizouFiscalizacao { get; set; }
        public int? FichaVisitaID { get; set; }
        public string Descricao { get; set; }
    }
}