namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Art;
    using Atendimento;
    using ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Financeiro;
    public partial class ProfissionalSistema
    {
        public void VerificaSePodeEmitirArt()
        {
            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);
            VerificaSePossuiRNP();
            VerificaSePossuiAnuidadeEmAbertoPorTipo(ETipoAnuidade.Primeira_Anuidade);
            VerificaSePossuiAnuidadeEmAbertoPorTipo(ETipoAnuidade.Proporcional_de_Reabilitação);

            if (!EhValido) return;

            ValidarCadastro();
        }

        public bool ExisteArtAposterioriParaEfetuarSolicitacao()
        {
            return ObterArtAposterioriParaEfetuarSolicitacao().Any();
        }

        public List<Art> ObterArtAposterioriParaEfetuarSolicitacao()
        {
            return Arts.Where(a => a.EhAposteriori
                && !a.TituloFinanceiroID.HasValue
                && a.SituacaoValorID == ESituacaoART.CONCLUÍDA
                && !a.Excluido
                // não foi feita solicitacao de registro de a posteriori
                // ou nao tem nenhuma solicitacao de posteriori em possível processo
                && (!a.SolicitacoesItemArt.Any() || a.SolicitacoesItemArt.All(s => new[] { ESituacaoSolicitacao.CANCELADO, ESituacaoSolicitacao.PENDENTE }.Contains(s.Solicitacao.SituacaoValorID)) || a.SolicitacoesItemArt.Any(solicitacao => solicitacao.Solicitacao.Processo is ProcessoPessoaFisica processo && processo.Arts.Where(ap => ap.ArtID == a.ArtID).All(ar => ar.SituacaoValorID != ESituacaoArtProcessoPessoaFisica.ATIVA)))).ToList();
        }
    }
}