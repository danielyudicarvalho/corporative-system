namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using ConstantTypes;
    using Eleicao;
    using System.Linq;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;

    public partial class ProfissionalSistema
    {
        public IEnumerable<OpcaoLocalVotacao> OpcoesLocalVotacaoComSituacao(ESituacaoOpcaoLocalVotacao situacao) =>
            OpcoesLocalVotacao.Where(x => x.SituacaoValorID == situacao);


        public OpcaoLocalVotacao ObterUltimaOpcaoValidaPorCalendarioEleitoralID(int calendarioID)
        {
            return OpcoesLocalVotacao.LastOrDefault(x => x.SituacaoValorID == ESituacaoOpcaoLocalVotacao.ATIVO && x.LocalVotacao.CalendarioEleitoralID == calendarioID);
        }

        public void RealizarOpcaoLocalVotacao(int calendarioEleitoralID, int localVotacaoID, int usuarioID)
        {
            CancelarOpcoesPorCalendarioID(calendarioEleitoralID, usuarioID);
            AdicionarOpcaoLocalVotacao(localVotacaoID, usuarioID);
        }

        private void AdicionarOpcaoLocalVotacao(int localVotacaoID, int usuarioID)
        {
            var opcao = new OpcaoLocalVotacao(localVotacaoID, PessoaID, usuarioID);

            if (opcao.EstadoValido())
                OpcoesLocalVotacao.Add(opcao);
            else
            {
                AdicionarMensagens(opcao.ObterMensagens());
                EhValido = false;
            }
        }
        private void CancelarOpcoesPorCalendarioID(int calendarioEleitoralID, int usuarioID)
        {
            foreach (var opcao in OpcoesLocalVotacao.Where(x => x.LocalVotacao.CalendarioEleitoralID == calendarioEleitoralID && x.SituacaoValorID == ESituacaoOpcaoLocalVotacao.ATIVO))
                opcao.Cancelar(usuarioID);
        }
    }
}