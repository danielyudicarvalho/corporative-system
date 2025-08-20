namespace Domain.Logic.Entities.Anuidade.Cobranca
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Anuidade.Cobranca;
    using Poco.Cobranca;
    using System.Linq;
    using static System.DateTime;

    public partial class AnuidadeCobranca
    {
        public bool PodeGerarDespachoCancelamento()
        {
            return ProcessoAdministrativo != null
                   && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                   && ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue
                   && ObterDataRecebimentoAROuPublicacaoEmDiarioOficial().HasValue
                   && ObterDataRecebimentoAROuPublicacaoEmDiarioOficial().Value.AddDays(QtdDiasAcrescidoAR) < Today
                   && !new[] { ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA, ESituacaoAnuidadeCobranca.EM_DÍVIDA_ATIVA }.Contains(SituacaoValorID);
        }

        internal void VerificaSePodeGerarDespachoCancelamento(UsuarioLogado usuarioLogado)
        {
            ValidarExercicios();

            VerificaSeExisteAnuidadeEmRecuperacaoDeCredito();

            if (new[] { ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA, ESituacaoAnuidadeCobranca.EM_DÍVIDA_ATIVA }.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Não é permitido gerar Despacho de Cancelamento para cobranças com situação de {SituacaoValorID.Descricao()}!");

            if (QuitouAlgumaAnuidadeEmCobrancaOuNaoExisteParcelamentoVencidoParaAlgumaAnuidadeEmCobranca())
                AdicionarQuebraDeRegra("Somente é permitido gerar Despacho de Cancelamento para cobranças com as duas anuidades em aberto!");

            var dataRecebimentoAROuPublicacaoEmDiarioOficial = ObterDataRecebimentoAROuPublicacaoEmDiarioOficial();
            if (!dataRecebimentoAROuPublicacaoEmDiarioOficial.HasValue)
                AdicionarQuebraDeRegra("Somente é permitido gerar Despacho de Cancelamento para cobranças com recebimento do AR ou com Publicação em Diário Oficial!");
            else if (dataRecebimentoAROuPublicacaoEmDiarioOficial.Value.AddDays(QtdDiasAcrescidoAR) >= Today)
                AdicionarQuebraDeRegra($"Somente é permitido gerar Despacho de Cancelamento para cobranças à partir do dia {dataRecebimentoAROuPublicacaoEmDiarioOficial.Value.AddDays(QtdDiasAcrescidoAR).ToShortDateString()}!");

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            ProcessoAdministrativo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (ProcessoAdministrativo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
        }

        internal void GerarDespachoCancelamentoComHistorico(GerarDocumentoAnuidadeCobrancaPoco gerarDespachoCancelamentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobrancaDespachoCancelamento = new AnuidadeCobrancaDocumento
            {
                AnuidadeCobrancaID = AnuidadeCobrancaID,
                AnuidadeCobranca = this,
                TipoDocumentoValorID = ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade,
                ProcessoAdmDocumento = ProcessoAdministrativo.ObterUltimoDocumentoAtivo(),
                TipoAssinaturaDocumentoValorID = gerarDespachoCancelamentoAnuidadeCobrancaPoco.TipoAssinaturaDocumentoValorID,
                UsuarioAssinaturaID = gerarDespachoCancelamentoAnuidadeCobrancaPoco.UsuarioAssinaturaID,
                DataCadastro = Now,
                UsuarioCadastroID = usuarioLogado.UsuarioID
            };

            anuidadeCobrancaDespachoCancelamento.EstadoValido(gerarDespachoCancelamentoAnuidadeCobrancaPoco.UsuarioAssinatura, gerarDespachoCancelamentoAnuidadeCobrancaPoco.AreaCadastroID, usuarioLogado);
            if (anuidadeCobrancaDespachoCancelamento.EhValido)
            {
                Documentos.Add(anuidadeCobrancaDespachoCancelamento);
                UltimaAnuidadeCobrancaDespacho = anuidadeCobrancaDespachoCancelamento;
                SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
                CriarHistorico(usuarioLogado.UsuarioID);
                AtualizarUsuarioEDataDeAtualizacao(usuarioLogado.UsuarioID);
                return;
            }

            EhValido = false;
            AdicionarMensagens(anuidadeCobrancaDespachoCancelamento.ObterMensagens());
        }
    }
}