namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Fiscalizacao.DefesaRecurso;
    using System.Linq;

    public partial class ProcessoAutoInfracao
    {
        public void PodeApresentarRecurso(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado != null && usuarioLogado.UsuarioID != 0)
            {
                ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
                if (!ProcessoAdministrativo.EhValido)
                {
                    AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                    return;
                }

                if (!usuarioLogado.EhFuncionarioDoCrea)
                {
                    if ((usuarioLogado.EhProfissionalSistema && usuarioLogado.CPF != ObterAutuado().CpfCnpj) || (usuarioLogado.EhEmpresaSistema && usuarioLogado.CNPJ != ObterAutuado().CpfCnpj))
                    {
                        AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não pode apresentar recurso para processos de outros autuados!");
                        return;
                    }
                }
            }

            VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO);
            if (!EhValido) return;

            if (!JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Any())
                AdicionarQuebraDeRegra("Não é permitido apresentar recurso para processos sem julgamento!");
        }

        public void ApresentarRecurso(DefesaRecurso recurso, UsuarioLogado usuarioLogado)
        {
            var recursoJulgamento = new ProcessoAIRecurso
            {
                ProcessoAIInstanciaJulgadora = ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora,
                ProcessoAIInstanciaJulgadoraID = ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadoraID ?? 0,
                DefesaRecurso = recurso,
                DefesaRecursoID = recurso.DefesaRecursoID
            };

            AdicionarRecurso(recursoJulgamento, usuarioLogado.UsuarioID);
            if(!EhValido) return;

            AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO, EAcaoProcessoAutoInfracao.Recurso_Apresentado, usuarioLogado.UsuarioID);
        }
    }
}