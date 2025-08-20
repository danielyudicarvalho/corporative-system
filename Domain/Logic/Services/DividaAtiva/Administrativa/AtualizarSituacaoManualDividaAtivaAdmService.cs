namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.Processo.Administrativo;
    using Entities.Processo.AutoInfracao;
    using System.Transactions;

    public partial class DividaAtivaAdmService
    {
        public DividaAtiva AtualizarSituacao(DividaAtiva dividaAtivaAtualizarSituacao, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaAtualizarSituacao.DividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeAtualizarSituacao();
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtivaAtualizarSituacao.ProcessoMotivo = _processoMotivoRepository.ObterPorID(dividaAtivaAtualizarSituacao.ProcessoMotivoID);
            dividaAtiva.EstadoValidoAtualizarSituacao(dividaAtivaAtualizarSituacao);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.AtualizarSituacaoManual(dividaAtivaAtualizarSituacao, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                dividaAtiva = AtualizarAndamentoProcessoAdministrativo(dividaAtiva, usuarioLogado);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                if (dividaAtiva.SituacaoValorID == ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                {
                    if (dividaAtiva.ProcessoAutoInfracao != null)
                    {
                        dividaAtiva = AtualizarProcessoAutoInfracao(dividaAtiva, usuarioLogado);
                        if (!dividaAtiva.EhValido) return dividaAtiva;
                    }
                }
                else if (dividaAtiva.SituacaoValorID != ESituacaoDividaAtiva.EXCLUÍDA)
                {
                    dividaAtiva = ArquivarProcessoAdministrativo(dividaAtiva, usuarioLogado);
                    if (!dividaAtiva.EhValido) return dividaAtiva;
                }

                dividaAtiva.EhValido = Repository.Atualizar(dividaAtiva);
                if (dividaAtiva.EhValido) transacao.Complete();
            }

            if (dividaAtiva.EhValido)
                dividaAtiva.AdicionarMensagemDeSucesso("Atualização da situação realizada com sucesso!");
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível atualizar a situação!");

            return dividaAtiva;
        }

        private DividaAtiva ArquivarProcessoAdministrativo(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var processoAdmArquivar = new ProcessoAdministrativo
            {
                Descricao = dividaAtiva.Descricao,
                ProcessoMotivoID = dividaAtiva.ProcessoMotivoID,
                ProcessoAdministrativoID = dividaAtiva.ProcessoAdministrativoID
            };
            dividaAtiva.ProcessoAdministrativo = _arquivarDesarquivarProcessoAdministrativoService.Arquivar(processoAdmArquivar, usuarioLogado);
            if (dividaAtiva.ProcessoAdministrativo.EhValido)
            {
                dividaAtiva.ProcessoAdministrativo.LimparMensagem();
                return dividaAtiva;
            }

            dividaAtiva.ProcessoAdministrativo.LimparMensagem(ETipoMensagem.SUCESSO);
            dividaAtiva.AdicionarQuebrasDeRegra(dividaAtiva.ProcessoAdministrativo.ObterMensagens());
            return dividaAtiva;

        }
        private DividaAtiva AtualizarAndamentoProcessoAdministrativo(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            dividaAtiva.ProcessoAdministrativo = _andamentoProcessoAdministrativoService.Atualizar(dividaAtiva.ProcessoAdministrativoID, dividaAtiva.ProcessoMotivo.Descricao, usuarioLogado);
            if (dividaAtiva.ProcessoAdministrativo.EhValido)
            {
                dividaAtiva.ProcessoAdministrativo.LimparMensagem();
                return dividaAtiva;
            }

            dividaAtiva.ProcessoAdministrativo.LimparMensagem(ETipoMensagem.SUCESSO);
            dividaAtiva.AdicionarQuebrasDeRegra(dividaAtiva.ProcessoAdministrativo.ObterMensagens());
            return dividaAtiva;
        }
        private DividaAtiva AtualizarProcessoAutoInfracao(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var processoAIAtualizarSituacao = new ProcessoAutoInfracao
            {
                SituacaoValorID = ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
                Justificativa = dividaAtiva.Descricao,
                ProcessoMotivoID = dividaAtiva.ProcessoMotivoID,
                ProcessoAutoInfracaoID = dividaAtiva.ProcessoAutoInfracaoID ?? 0
            };

            dividaAtiva.ProcessoAutoInfracao = _processoAutoInfracaoService.AtualizarSituacao(processoAIAtualizarSituacao, usuarioLogado);
            if (dividaAtiva.ProcessoAutoInfracao.EhValido)
            {
                dividaAtiva.ProcessoAutoInfracao.LimparMensagem();
                return dividaAtiva;
            }

            dividaAtiva.ProcessoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
            dividaAtiva.AdicionarQuebrasDeRegra(dividaAtiva.ProcessoAutoInfracao.ObterMensagens());
            return dividaAtiva;
        }
    }
}