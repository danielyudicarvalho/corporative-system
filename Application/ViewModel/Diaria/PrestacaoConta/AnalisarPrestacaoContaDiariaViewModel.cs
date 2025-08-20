namespace Application.ViewModel.Diaria.PrestacaoConta
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Solicitacao.Visualizar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Cadastro.Arquivo.Anexo;
    public class AnalisarPrestacaoContaDiariaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string Beneficiario { get; set; }
        public VisualizarDiariaPrestacaoContaViewModel PrestacaoContaValida { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoDiariaPrestacaoContaAnalise? SituacaoValorID { get; set; }

        [Display(Name = "Possui Comprovante de Devolução de Valor Anexado?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? PossuiComprovanteDevolucaoValor { get; set; }

        [Display(Name = "Motivos:"), Required(ErrorMessage = "Campo obrigatório!")]
        public List<int> MotivosID { get; set; } = new List<int>();
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }

        [Display(Name = "Observações:"), AllowHtml]
        public string Observacao { get; set; }

        public NovoAnexoViewModel Anexo { get; private set; }

        public void AdicionarRelatorio(byte[] relatorio)
        {
            Anexo = new NovoAnexoViewModel
            {
                Arquivo = relatorio,
                NomeArquivo = $"Relatório de Viagem {NumeroProtocoloFormatado}.pdf"
            };
        }

        public string StyleDivMotivoRejeicao => SituacaoValorID == ESituacaoDiariaPrestacaoContaAnalise.REJEITADA ? string.Empty : "style=display:none";
    }
}