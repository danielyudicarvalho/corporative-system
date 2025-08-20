namespace Application.ViewModel.Diaria.Solicitacao.Passo
{
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.Linq;

    public class DiariaSolicitacaoMenuViewModel
    {
        public int DiariaSolicitacaoID { get; set; }
        public List<EAcaoDiariaSolicitacao> PassosJaCadastrados { get; set; } = new List<EAcaoDiariaSolicitacao>();
        public EPassoDiariaSolicitacao PassoAtual { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }

        public bool LiberarMenu(EPassoDiariaSolicitacao item)
        {
            switch (item)
            {
                case EPassoDiariaSolicitacao.Passo_1________Dados_Beneficiário:
                    return DiariaSolicitacaoID > 0;
                case EPassoDiariaSolicitacao.Passo_2________Tipo_da_Participação:
                    return PassosJaCadastrados.Any(p => p == EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário) && TipoParticipacaoValorID != ETipoParticipacao.Serviços_de_interesse_do_Sistema_CONFEA__CREA;
                case EPassoDiariaSolicitacao.Passo_3________Roteiro:
                    return PassosJaCadastrados.Any(p => p == EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação || p == EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário && TipoParticipacaoValorID == ETipoParticipacao.Serviços_de_interesse_do_Sistema_CONFEA__CREA);
                case EPassoDiariaSolicitacao.Passo_4________Complemento:
                    return PassosJaCadastrados.Any(p => p == EAcaoDiariaSolicitacao.Passo_3________Roteiro);
                case EPassoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação:
                    return PassosJaCadastrados.Any(p => p == EAcaoDiariaSolicitacao.Passo_4________Complemento);
                case EPassoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa:
                    return PassosJaCadastrados.Any(p => p == EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação);
            }

            return false;
        }
    }
}