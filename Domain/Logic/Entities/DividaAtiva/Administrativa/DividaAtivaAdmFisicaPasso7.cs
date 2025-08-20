namespace Domain.Logic.Entities.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using Financeiro;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DividaAtiva
    {
        public void InformarPagamento(ETipoCobrancaDividaAtiva tipoCobranca, Titulo titulo, int usuarioID)
        {
            var cobrancaPagamento = ObterCobrancaAtivaPorTipo(tipoCobranca);
            if (cobrancaPagamento == null)
            {
                AdicionarQuebraDeRegra($"{tipoCobranca.Descricao()} não foi informada!");
                return;
            }

            VerificaSeBoletoPodeSerVinculadoAoPagamentoDeDividaAtivaAdmFisica(titulo);
            if (!EhValido) return;

            cobrancaPagamento.InformarOuAtualizarPagamento(titulo, usuarioID);
            if (!cobrancaPagamento.EstadoValido())
            {
                AdicionarMensagens(cobrancaPagamento.ObterMensagens());
                EhValido = false;
                return;
            }

            foreach (var cobranca in CobrancasAtivas.Where(x => x.TipoCobrancaValorID != tipoCobranca && x.DividaAtivaCobrancaControlePagamentoValidoID.HasValue))
            {
                cobranca.ControlePagamentoValido.Cancelar(usuarioID);
                cobranca.AtribuirControlePagamentoValido(null);
            }

            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_7________Informações_de_Pagamento, usuarioID);
        }

        public void CancelarPagamentoFisico(int usuarioID)
        {
            if (!CobrancasAtivas.Any()) return;

            foreach (var cobranca in CobrancasAtivas.Where(x => x.DividaAtivaCobrancaControlePagamentoValidoID.HasValue))
            {
                cobranca.ControlePagamentoValido.Cancelar(usuarioID);
                cobranca.AtribuirControlePagamentoValido(null);
            }

            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_7________Informações_de_Pagamento, usuarioID);
        }

        public void VerificaSePodeInformarPagamento()
        {
            if (CobrancasAtivas.Any()) return;

            AdicionarQuebraDeRegra($"Para informar pagamento é necessário informar ao menos um dos seguintes passos: {EPassoDividaAtiva.Passo_3________Informações_da_Carta_de_Cobrança.Descricao()}, {EPassoDividaAtiva.Passo_4________Informações_da_CDA_____Certidão_de_Dívida_Ativa_________.Descricao()}, {EPassoDividaAtiva.Passo_5________Informações_do_CADIN.Descricao()}, {EPassoDividaAtiva.Passo_6________Informações_do_Protesto.Descricao()}.");
        }

        public void VerificaSeBoletoPodeSerVinculadoAoPagamentoDeDividaAtivaAdmFisica(Titulo titulo)
        {
            VerificaSeBoletoPodeSerVinculadoAoPagamentoDeDividaAtiva(titulo);

            if (ObterInteressado()?.CpfCnpj != titulo?.Pessoa?.CpfCnpj)
                AdicionarQuebraDeRegra($"O boleto informado não pertence ao interessado {ObterInteressado()}");

            if (titulo.EhParcelamento)
                AdicionarQuebraDeRegra("Não é permitido informar boletos de parcelamento!");
        }

        public void VerificaSeBoletoPodeSerVinculadoAoPagamentoDeDividaAtiva(Titulo titulo)
        {
            var tiposCriteriosAnuidade = new List<int>();
            var tiposCriteriosAI = new List<int>();

            if (titulo.TotalParcelas > titulo.GuiasAtivas.First().CriterioCobranca.QuantidadeMaximaParcelamento)
                AdicionarQuebraDeRegra($"Quantidade máxima de parcelamento é de {titulo.GuiasAtivas.First().CriterioCobranca.QuantidadeMaximaParcelamento}!");

            if (FaseValorID == EFaseDividaAtiva.Administrativa)
            {
                tiposCriteriosAnuidade.AddRange(new[]
                {
                    (int)ETipoCriterioCobrancaDividaAtivaFaseAdministrativa.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________,
                    (int)ETipoCriterioCobrancaDividaAtivaFaseAdministrativa.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________
                });
                tiposCriteriosAI.AddRange(new[]
                {
                    (int)ETipoCriterioCobrancaDividaAtivaFaseAdministrativa.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________,
                    (int)ETipoCriterioCobrancaDividaAtivaFaseAdministrativa.Dívida_Ativa_em_Fase_Administrativa_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________
                });
            }
            else
            {
                tiposCriteriosAnuidade.AddRange(new[]
                {
                    (int)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PF_Tributária_____Anuidades_________,
                    (int)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PJ_Tributária_____Anuidades_________
                });
                tiposCriteriosAI.AddRange(new[]
                {
                    (int)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________,
                    (int)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________
                });
            }

            switch (TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade when !tiposCriteriosAnuidade.Contains(titulo.TipoCriterioCobrancaID):
                    AdicionarQuebraDeRegra($"Somente boleto do tipo {string.Join(" ou ", tiposCriteriosAnuidade.Select(x => ((ETipoCriterioCobranca)x).Descricao()))} são aceitos para o processo!");
                    break;
                case ETipoProcessoDividaAtiva.Auto_de_infração when !tiposCriteriosAI.Contains(titulo.TipoCriterioCobrancaID):
                    AdicionarQuebraDeRegra($"Somente boleto do tipo {string.Join(" ou ", tiposCriteriosAI.Select(x => ((ETipoCriterioCobranca)x).Descricao()))} são aceitos para o processo!");
                    break;
            }
        }

        public DividaAtivaCobrancaControlePagamento ObterUltimoPagamentoAtivo()
        {
            return CobrancasAtivas.LastOrDefault(x => x.PossuiPagamentoAtivo())?.ControlePagamentoValido;
        }

        public DividaAtivaCobranca ObterUltimaCobrancaAtivaComPagamento()
        {
            return CobrancasAtivas.LastOrDefault(x => x.PossuiPagamentoAtivo());
        }

        public void VerificaSePodeConcluirInformacaoPagamento()
        {
            var ultimaCobrancaAtivaComPagamento = ObterUltimaCobrancaAtivaComPagamento();
            if (ultimaCobrancaAtivaComPagamento == null) return;

            VerificaSeBoletoPodeSerVinculadoAoPagamentoDeDividaAtivaAdmFisica(ultimaCobrancaAtivaComPagamento.ControlePagamentoValido.Pagamento.Titulo);
        }
    }
}