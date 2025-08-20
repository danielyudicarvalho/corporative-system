namespace Application.ViewModel.Fiscalizacao.FichaVisita.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaFichaVisitaViewModel
    {
        public int FichaVisitaID { get; set; }
        public string NumeroFichaVisitaMobile { get; set; }
        public string ProprietarioFormatado { get; set; }
        public string ContratanteFormatado { get; set; }
        public string DescricaoLocalObraServicoMotivoFiscalizacao { get; set; }
        public string FiscalNome { get; set; }
        public string Info { get; set; }
        public string UsuarioCadastroNome { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataVisita { get; set; }
        public ESituacaoFichaVisita SituacaoValorID { get; set; }
        public bool PodeArquivar { get; set; }
        public string MotivoSituacao { get; set; }

        public List<ResultadoConsultaResponsavelFichaVisitaViewModel> Responsaveis { get; set; } = new List<ResultadoConsultaResponsavelFichaVisitaViewModel>();
        public List<ResultadoConsultaEnderecoFichaVisitaViewModel> EnderecosObraServico { get; set; } = new List<ResultadoConsultaEnderecoFichaVisitaViewModel>();
    }
}