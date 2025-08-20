namespace Application.ViewModel.Diaria.Solicitacao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AlterarSituacaoDiariaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EAlterarSituacaoDiaria? SituacaoValorID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? DiariaMotivoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string JustificativaRejeicaoCorrecao { get; set; }
    }

    public enum EAlterarSituacaoDiaria
    {
        AGUARDANDO_DOCUMENTAÇÃO = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO,
        DOCUMENTAÇÃO_RECEBIDA = ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA,
        AGUARDANDO_EMPENHO = ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO,
        AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO = ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO,
        AUTORIZADA = ESituacaoDiariaSolicitacao.AUTORIZADA,

        //Situação para alteração por parte da prestação de contas
        REANÁLISE = ESituacaoDiariaSolicitacao.REANÁLISE
        //Situação para alteração por parte da prestação de contas
    }
}