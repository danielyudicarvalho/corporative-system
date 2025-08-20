namespace Domain.Logic.Entities.Anuidade.Cobranca
{
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Anuidade.Cobranca;
    using Poco.Cobranca;
    using System.Linq;
    using static System.DateTime;

    public partial class AnuidadeCobranca
    {
        public bool PodeGerarNotificacaoLancamento()
        {
            return !UltimaAnuidadeCobrancaDespachoID.HasValue
                && new[]
                {
                    ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO,
                    ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA,
                    ESituacaoAnuidadeCobranca.ASSINADO
                }.Contains(SituacaoValorID);
        }

        internal void VerificaSePodeGerarNotificacaoLancamento(UsuarioLogado usuarioLogado)
        {
            var situacaoPermitidas = new[] {
                ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO,
                ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA,
                ESituacaoAnuidadeCobranca.ASSINADO
            };
            if (!situacaoPermitidas.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Somente é permitido gerar Notificação de Lançamento para cobranças com as situações {string.Join(",", situacaoPermitidas.Select(x => x.Descricao()))}!");

            if (UltimaAnuidadeCobrancaDespachoID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido gerar Notificação de Lançamento quando a cobrança possuir Despacho de Cancelamento gerado!");

            ValidarExercicios();

            if (ProfissionalSistema != null)
            {
                ProfissionalSistema.PossuiEnderecoCorrespondenciaAtivo();
                if (!ProfissionalSistema.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(ProfissionalSistema.ObterMensagens());
                }

            }
            else if (EmpresaSistema != null)
            {
                EmpresaSistema.PossuiEnderecoCorrespondenciaAtivo();
                if (!EmpresaSistema.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(EmpresaSistema.ObterMensagens());
                }
            }

            if (QuitouAlgumaAnuidadeEmCobrancaOuNaoExisteParcelamentoVencidoParaAlgumaAnuidadeEmCobranca())
                AdicionarQuebraDeRegra("Somente é permitido gerar Notificação de Lançamento para cobranças com as duas anuidades em aberto!");

            VerificaSeExisteAnuidadeEmRecuperacaoDeCredito();

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            ProcessoAdministrativo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (ProcessoAdministrativo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
        }

        internal void GerarNotificacaoLancamentoComHistorico(Protocolo protocolo, GerarDocumentoAnuidadeCobrancaPoco gerarNotificacaoLancamentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobrancaNotificacao = new AnuidadeCobrancaDocumento
            {
                AnuidadeCobrancaID = AnuidadeCobrancaID,
                AnuidadeCobranca = this,
                Protocolo = protocolo,
                ProtocoloID = protocolo.ProtocoloID,
                TipoDocumentoValorID = ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade,
                ProcessoAdmDocumento = ProcessoAdministrativo.ObterUltimoDocumentoAtivo(),
                TipoAssinaturaDocumentoValorID = gerarNotificacaoLancamentoAnuidadeCobrancaPoco.TipoAssinaturaDocumentoValorID,
                UsuarioAssinaturaID = gerarNotificacaoLancamentoAnuidadeCobrancaPoco.UsuarioAssinaturaID,
                DataCadastro = Now,
                UsuarioCadastroID = usuarioLogado.UsuarioID
            };

            anuidadeCobrancaNotificacao.EstadoValido(gerarNotificacaoLancamentoAnuidadeCobrancaPoco.UsuarioAssinatura, gerarNotificacaoLancamentoAnuidadeCobrancaPoco.AreaCadastroID, usuarioLogado);
            if (anuidadeCobrancaNotificacao.EhValido)
            {
                Documentos.Add(anuidadeCobrancaNotificacao);
                UltimaAnuidadeCobrancaNotificacao = anuidadeCobrancaNotificacao;
                SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
                CriarHistorico(usuarioLogado.UsuarioID);
                AtualizarUsuarioEDataDeAtualizacao(usuarioLogado.UsuarioID);
                return;
            }

            EhValido = false;
            AdicionarMensagens(anuidadeCobrancaNotificacao.ObterMensagens());
        }
    }
}