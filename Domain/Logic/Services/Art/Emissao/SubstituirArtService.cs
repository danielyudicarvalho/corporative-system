namespace Domain.Logic.Services.Art.Emissao
{
    using Commons.Util;
    using ConstantTypes.Art;
    using Entities.Art;
    using Entities.Autenticacao;
    using System.Transactions;

    public partial class EmissaoArtService
    {
        public Art Substituir(int artID, UsuarioLogado usuarioLogado)
        {
            //se ainda estiver pendente, cai direto para editar a substituta
            var substituta = ObterArtSubstituta(artID);
            if (substituta != null)
            {
                substituta.VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
                return substituta;
            }

            var artOriginal = ObterParaSubstituir(artID, usuarioLogado);
            VerificaSeArtNaoEhComplementar(artOriginal);

            if (!artOriginal.EhValido) return artOriginal;

            using (var transacao = new TransactionScope())
            {
                var artSubstituta = artOriginal.Substituir();
                artSubstituta.EhValido = _repository.Inserir(artSubstituta);

                if (artSubstituta.EhValido && artSubstituta.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL)
                {
                    artSubstituta.ClonarQuantidadeArtMultiplaMensal(artOriginal);
                    artSubstituta.EhValido = _repository.Atualizar(artSubstituta);
                }

                if (artSubstituta.EhValido)
                {
                    artSubstituta.AdicionarMensagem("Operação realizada com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                    artSubstituta.AdicionarMensagem("Erro ao incluir ART!", ETipoMensagem.ERRO);

                return artSubstituta;
            }
        }

        private Art ObterParaSubstituir(int artID, UsuarioLogado usuarioLogado)
        {
            var art = _repository.ObterPorID(artID);

            if (art != null)
                art.VerificaSePodeSerSubstituida(usuarioLogado.PessoaID);
            else
            {
                art = new Art();
                art.AdicionarQuebraDeRegra("Não foi possível obter ART!");
            }

            return art;
        }
        private Art ObterArtSubstituta(int artID)
        {
            return _repository.ObterArtSubstituta(artID);
        }
        private void VerificaSeArtNaoEhComplementar(Art art)
        {
            if (art.ArtComplementarID.HasValue) art.AdicionarQuebraDeRegra("Art complementar deve ser substituida por outra funcionalidade!");
        }
    }
}