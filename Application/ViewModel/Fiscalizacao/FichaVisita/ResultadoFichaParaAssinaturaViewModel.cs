namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System;
    using System.Collections.Generic;
    using Manutencao;
    public class ResultadoFichaParaAssinaturaViewModel
    {
        public int FichaVisitaID { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public string NomeProprietario { get; set; }
        public string LocalObraServicoMotivoFiscalizacaoDescricao { get; set; }
        public string NomeFiscal { get; set; }
        public int? FiscalPessoaID { get; set; }
        public DateTime? DataVisita { get; set; }

        public List<ResultadoConsultaResponsavelFichaVisitaViewModel> Responsaveis { get; set; } = new List<ResultadoConsultaResponsavelFichaVisitaViewModel>();
    }
}
