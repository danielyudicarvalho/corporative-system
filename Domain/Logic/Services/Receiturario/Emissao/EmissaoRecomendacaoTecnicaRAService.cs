namespace Domain.Logic.Services.Receiturario
{
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Receituario;
    public partial class ReceitaAgronomicaService
    {
        public ReceitaAgronomica ObterParaInformaRecomendacaoTecnica(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            var receita = ObterParaEmissao(receitaAgronomicaID, usuarioLogado);

            if (!receita.EhValido) return receita;

            receita.ValidarPasso1();

            return receita;
        }

        public ReceitaAgronomica AdicionarRecomendacaoTecnica(ReceitaAgronomicaRecomendacaoTecnica recomendacao, UsuarioLogado usuarioLogado)
        {
            var receita = ObterParaInformaRecomendacaoTecnica(recomendacao.ReceitaAgronomicaID, usuarioLogado);

            if (!receita.EhValido) return receita;

            receita.AdicionarRecomendacao(recomendacao,usuarioLogado.PessoaID);

            if(!receita.EhValido) return receita;

            if (repository.Atualizar(receita))
                receita.AdicionarMensagemDeSucesso("Recomendação técnica cadastrada com sucesso.");
            else
                receita.AdicionarQuebraDeRegra("Não foi possivel inserir a recomendação técnica.");

            return receita;
        }

        public ReceitaAgronomica RemoverRecomendacaoTecnica(int receitaAgronomicaID, int recomendacaoTecnicaID, UsuarioLogado usuarioLogado)
        {
            var receita = ObterParaInformaRecomendacaoTecnica(receitaAgronomicaID, usuarioLogado);

            if (!receita.EhValido) return receita;

            receita.RemoverRecomendacao(recomendacaoTecnicaID, usuarioLogado.PessoaID);

            if (!receita.EhValido) return receita;

            if (repository.AtualizarComExclusao(receita))
                receita.AdicionarMensagemDeSucesso("Recomendação técnica removida com sucesso.");
            else
                receita.AdicionarQuebraDeRegra("Não foi possivel remover a recomendação técnica.");

            return receita;
        }

        public ReceitaAgronomica Passo2RecomendacaoTecnica(int receitaAgronomicaID, int localDescarteEmbalagemID, UsuarioLogado usuarioLogado)
        {
            var receita = ObterParaInformaRecomendacaoTecnica(receitaAgronomicaID, usuarioLogado);

            if (!receita.EhValido) return receita;

            receita.InformarLocalDeDescarte(localDescarteEmbalagemID, usuarioLogado.PessoaID);

            if (!receita.EhValido) return receita;

            if (repository.Atualizar(receita))
                receita.AdicionarMensagemDeSucesso("Receita salva com sucesso!");
            else
                receita.AdicionarQuebraDeRegra("Não foi possível salvar a receita!");

            return receita;
        }
    }
}