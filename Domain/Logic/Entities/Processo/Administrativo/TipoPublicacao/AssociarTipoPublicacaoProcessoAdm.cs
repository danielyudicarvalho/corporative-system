namespace Domain.Logic.Entities.Processo.Administrativo
{
    using System.Linq;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using Autenticacao;
    using TipoPublicacao;
    using static System.DateTime;

    public partial class ProcessoAdministrativo
    {
        public void AssociarTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado)
        {
            processoAdmTipoPublicacao.DataCadastro = Now;
            processoAdmTipoPublicacao.SituacaoValorID = ESituacaoProcessoAdmTipoPublicacao.PENDENTE;
            processoAdmTipoPublicacao.UsuarioCadastroID = usuarioLogado.UsuarioID;
            processoAdmTipoPublicacao.AreaCadastro = AreaAtual;
            processoAdmTipoPublicacao.AreaCadastroID = AreaAtualID;
            processoAdmTipoPublicacao.ValidarAssociar(this, usuarioLogado);

            if (processoAdmTipoPublicacao.EhValido)
                TipoPublicacoes.Add(processoAdmTipoPublicacao);
            else
            {
                AdicionarMensagens(processoAdmTipoPublicacao.ObterMensagens());
                EhValido = false;
            }
        }

        public void VerificaSePodeAssociarOuAtivarTipoPublicacao(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!EhValido) return;

            VerificaSeFoiRecebido();
            if (!EhValido) return;

            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            if (!EhValido) return;

            if (NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Público________Externo)
                AdicionarQuebraDeRegra($"A associação de tipo de publicação só é permitida para processos de nível {ENivelAcessoProcessoAdministrativo.Público________Externo.Descricao()}!");
        }

        public void AtivarTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAssociarOuAtivarTipoPublicacao(usuarioLogado);
            if (!EhValido) return;

            if (TipoPublicacoes.All(x => x.TipoPublicacaoProcessoAdmID != processoAdmTipoPublicacao.TipoPublicacaoProcessoAdmID))
            {
                AdicionarQuebraDeRegra("Tipo de publicação não associada ao processo!");
                return;
            }

            if (TipoPublicacoesComSituacao(ESituacaoProcessoAdmTipoPublicacao.PENDENTE).All(x => x.TipoPublicacaoProcessoAdmID != processoAdmTipoPublicacao.TipoPublicacaoProcessoAdmID))
            {
                AdicionarQuebraDeRegra("Tipo de publicação não esta mais pendente!");
                return;
            }

            processoAdmTipoPublicacao = TipoPublicacoesComSituacao(ESituacaoProcessoAdmTipoPublicacao.PENDENTE).Last(x => x.TipoPublicacaoProcessoAdmID == processoAdmTipoPublicacao.TipoPublicacaoProcessoAdmID);
            if (processoAdmTipoPublicacao.AreaCadastroID != AreaAtualID)
            {
                AdicionarQuebraDeRegra($"Somente à área {processoAdmTipoPublicacao.AreaCadastro.Descricao} pode ativar o tipo de publicação {processoAdmTipoPublicacao.TipoPublicacaoProcessoAdm.Descricao}!");
                return;
            }

            processoAdmTipoPublicacao.Ativar(usuarioLogado.UsuarioID);
        }

        public void ExcluirTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado)
        {
            VerificaSeFoiRecebido();
            if (!EhValido) return;

            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            if (!EhValido) return;

            if (TipoPublicacoes.All(x => x.TipoPublicacaoProcessoAdmID != processoAdmTipoPublicacao.TipoPublicacaoProcessoAdmID))
            {
                AdicionarQuebraDeRegra("Tipo de publicação não associada ao processo!");
                return;
            }

            processoAdmTipoPublicacao = TipoPublicacoes.Last(x => x.TipoPublicacaoProcessoAdmID == processoAdmTipoPublicacao.TipoPublicacaoProcessoAdmID);
            if (processoAdmTipoPublicacao.AreaCadastroID != AreaAtualID)
            {
                AdicionarQuebraDeRegra($"Somente à área {processoAdmTipoPublicacao.AreaCadastro.Descricao} pode excluir o tipo de publicação {processoAdmTipoPublicacao.TipoPublicacaoProcessoAdm.Descricao}!");
                return;
            }

            processoAdmTipoPublicacao.Excluir(usuarioLogado.UsuarioID);
        }
    }
}