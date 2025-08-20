using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro
{
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Boleto
    {
        public Boleto()
        {
            BoletosResiduais = new List<Boleto>();
        }

        public int BoletoID { get; set; }
        public int BeneficiarioContaBancariaID { get; set; }
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataDocumento { get; set; }
        public int PagadorPessoaID { get; set; }
        public ECarteiraCobranca CarteiraCobrancaValorID { get; set; }
        public ESituacaoBoleto SituacaoValorID { get; set; }
        public string Mensagem { get; set; }
        public string MensagemCriteriosCobranca { get; set; }
        public bool GeradoManual { get; set; }
        public bool PermiteCancelar { get; set; }
        public int? RemessaID { get; set; }
        public int? BoletoOrigemResidualID { get; set; }

        public virtual Pessoa PagadorPessoa { get; set; }
        public virtual ContaBancaria BeneficiarioContaBancaria { get; set; }
        public virtual Remessa Remessa { get; set; }
        public virtual Boleto BoletoOrigemResidual { get; set; }
        public virtual ICollection<Guia> Guias { get; set; }
        public virtual ICollection<Boleto> BoletosResiduais { get; set; }

        public bool PodeGerarBoletoResidual => Guias.Any(x => x.SaldoGuia > 0)
            && SituacaoValorID == ESituacaoBoleto.PENDENTE && Guias.Any(g => g.Movimentos.Any(tm => tm.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO));

        public bool PodeCancelarBoletoResidual => Guias.Any(x => x.SaldoGuia > 0)
            && SituacaoValorID == ESituacaoBoleto.PENDENTE
                && Guias.Any(g => g.Movimentos.All(tm => tm.SituacaoValorID != ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))
                    && DataVencimento < DateTime.Today && BoletoOrigemResidualID.HasValue;

        public bool PermiteImpressaoBoleto
        {
            get
            {
                if (DataVencimento < DateTime.Now.Date)
                    return false;

                if (!Guias.Any(g => g.Titulo.Saldo > 0)) // sem saldo
                    return false;

                if (!Guias.Any(g => g.SaldoGuia > 0)) // sem saldo
                    return false;

                if (SituacaoValorID != ESituacaoBoleto.PENDENTE)
                    return false;

                if (Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO ||
                                    g.SituacaoValorID == ESituacaoGuia.SUBSTITUIDO))
                    return false;

                if (Guias.Any(g => g.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO ||
                                   g.Titulo.SituacaoValorID == ESituacaoTitulo.SUBSTITUÍDO))
                    return false;

                return true;
            }
        }

        public bool PodeCancelar
        {
            get
            {
                //////////////////////////////////////////////////////////////////////////////////////////
                // está na mesma sequencia do BoletoManualBusiness "private bool PodeCancelar(Boleto b)"
                //////////////////////////////////////////////////////////////////////////////////////////

                if (!GeradoManual)
                    return false;

                if (!PermiteCancelar)
                    return false;

                if (SituacaoValorID == ESituacaoBoleto.CANCELADO)
                    return false;

                if (SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO)
                    return false;

                if (new[] { ESituacaoBoleto.BAIXADO_AUTOMÁTICO, ESituacaoBoleto.BAIXADO_MANUAL, ESituacaoBoleto.BAIXADO_PELO_CONFEA, ESituacaoBoleto.BAIXADO_POR_SOLICITAÇÃO }.Contains(SituacaoValorID))
                    return false;

                if (Guias.Any(g => new[] { ESituacaoGuia.CANCELADO, ESituacaoGuia.SUBSTITUIDO }.Contains(g.SituacaoValorID)))
                    return false;

                if (Guias.Any(g => new[] { ESituacaoTitulo.CANCELADO, ESituacaoTitulo.SUBSTITUÍDO }.Contains(g.Titulo.SituacaoValorID)))
                    return false;

                return true;
            }
        }

        public bool PodeEmitirSegundaVia
        {
            get
            {
                if (Guias.All(x => x.SituacaoValorID != ESituacaoGuia.ATIVO)) return false;

                if (Guias.Any(x => new[]
               {
                    ETipoCriterioCobranca.ART_Cargo_ou_Função,
                    ETipoCriterioCobranca.ART_Equipe,
                    ETipoCriterioCobranca.ART_Coautoria,
                    ETipoCriterioCobranca.ART_Corresponsabilidade,
                    ETipoCriterioCobranca.ART_Substituição,
                    ETipoCriterioCobranca.ART_Vinculada,
                    ETipoCriterioCobranca.ART_Taxa_Mínima,
                    ETipoCriterioCobranca.ART_Obra_ou_Serviço,
                    ETipoCriterioCobranca.ART_Obra_ou_Serviço_de_Rotina_Por_Contrato
                }.Contains((ETipoCriterioCobranca)x.CriterioCobranca.TipoCriterioCobrancaID)))
                {
                    if (!Guias.First().Titulo.Arts.Any(t => t.EhAposteriori))
                    {
                        //AdicionarMensagem("Somente boletos de ARTs a posteriori podem emitir segunda via!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        return false;
                    }
                }

                if (SituacaoValorID == ESituacaoBoleto.PENDENTE && Guias.First().Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO && Guias.All(x => x.SituacaoValorID == ESituacaoGuia.ATIVO))
                {
                    // pode emitir segunda via
                }
                else
                {
                    //AdicionarMensagem("Para emitir segunda via: a situação das GUIAS tem que estar igual a ATIVA; " +
                    //                  "a situação do TÍTULO tem que estar igual a ATIVA; a situação do BOLETO tem que estar igual a PENDENTE.",
                    //                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return false;
                }

                if (DataVencimento.Date >= DateTime.Now.Date)
                {
                    //AdicionarMensagem("Não é possível emitir segunda via de um boleto que não está vencido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return false;
                }

                if (Guias.First().Titulo.Saldo <= 0)
                {
                    //AdicionarMensagem("O Título desse Boleto já foi baixado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return false;
                }

                if (Guias.First().Titulo.TotalParcelas == 1 &&
                    Guias.First().CriterioCobranca.AnoReferencia != DateTime.Now.Year &&
                    Guias.Any(x => new[] {
                        ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior,
                        ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico,
                        ETipoCriterioCobranca.Renegociação_Anuidade_PJ,
                        ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico,
                        ETipoCriterioCobranca.Anuidade_PF________Nível_Superior,
                        ETipoCriterioCobranca.Anuidade_PJ
                    }.Contains((ETipoCriterioCobranca)x.CriterioCobranca.TipoCriterioCobrancaID)))
                {
                    //AdicionarMensagem("Boleto de Anuidade fora do ano vigente não pode emitir segunda via! Deve gerar renegociação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return false;
                }

                if (Guias.Any(x => x.CriterioCobranca.AnoReferencia == DateTime.Now.Year && x.Boleto.Guias.Any(g => g.Titulo.TotalParcelas == 1)
                && new[]
                {
                    ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico,
                    ETipoCriterioCobranca.Anuidade_PF________Nível_Superior,
                    ETipoCriterioCobranca.Anuidade_PJ
                }.Contains((ETipoCriterioCobranca)x.CriterioCobranca.TipoCriterioCobrancaID)))
                {
                    // vencimento até essa data deve ser feito recalculo
                    var dataVencimentoLimiteAnuidade = new DateTime(DateTime.Now.Year, 03, 31);
                    if (DataVencimento.Date <= dataVencimentoLimiteAnuidade.Date)
                    {
                        //var msgErro = string.Format("Boleto de Anuidade (INTEGRAL) com vencimento até p dia {0} deve ser recalculado por outra funcionalidade!", dataVencimentoLimiteAnuidade.ToShortDateString());
                        //AdicionarMensagem(msgErro, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        return false;
                    }
                }

                return true;
            }
        }
    }
}
