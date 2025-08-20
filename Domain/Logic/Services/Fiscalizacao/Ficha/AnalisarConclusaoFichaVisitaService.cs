namespace Domain.Logic.Services.Fiscalizacao.Ficha
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Collections.Generic;
    using ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;

    public partial class FichaVisitaService
    {
        public FichaVisita AnalisarConclusao(int fichaVisitaID, EBoleano aprovou, List<int> motivosIds, string justificativa, UsuarioLogado usuarioLogado)
        {
            var ficha = ObterFichaVisita(fichaVisitaID);

            if (aprovou < 0)
                ficha.AdicionarQuebraDeRegra("Informe a decisão!");

            if (!ficha.EhValido) return ficha;

            if (aprovou == EBoleano.SIM)
                ficha.AprovarConclusao(usuarioLogado.UsuarioID);
            else
                RejeitarConclusao(ficha, motivosIds, justificativa, usuarioLogado);

            if (!ficha.EhValido) return ficha;


            if (repository.Atualizar(ficha))
                ficha.AdicionarMensagemDeSucesso("Análise realizada com sucesso!");

            else
                ficha.AdicionarQuebraDeRegra("Não foi possível realizar a análise!");

            return ficha;
        }

        private void RejeitarConclusao(FichaVisita ficha, List<int> motivosIds, string justificativa, UsuarioLogado usuarioLogado)
        {
            if (string.IsNullOrEmpty(justificativa))
            {
                ficha.AdicionarQuebraDeRegra("Informe a justificativa!");
                return;
            }
            var motivos = new List<MotivoFiscalizacao>();

            foreach (int id in motivosIds)
            {
                var motivo = motivoFiscalizacaoRepository.ObterPorID(id);
                if (motivo != null)
                    motivos.Add(motivo);
            }

            if (motivosIds.Count == 0 || motivosIds.Count != motivos.Count)
            {
                ficha.AdicionarQuebraDeRegra("Informe o(s) motivo(s)!");
                return;
            }

            ficha.RejeitarConclusao(motivos, justificativa, usuarioLogado.UsuarioID);
        }
    }
}
