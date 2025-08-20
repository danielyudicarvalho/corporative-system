namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;

    public partial class EmissaoArtService
    {
        public Art AdicionarOuEditarContratanteMultiplaMensal(ContratanteArt contratante, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(contratante.ArtID, usuarioLogado);
            if (!art.EhValido) return art;

            contratante.ObraServicoArtMultiplaMensal.Convenio = string.IsNullOrWhiteSpace(contratante.ObraServicoArtMultiplaMensal?.NumeroConvenio) ? null : _convenioRepository.ObterConvenioPorTipoENumero(contratante.ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID ?? 0, contratante.ObraServicoArtMultiplaMensal.NumeroConvenio);
            art.AdicionarOuEditarContratanteMultiplaMensal(contratante, usuarioLogado);
            if (!art.EhValido) return art;

            var novoContratante = contratante.ContratanteArtID == 0;
            if (_repository.Atualizar(art))
                art.AdicionarMensagemDeSucesso($"Contratante {contratante.NomeContratante} {(novoContratante ? "adicionado" : "atualizado")} com sucesso!");
            else
                art.AdicionarQuebraDeRegra($"Não foi possível {(novoContratante ? "adicionar" : "atualizar")} o contratante {contratante.NomeContratante}!");

            return art;
        }

        public Art RemoverContratanteMultiplaMensal(int artID, int contratanteArtID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            art.RemoverContratanteMultiplaMensal(contratanteArtID, usuarioLogado);
            if (!art.EhValido) return art;

            var nomeContratante = art.ObterContratantePorID(contratanteArtID).NomeContratante;
            if (_repository.AtualizarComExclusao(art))
                art.AdicionarMensagemDeSucesso($"Contratante {nomeContratante} removido com sucesso!");
            else
                art.AdicionarQuebraDeRegra($"Não foi possível remover o contratante {nomeContratante}!");

            return art;
        }

        public Art InformarContratanteMultiplaMensal(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            art.InformarContratanteMultiplaMensal(usuarioLogado);
            if (!art.EhValido) return art;

            Atualizar(art);
            return art;
        }

        public Art AdicionarQuantidadeAtividadeContratanteMultiplaMensal(ContratanteArt contratante, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(contratante.ArtID, usuarioLogado);
            if (!art.EhValido) return art;

            art.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(contratante, usuarioLogado);
            if (!art.EhValido) return art;

            var nomeContratante = art.ObterContratantePorID(contratante.ContratanteArtID).NomeContratante;
            if (_repository.AtualizarComExclusao(art))
                art.AdicionarMensagemDeSucesso($"Quantidade adicionada com sucesso para o contratante {nomeContratante}!");
            else
                art.AdicionarQuebraDeRegra($"Não foi adicionar a quantidade para o contratante {nomeContratante}!");

            return art;
        }

        public Art InformarQuantidadeAtividadeMultiplaMensal(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            art.InformarQuantidadeAtividadeMultiplaMensal(usuarioLogado);
            if (!art.EhValido) return art;

            Atualizar(art);
            return art;
        }
    }
}