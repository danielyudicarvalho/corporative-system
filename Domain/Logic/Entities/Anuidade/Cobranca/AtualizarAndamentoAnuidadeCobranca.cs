namespace Domain.Logic.Entities.Anuidade.Cobranca
{
    using ConstantTypes;
    using ConstantTypes.Anuidade.Cobranca;
    using System.Linq;
    using static System.DateTime;

    public partial class AnuidadeCobranca
    {
        internal void AtualizarNovaAcao(int usuarioID)
        {
            if (!new[]
            {
                ESituacaoAnuidadeCobranca.ARQUIVADA,
                ESituacaoAnuidadeCobranca.CANCELADA,
                ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
                ESituacaoAnuidadeCobranca.ENCERRADA,
                ESituacaoAnuidadeCobranca.EM_PAGAMENTO
            }.Contains(SituacaoValorID))
            {
                if ((UltimaAnuidadeCobrancaNotificacao?.ProcessoAdmDocumento.FoiAssinadoPorTodosUsuarios() ?? false)
                    && (!UltimaAnuidadeCobrancaNotificacao.ProcessoAdmPostagemID.HasValue || UltimaAnuidadeCobrancaNotificacao.Postagem.UltimoControlePostagem?.RelatorioPostagemID == null && !UltimaAnuidadeCobrancaNotificacao.Postagem.DataPublicacao.HasValue))
                {
                    AtualizarNovaAcao(ENovaAcaoAnuidadeCobranca.GerarAR, usuarioID);
                    return;
                }

                if (ObterDataRecebimentoAROuPublicacaoEmDiarioOficial().HasValue
                    && ObterDataRecebimentoAROuPublicacaoEmDiarioOficial().Value.AddDays(QtdDiasAcrescidoAR) < Today
                    && (!QuitouAlgumaAnuidadeEmCobranca() || ExisteParcelamentoVencidoParaAlgumaAnuidadeEmCobranca())
                    && !UltimaAnuidadeCobrancaDespachoID.HasValue)
                {
                    AtualizarNovaAcao(ENovaAcaoAnuidadeCobranca.Gerar_Despacho_de_Cancelamento, usuarioID);
                    return;
                }
            }

            if (NovaAcaoValorID.HasValue) AtualizarNovaAcao(null, usuarioID);
        }

        internal void AtualizarAndamento(int usuarioID)
        {
            if (QuitouAlgumaAnuidadeEmCobranca())
            {
                AtribuirSituacaoCriandoHistorico(ESituacaoAnuidadeCobranca.ENCERRADA, usuarioID);
                return;
            }

            if (ExisteParcelamentoEmDiaComPagamentoParaAlgumaAnuidadeEmCobranca())
            {
                AtribuirSituacaoCriandoHistorico(ESituacaoAnuidadeCobranca.EM_PAGAMENTO, usuarioID);
                return;
            }

            if (SituacaoValorID != ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA) return;

            if (UltimaAnuidadeCobrancaDespacho?.ProcessoAdmDocumento.FoiAssinadoPorTodosUsuarios() ?? false)
            {
                AtribuirSituacaoCriandoHistorico(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA, usuarioID);
                if (!EhValido) return;

                if (ProfissionalSistema != null)
                {
                    ProfissionalSistema.InativarCancelandoAnuidadesPosterioresCobranca(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, usuarioID, Exercicios.Max(e => e.Exercicio));
                    if (ProfissionalSistema.EhValido) return;

                    EhValido = false;
                    AdicionarMensagens(ProfissionalSistema.ObterMensagens());
                    return;
                }

                if (EmpresaSistema != null)
                {
                    EmpresaSistema.InativarCancelandoQuadrosAnuidadesPosterioresCobranca(EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, usuarioID, Exercicios.Max(e => e.Exercicio));
                    if (EmpresaSistema.EhValido) return;

                    EhValido = false;
                    AdicionarMensagens(EmpresaSistema.ObterMensagens());
                    return;
                }
            }

            if (UltimaAnuidadeCobrancaDespachoID.HasValue || UltimaAnuidadeCobrancaNotificacao?.ProcessoAdmDocumento == null || !UltimaAnuidadeCobrancaNotificacao.ProcessoAdmDocumento.FoiAssinadoPorTodosUsuarios()) return;
            
            AtribuirSituacaoCriandoHistorico(ESituacaoAnuidadeCobranca.ASSINADO, usuarioID);
            UltimaAnuidadeCobrancaNotificacao.CriarVinculoDePostagem(usuarioID);
            if (UltimaAnuidadeCobrancaNotificacao.EhValido) return;

            AdicionarMensagens(UltimaAnuidadeCobrancaNotificacao.ObterMensagens());
            EhValido = false;
        }

        private bool ExisteParcelamentoEmDiaComPagamentoParaAlgumaAnuidadeEmCobranca()
        {
            var parcelamentoEstaEmDiaComParcelasPagas = false;
            if (ProfissionalSistema != null)
                parcelamentoEstaEmDiaComParcelasPagas = ProfissionalSistema.AnuidadesProfissionalValidas.Any(ap => ExerciciosAtivos.Any(e => e.Exercicio == ap.Ano) && !ap.ExisteParcelamentoEmAtraso && ap.ParcelasValidas.Any(p => p.ParcelaEstaPaga));

            if (EmpresaSistema != null)
                parcelamentoEstaEmDiaComParcelasPagas = EmpresaSistema.AnuidadesEmpresaValidas.Any(ae => ExerciciosAtivos.Any(e => e.Exercicio == ae.Ano) && !ae.ExisteParcelamentoEmAtraso && ae.ParcelasAtivas.Any(p => p.ParcelaEstaPaga));

            return parcelamentoEstaEmDiaComParcelasPagas;
        }
    }
}