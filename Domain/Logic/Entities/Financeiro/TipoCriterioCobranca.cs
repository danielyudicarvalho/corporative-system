namespace Domain.Logic.Entities.Financeiro
{
    using Architecture;
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Cadastro;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using ConstantTypes.Processo.AutoInfracao;
    using RecuperacaoCredito;
    using System.Collections.Generic;
    using System.Linq;

    public class TipoCriterioCobranca : BaseEntity
    {
        public int TipoCriterioCobrancaID { get; set; }
        public string Descricao { get; set; }
        public ETipoPessoa TipoPessoaValorID { get; set; }
        public ETipoFormacaoCriterio? TipoFormacaoCriterioValorID { get; set; }
        public bool PodeGerarSegundaViaBoleto { get; set; }

        public virtual ICollection<CriterioCobranca> CriteriosCobranca { get; set; } = new List<CriterioCobranca>();

        public static ETipoCriterioCobrancaAnuidadeProfissional ObterTipoCriterioCobrancaAnuidadePessoaFisica(ETipoCriterioCobranca tipoCriterioCobrancaID)
        {
            ETipoCriterioCobrancaAnuidadeProfissional tipoCriterio = (ETipoCriterioCobrancaAnuidadeProfissional)tipoCriterioCobrancaID;

            if (new[] { ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior, ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior }.Contains(tipoCriterioCobrancaID))
                tipoCriterio = ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior;

            if (new[] { ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico, ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico }.Contains(tipoCriterioCobrancaID))
                tipoCriterio = ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico;

            return tipoCriterio;
        }

        public static ETipoCriterioCobrancaAnuidadeProfissional ObterTipoCriterioCobrancaAnuidadePessoaFisica(ENivelFormacao eNivelFormacao)
        {
            ETipoCriterioCobrancaAnuidadeProfissional tipoCriterio = ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior;

            if (eNivelFormacao == ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO)
                tipoCriterio = ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico;

            return tipoCriterio;
        }

        public ETipoCriterioCobranca ObterTipoCriterioCobrancaART(ETipoArt tipoArt, ETipoParticipacaoTecnica tipoParticipacaoTecnica)
        {
            ETipoCriterioCobranca tipoCriterioCobrancaID = 0;
            if (tipoArt == ETipoArt.OBRA_SERVIÇO)
            {
                switch (tipoParticipacaoTecnica)
                {
                    case ETipoParticipacaoTecnica.INDIVIDUAL:
                        tipoCriterioCobrancaID = ETipoCriterioCobranca.ART_Obra_ou_Serviço;
                        break;
                    case ETipoParticipacaoTecnica.COAUTOR:
                        tipoCriterioCobrancaID = ETipoCriterioCobranca.ART_Coautoria;
                        break;
                    case ETipoParticipacaoTecnica.COAUTORIA_VINCULADA:
                    case ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA:
                    case ETipoParticipacaoTecnica.EQUIPE_VINCULADA:
                        tipoCriterioCobrancaID = ETipoCriterioCobranca.ART_Vinculada;
                        break;
                    case ETipoParticipacaoTecnica.CORRESPONSABILIDADE:
                        tipoCriterioCobrancaID = ETipoCriterioCobranca.ART_Corresponsabilidade;
                        break;
                    case ETipoParticipacaoTecnica.EQUIPE:
                        tipoCriterioCobrancaID = ETipoCriterioCobranca.ART_Equipe;
                        break;
                }
            }
            else if (tipoArt == ETipoArt.CARGO__FUNÇÃO)
                tipoCriterioCobrancaID = ETipoCriterioCobranca.ART_Cargo_ou_Função;
            else
                tipoCriterioCobrancaID = ETipoCriterioCobranca.ART_Obra_ou_Serviço_de_Rotina_Por_Contrato;

            return tipoCriterioCobrancaID;
        }

        internal ETipoCriterioCobranca ObterTipoCriterioCobrancaParaGerarTituloFinanceiro(RecuperacaoCredito recuperacaoCredito)
        {
            switch (recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    return ObterTipoCriterioCobrancaAnuidadeParaGerarTituloFinanceiro(recuperacaoCredito);
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    return ObterTipoCriterioCobrancaDividaAtivaParaGerarTituloFinanceiro(recuperacaoCredito);
                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    return ObterTipoCriterioCobrancaProcessoAIParaGerarTituloFinanceiro(recuperacaoCredito);
            }

            return 0;
        }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }

        public void VerificaSePodeGerarSegundaViaBoleto()
        {
            if (PodeGerarSegundaViaBoleto) return;

            AdicionarQuebraDeRegra($"O tipo de critério de cobrança {Descricao} não permite geração de 2ª via de boleto!");
        }

        public override string ToString()
        {
            return Descricao;
        }

        private ETipoCriterioCobranca ObterTipoCriterioCobrancaDividaAtivaParaGerarTituloFinanceiro(RecuperacaoCredito recuperacaoCredito)
        {
            return recuperacaoCredito.DividasAtivasValidas.First().TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade ?
                ObterTipoCriterioCobrancaDividaAtivaAnuidadeParaGerarTituloFinanceiro(recuperacaoCredito) :
                ObterTipoCriterioCobrancaDividaAtivaProcessoAIParaGerarTituloFinanceiro(recuperacaoCredito);
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaDividaAtivaProcessoAIParaGerarTituloFinanceiro(RecuperacaoCredito recuperacaoCredito)
        {
            ETipoCriterioCobranca tipoCriterioCobranca = 0;
            switch (recuperacaoCredito.DividasAtivasValidas.First().FaseValorID)
            {
                case EFaseDividaAtiva.Administrativa:
                    if (recuperacaoCredito.DevedorEhPessoaFisica())
                        tipoCriterioCobranca = (ETipoCriterioCobranca)ETipoCriterioCobrancaDividaAtivaFaseAdministrativa.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
                    else
                        tipoCriterioCobranca = (ETipoCriterioCobranca)ETipoCriterioCobrancaDividaAtivaFaseAdministrativa.Dívida_Ativa_em_Fase_Administrativa_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
                    break;
                case EFaseDividaAtiva.Executiva:
                    if (recuperacaoCredito.DevedorEhPessoaFisica())
                        tipoCriterioCobranca = (ETipoCriterioCobranca)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
                    else
                        tipoCriterioCobranca = (ETipoCriterioCobranca)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
                    break;
            }

            return tipoCriterioCobranca;
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaDividaAtivaAnuidadeParaGerarTituloFinanceiro(RecuperacaoCredito recuperacaoCredito)
        {
            ETipoCriterioCobranca tipoCriterioCobranca = 0;
            switch (recuperacaoCredito.DividasAtivasValidas.First().FaseValorID)
            {
                case EFaseDividaAtiva.Administrativa:
                    if (recuperacaoCredito.DevedorEhPessoaFisica())
                        tipoCriterioCobranca = (ETipoCriterioCobranca)ETipoCriterioCobrancaDividaAtivaFaseAdministrativa.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________;
                    else
                        tipoCriterioCobranca = (ETipoCriterioCobranca)ETipoCriterioCobrancaDividaAtivaFaseAdministrativa.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________;
                    break;
                case EFaseDividaAtiva.Executiva:
                    if (recuperacaoCredito.DevedorEhPessoaFisica())
                        tipoCriterioCobranca = (ETipoCriterioCobranca)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PF_Tributária_____Anuidades_________;
                    else
                        tipoCriterioCobranca = (ETipoCriterioCobranca)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PJ_Tributária_____Anuidades_________;
                    break;
            }

            return tipoCriterioCobranca;
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaAnuidadeParaGerarTituloFinanceiro(RecuperacaoCredito recuperacaoCredito)
        {
            if (recuperacaoCredito.DevedorEhPessoaFisica()) return (ETipoCriterioCobranca)((ProfissionalSistema)recuperacaoCredito.Pessoa).TipoCriterioCobrancaAnuidadeRenegociacao;

            return (ETipoCriterioCobranca)ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ;
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaProcessoAIParaGerarTituloFinanceiro(RecuperacaoCredito recuperacaoCredito)
        {
            return (ETipoCriterioCobranca)(recuperacaoCredito.ProcessoAIPenalidade.ObterTipoCriterioCobrancaProcessoAutoInfracao((ESituacaoPenalidade)(recuperacaoCredito.ProcessoAISituacaoPenalidadeValorID ?? 0), recuperacaoCredito.Pessoa.ObterTipoPessoa()) ?? 0);
        }
    }
}