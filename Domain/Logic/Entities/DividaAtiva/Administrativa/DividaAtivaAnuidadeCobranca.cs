namespace Domain.Logic.Entities.DividaAtiva
{
    using Anuidade.Cobranca;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;
    using static System.DateTime;
    using System;
    using static System.String;
    public partial class DividaAtiva
    {
        public DividaAtiva(AnuidadeCobranca anuidadeCobranca, int usuarioID)
        {
            AnuidadeCobranca = anuidadeCobranca;
            ProcessoAdministrativoID = anuidadeCobranca.ProcessoAdministrativoID;
            DataRecebimento = Now;
            SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            FaseValorID = EFaseDividaAtiva.Administrativa;
            TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            ConfigurarCamposInsercao(usuarioID);

            foreach (var exercicio in anuidadeCobranca.ExerciciosAtivos)
                Anuidades.Add(new DividaAtivaAnuidade(exercicio, usuarioID));

            AdicionarHistorico(EAcaoDividaAtiva.Gerado, usuarioID);
        }

        public string ObterDescricaoParaMemoriaCalculoParaCobranca()
        {
            switch (TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return Join("<br />", AnuidadesAtivas.Select(x => x.ObterDescricaoParaMemoriaCalculo())) + $"<br>Total= {ObterValorTotalDevidoDasAnuidade():C}";
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return $"Auto de Infração Nº: <b>{ProcessoAdministrativo?.NumeroProtocoloFormatado}</b> <br /> Termo inicial: <b>{DividaAtivaAI?.DataTermoInicial.ToShortDateString()}</b>";
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return $"Termo nº <b>{TermoConfissaoRescindido?.NumeroTermo}</b> <br /> De um total de <b>{TermoConfissaoRescindido?.TotalParcelasOrigem}</b> parcelas <b>{TermoConfissaoRescindido?.ParcelasAtivas.Count()}</b> estão sendo cobradas.";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public string ObterDescricaoParaMemoriaCalculoParaPagamento()
        {
            return DividaAtivaCobrancaValida != null ?
                DividaAtivaCobrancaValida.ObterDescricaoParaMemoriaCalculo() :
                ObterDescricaoParaMemoriaCalculoParaCobranca();
        }

        internal decimal ObterValorTotalDevidoDasAnuidade()
        {
            return AnuidadesAtivas.Sum(x => x.ValorDevido);
        }

        internal void CancelarCancelarGuiasSemPagamentoAnuidade(int usuarioID)
        {
            foreach (var anuidade in AnuidadesAtivas)
            {
                anuidade.CancelarCancelarGuiasSemPagamentoAnuidade(usuarioID);
                if (anuidade.EhValido) continue;

                AdicionarMensagens(anuidade.ObterMensagens());
                EhValido = false;
            }
        }

        internal void EstadoValidoGerarDividaAnuidade()
        {
            EstadoValido();
            if (!EhValido) return;

            if (AnuidadeCobranca == null)
            {
                AdicionarQuebraDeRegra("A anuidade cobrança não foi informada!");
                return;
            }

            EstadoValidoInformacaoProcessoAnuidade(AnuidadeCobranca.ProfissionalSistema, AnuidadeCobranca.EmpresaSistema);
            if (!EhValido) return;

            if (AnuidadesAtivas.Any(x => x.AnuidadeProfissional == null && x.AnuidadeEmpresa == null))
            {
                AdicionarQuebraDeRegra("É necessário vincular a anuidade a ser cobrada!");
                return;
            }

            foreach (var anuidade in AnuidadesAtivas)
            {
                if (anuidade.EstadoValido()) continue;

                AdicionarMensagens(anuidade.ObterMensagens());
                EhValido = false;
            }
        }

        internal void ExecutarRotinaAposQuitacaoAnuidade(DateTime dataPagamento, int usuarioID) 
        {
            if (TipoProcessoValorID != ETipoProcessoDividaAtiva.Anuidade || DividaAtivaCobrancaValida == null || !DividaAtivaCobrancaValida.EstaPago()) return;

            var observacao = $"Dívida Ativa {ProcessoAdministrativo.NumeroProtocoloFormatado}";
            var valorPago = new decimal(0.01);

            foreach (var dividaAtivaAnuidade in AnuidadesAtivas)
            {
                if (!dividaAtivaAnuidade.ParcelasAtivas.Any())
                {
                    if (dividaAtivaAnuidade.AnuidadeProfissionalID.HasValue)
                    {
                        foreach (var anuidadeProfissionalParcela in dividaAtivaAnuidade.AnuidadeProfissional.ParcelasValidas)
                        {
                            anuidadeProfissionalParcela.BaixarManualPelaDividaAtiva(valorPago, dataPagamento, observacao, usuarioID);
                            if (anuidadeProfissionalParcela.EhValido) continue;

                            AdicionarQuebrasDeRegra(anuidadeProfissionalParcela.ObterMensagens());
                            return;
                        }

                        dividaAtivaAnuidade.AnuidadeProfissional.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
                    }
                    else if (dividaAtivaAnuidade.AnuidadeEmpresaID.HasValue)
                    {
                        foreach (var anuidadeEmpresaParcela in dividaAtivaAnuidade.AnuidadeEmpresa.ParcelasAtivas)
                        {
                            anuidadeEmpresaParcela.BaixarManualPelaDividaAtiva(valorPago, dataPagamento, observacao, usuarioID);
                            if (anuidadeEmpresaParcela.EhValido) continue;

                            AdicionarQuebrasDeRegra(anuidadeEmpresaParcela.ObterMensagens());
                            return;
                        }

                        dividaAtivaAnuidade.AnuidadeEmpresa.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
                    }

                    if (dividaAtivaAnuidade.AnuidadeProfissional?.ProfissionalSistema?.MotivoSituacaoValorID == EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                        dividaAtivaAnuidade.AnuidadeProfissional?.ProfissionalSistema.AtivarProfissional(usuarioID);

                    continue;
                }

                foreach (var parcelaRescindida in dividaAtivaAnuidade.ParcelasAtivas)
                {
                    if (parcelaRescindida.AnuidadeProfissionalParcelaID.HasValue)
                    {
                        parcelaRescindida.AnuidadeProfissionalParcela.BaixarManualPelaDividaAtiva(valorPago, dataPagamento, observacao, usuarioID);
                        if (parcelaRescindida.AnuidadeProfissionalParcela.EhValido) continue;

                        AdicionarQuebrasDeRegra(parcelaRescindida.AnuidadeProfissionalParcela.ObterMensagens());
                        return;
                    }

                    parcelaRescindida.AnuidadeEmpresaParcela.BaixarManualPelaDividaAtiva(valorPago, dataPagamento, observacao, usuarioID);
                    if (parcelaRescindida.AnuidadeEmpresaParcela.EhValido) continue;

                    AdicionarQuebrasDeRegra(parcelaRescindida.AnuidadeEmpresaParcela.ObterMensagens());
                    return;
                }

                if (dividaAtivaAnuidade.AnuidadeProfissional?.ProfissionalSistema?.MotivoSituacaoValorID == EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                    dividaAtivaAnuidade.AnuidadeProfissional?.ProfissionalSistema.AtivarProfissional(usuarioID);
                dividaAtivaAnuidade.AnuidadeProfissional?.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
                dividaAtivaAnuidade.AnuidadeEmpresa?.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
            }            
        }
    }
}