namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using System;
    public class CertidaoAcervoTecnicoViewModel
    {
        public int CertidaoPessoaFisicaID { get; set; }
        public int CertidaoAcervoTecnicoID { get; set; }
        public int ArtID { get; set; }
        public string Numero { get; set; }
        public string Tipo { get; set; }
        public DateTime DataRegistro { get; set; }
        public DateTime? DataBaixa { get; set; }
        public string FormaRegistro { get; set; }
        public string ParticipacaoTecnica { get; set; }
        public int? EmpresaContratadaID { get; set; }
        public string NomeEmpresaContratada { get; set; }
        public string CnpjEmpresaContratada { get; set; }
        public string NumeroArtVinculada { get; set; }
        public string NumeroArtSubstituida { get; set; }
        public DateTime? DataCelebracaoContratoObraServico { get; set; }
        public string FinalidadeObraServico { get; set; }
        public string NomeProprietarioObraServico { get; set; }
        public string CpfCnpjProprietarioObraServico { get; set; }
        public string Observacao { get; set; }
        public string InformacoesComplementares { get; set; }
    }
}
