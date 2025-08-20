using Domain.Logic.ConstantTypes;
using System.Web.Mvc;

namespace Application.ViewModel.Reuniao.Votacao.ConsultaItemVotacao
{
    public class ResultadoConsultaItemVotacaoViewModel
    {
        public int ReuniaoVotacaoItemID { get; set; }
        public int ReuniaoVotacaoID { get; set; }

        public  int ReuniaoItemID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        public string OrdemCompleta { get; set; }
        public ESituacaoReuniaoVotacaoItem SituacaoValorID { get; set; }

        public ESituacaoReuniaoVotacao SituacaoVotacaoValorID { get; set; }

        [AllowHtml]
        public string Resumo { get; set; }

        public int? ProcessoAutoInfracaoID { get; set; }
        public int? ProcessoAtendimentoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }

    }
}
