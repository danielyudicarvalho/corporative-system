namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ;
    using System.Linq;

    public partial class EmissaoArtService
    {
        public Art InformarDeclaracoesEntidadeClasseLei(Art artDeclaracoesEntidadeClasseLeiTela, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artDeclaracoesEntidadeClasseLeiTela.ArtID, usuarioLogado);
            if (!art.EhValido) return art;

            var pessoaJuridicaContratante = art.Contratantes.Any() ? _pessoaRepository.ObterPorCpfCnpj(art.Contratantes.First().CpfCnpjContratante) as PessoaJuridica : null;
            artDeclaracoesEntidadeClasseLeiTela.EntidadeClasse = artDeclaracoesEntidadeClasseLeiTela.EntidadeClasseID.HasValue ? _entidadeClasseRepository.ObterPorID(artDeclaracoesEntidadeClasseLeiTela.EntidadeClasseID.Value) : null;
            art.InformarDeclaracoesEntidadeClasseLei(artDeclaracoesEntidadeClasseLeiTela, pessoaJuridicaContratante, usuarioLogado);
            if (!art.EhValido) return art;

            Atualizar(art);
            return art;
        }
    }
}