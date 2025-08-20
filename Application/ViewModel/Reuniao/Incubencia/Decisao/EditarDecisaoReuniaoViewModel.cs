namespace Application.ViewModel.Reuniao.Incubencia.Decisao
{
    using Domain.Logic.ConstantTypes.Reuniao;
    using System.Web.Mvc;
    using System;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Collections.Generic;
    using Processo;
    public class EditarDecisaoReuniaoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int ReuniaoID { get; set; }
        public int ReuniaoDecisaoItemID { get; set; }
        public int ReuniaoVotacaoItemID { get; set; }
        public ETipoProcessoReuniaoConfiguradorPauta TipoProcesso { get; set; }

        [Display(Name = "Número:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int Numero { get; set; }
        public int Exercicio { get; set; }
        
        [AllowHtml]
        [Display(Name = "Texto:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Texto { get; set; }
        public int ReuniaoVotacaoParticipanteAssinadorID { get; set; }
        public ESituacaoDecisaoReuniao SituacaoDecisaoValorID { get; set; }

        [Display(Name = "Situação da Penalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoPenalidadeInformarJulgamentoOuDecisao? SituacaoPenalidadeValorID { get; set; }


        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoID { get; set; }
        public IEnumerable<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();
        public string StyleDivProcessoMotivo => $"style=display:{(new[] { ESituacaoPenalidadeInformarJulgamentoOuDecisao.Nulidade, ESituacaoPenalidadeInformarJulgamentoOuDecisao.Arquivamento }.Contains(SituacaoPenalidadeValorID ?? 0) ? "block" : "none")};";


        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public string ObterAcaoRetorno()
        {
            switch (TipoProcesso)
            {
                case ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração:
                    return "FinalizarDecisaoAI";
                case ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento:
                case ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento_Para_Análise:
                    return "FinalizarDecisaoAtendimento";
                case ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo:
                case ETipoProcessoReuniaoConfiguradorPauta.Documento_do_Processo_ADM:
                    return "FinalizarDecisaoProcessoAdm";
                case ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica:
                    return "FinalizarDecisao";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

    }
}
