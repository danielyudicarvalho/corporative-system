namespace Domain.Logic.Services.Tarefa
{
    using Commons.Util;
    using System.Linq;
    using System.Transactions;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    using ConstantTypes;
    public partial class TarefaService
    {
        public Tarefa Inteirar(Apontamento apontamento, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(apontamento.TarefaID);

            if (!tarefa.EhValido) return tarefa;

            tarefa.Inteirar(apontamento,usuarioLogado);

            if (!tarefa.EhValido) return tarefa;

            using (var transacao = new TransactionScope())
            {
                tarefa.EhValido = _repository.Atualizar(tarefa);

                if (tarefa.EhValido && apontamento.Anexos.Any())
                {
                    apontamento.Anexos.ForEach(x =>
                        x.PreencherCamposNomeChavePrimariaTabela(typeof(Apontamento).FullName, tarefa.UltimoApontamentoID ?? 0));
                    var anexo = anexoService.Inserir(apontamento.Anexos, nomeBanco, usuarioLogado);
                    if (!anexo.EhValido)
                        tarefa.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                }

                if (tarefa.EhValido)
                {
                    tarefa.AdicionarMensagem( tarefa.SituacaoValorID == ESituacaoTarefa.ENCERRADA ? "Ocorrência encerrada com sucesso." : "Interação cadastrada com sucesso.", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    tarefa.AdicionarQuebraDeRegra("Não foi possível salvar a interação da ocorrência!");
                    transacao.Dispose();
                }
            }

            return tarefa;

        }
    }
}