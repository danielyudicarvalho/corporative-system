using System.Linq;
using System.Transactions;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;

namespace Domain.Logic.Services.Atendimento.Processo
{
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Atendimento;
    public partial class ProcessoAtendimentoService
    {
        public Processo ObterParaAutorizarRejeitarRelato(int processoID, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorID(processoID);

            if (!processo.EhValido) return processo;

            processo.VerificaSePodeAutorizarRelato(usuarioLogado.PessoaID);

            return processo;
        }

        public Processo AutorizarRelato(int processoID, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorID(processoID);

            if (!processo.EhValido) return processo;

            processo.AutorizarRelato(usuarioLogado.PessoaID, usuarioLogado.UsuarioID);

            if (!processo.EhValido) return processo;


            if (repository.Atualizar(processo))
                processo.AdicionarMensagemDeSucesso("Relato autorizado com sucesso!");
            else
                processo.AdicionarQuebraDeRegra("Não foi possível autorizar o relato!");

            return processo;
        }

        public Processo RejeitarRelato(int processoID, string motivo, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorID(processoID);

            if (!processo.EhValido) return processo;

            processo.RejeitarRelato(usuarioLogado.PessoaID, motivo, usuarioLogado.UsuarioID);

            if (!processo.EhValido) return processo;

            using (var scope = new TransactionScope())
            {
                var ehvalido = repository.Atualizar(processo);

                if (ehvalido)
                {
                    var areaPlenario = processo.AreasResponsaveisAtivas.Last(t => t.Historico.Any(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Rejeitado));
                    var historicoRejeitado = areaPlenario.Historico.Last(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Rejeitado);
                    var historicoRelato = areaPlenario.Historico.Last(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Relato && x.HistoricoRelatoAnteriorID == null);
                    var historicoAguardando = areaPlenario.Historico.Last(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Validação && x.HistoricoRelatoProximoID == null);

                    historicoAguardando.HistoricoRelatoProximoID = historicoRejeitado.HistoricoRelatoID;
                    historicoRejeitado.HistoricoRelatoProximoID = historicoRelato.HistoricoRelatoID;
                    historicoRelato.HistoricoRelatoAnteriorID = historicoRejeitado.HistoricoRelatoID;
                }

                if (ehvalido && repository.Atualizar(processo))
                {
                    processo.AdicionarMensagemDeSucesso("Relato rejeitado com sucesso!");
                    scope.Complete();
                }
                else
                {
                    processo.AdicionarQuebraDeRegra("Não foi possível rejeitar o relato!");
                    scope.Dispose();
                }
            }

            return processo;
        }
    }
}

