namespace Domain.Logic.Services.Art.Emissao
{
    using ConstantTypes.Art;
    using Entities.Art;
    using Entities.Autenticacao;
    using System.Transactions;

    public partial class EmissaoArtService
    {
        public Art Copiar(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterParaCopiar(artID, usuarioLogado);
            if (!art.EhValido) return art;

            var novaArt = art.Clone();

            //para a copia todos os dados do profisisonal devem ser os dados atuais
            novaArt.Profissional = art.Profissional;
            novaArt.Titulos.Clear();
            novaArt.ConfigurarCamposProfissional();

            if (novaArt.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL)
            {
                using (var transacao = new TransactionScope())
                {
                    novaArt.EhValido = _repository.Inserir(novaArt);
                    if (novaArt.EhValido)
                    {
                        novaArt.ClonarQuantidadeArtMultiplaMensal(art);
                        novaArt.EhValido = _repository.Atualizar(novaArt);

                        if (novaArt.EhValido) transacao.Complete();
                    }
                }
            }
            else
                novaArt.EhValido = _repository.Inserir(novaArt);

            if (novaArt.EhValido)
                novaArt.AdicionarMensagemDeSucesso("Operação realizada com sucesso!");
            else
                novaArt.AdicionarQuebraDeRegra("Erro ao incluir ART!");

            return novaArt;
        }

        private Art ObterParaCopiar(int artID, UsuarioLogado usuarioLogado)
        {
            var art = _repository.ObterPorID(artID);

            if (art == null)
            {
                art = new Art();
                art.AdicionarQuebraDeRegra("Não foi possível obter ART!");
                return art;
            }

            art.VerificaSePertenceAoProfissional(usuarioLogado.PessoaID);
            return art;
        }
    }
}