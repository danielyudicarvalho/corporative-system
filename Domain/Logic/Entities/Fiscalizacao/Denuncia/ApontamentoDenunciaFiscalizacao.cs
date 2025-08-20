namespace Domain.Logic.Entities.Fiscalizacao.Denuncia
{
    using System;
    using Autenticacao;
    using FichaVisita;

    public class ApontamentoDenunciaFiscalizacao
    {
        public int ApontamentoDenunciaFiscalizacaoID { get; set; }
        public int DenunciaFiscalizacaoID { get; set; }
        public bool? RealizouFiscalizacao { get; set; }
        public int? FichaVisitaID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataOcorrencia { get; set; }        

        public virtual DenunciaFiscalizacao DenunciaFiscalizacao { get; set; }
        public virtual FichaVisita FichaVisita { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
    }
}