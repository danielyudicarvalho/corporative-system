namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using System;
    using Commons.Util.PDF;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Application.ViewModel.Atendimento.Solicitacao.PF;
    using Processo.Administrativo.Documento;
    public class InformarDocumentoAtestadoCATViewModel : SolicitanteViewModel
    {
        [Display(Name = "Nº da Certidão:")]
        public int CertidaoPessoaFisicaID { get; set; }

        [Display(Name = "Nº do Processo:")]
        public string NumeroProtocoloFormatado { get; set; }
        public int? ProcessoAdministrativoID { get; set; }

        public Guid Numero { get; set; }

        public List<int> DocumentosSelecionados { get; set; } = new List<int>();
        public List<ProcessoAdmLogGeracaoPdfDocumentoViewModel> DocumentosValidosParaGeracao { get; set; } = new List<ProcessoAdmLogGeracaoPdfDocumentoViewModel>();
    }
}
