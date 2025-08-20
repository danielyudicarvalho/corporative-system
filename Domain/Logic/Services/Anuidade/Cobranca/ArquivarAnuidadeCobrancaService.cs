namespace Domain.Logic.Services.Anuidade.Cobranca
{
    using Commons.Util;
    using Entities.Anuidade.Cobranca;
    using Entities.Autenticacao;
    using System.Transactions;

    public partial class AnuidadeCobrancaService
    {
        public AnuidadeCobranca Arquivar(AnuidadeCobranca anuidadeCobrancaArquivar, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = EstadoValidoArquivar(anuidadeCobrancaArquivar, usuarioLogado);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            using (var transacao = new TransactionScope())
            {
                anuidadeCobranca.ProcessoAdministrativo.Descricao = anuidadeCobrancaArquivar.Justificativa;
                anuidadeCobranca.ProcessoAdministrativo.ProcessoMotivoID = anuidadeCobrancaArquivar.ProcessoMotivoID;
                anuidadeCobranca.ProcessoAdministrativo = _arquivarDesarquivarProcessoAdministrativoService.Arquivar(anuidadeCobranca.ProcessoAdministrativo, usuarioLogado);
                if (!anuidadeCobranca.ProcessoAdministrativo.EhValido)
                {
                    anuidadeCobranca.EhValido = false;
                    anuidadeCobranca.AdicionarMensagens(anuidadeCobranca.ProcessoAdministrativo.ObterMensagens());
                    return anuidadeCobranca;
                }

                anuidadeCobranca.Arquivar(anuidadeCobrancaArquivar.ProcessoMotivoID ?? 0, anuidadeCobrancaArquivar.Justificativa, usuarioLogado.UsuarioID);
                anuidadeCobranca.EhValido = _repository.Atualizar(anuidadeCobranca);
                if (anuidadeCobranca.EhValido) transacao.Complete();
            }

            anuidadeCobranca.AdicionarMensagem(anuidadeCobranca.EhValido ? "Cobrança arquivada com sucesso!" : "Não foi possível arquivar a cobrança!", anuidadeCobranca.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return anuidadeCobranca;
        }

        private AnuidadeCobranca EstadoValidoArquivar(AnuidadeCobranca anuidadeCobrancaArquivar, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = ObterPorIDVerificandoSePodeAcessarInformacao(anuidadeCobrancaArquivar.AnuidadeCobrancaID, usuarioLogado);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            anuidadeCobrancaArquivar.EstadoValidoArquivar();
            if (!anuidadeCobrancaArquivar.EhValido)
            {
                anuidadeCobranca.EhValido = false;
                anuidadeCobranca.AdicionarMensagens(anuidadeCobrancaArquivar.ObterMensagens());
                return anuidadeCobranca;
            }

            anuidadeCobranca.VerificaSePodeArquivar(usuarioLogado);
            return anuidadeCobranca;
        }
    }
}