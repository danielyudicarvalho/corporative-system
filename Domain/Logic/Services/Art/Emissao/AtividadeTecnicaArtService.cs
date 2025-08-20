namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;
    public partial class EmissaoArtService
    {
        public Art AdicionarAtividade(AtividadeTecnicaArt atividade, UsuarioLogado usuarioLogado)
        {
            var artBD = ObterArtPendenteParaEmissao(atividade.ArtID, usuarioLogado);

            if (!artBD.EhValido) return artBD;

            ConfigurarNivelAtividadeUnidade(ref atividade);
            ConfigurarTOS(ref atividade);
            ConfiguraCUB(ref atividade);

            artBD.AdicionarAtividadeTecnica(atividade, usuarioLogado.UsuarioID);

            if (!artBD.EhValido) return artBD;

            Atualizar(artBD);

            return artBD;
        }
        public Art EditarAtividade(AtividadeTecnicaArt atividade, UsuarioLogado usuarioLogado)
        {
            var artBD = ObterArtPendenteParaEmissao(atividade.ArtID, usuarioLogado);

            if (!artBD.EhValido) return artBD;

            ConfigurarNivelAtividadeUnidade(ref atividade);
            ConfigurarTOS(ref atividade);
            ConfiguraCUB(ref atividade);

            artBD.EditarAtividadeTecnica(atividade, usuarioLogado.UsuarioID);

            if (!artBD.EhValido) return artBD;

            Atualizar(artBD);

            return artBD;
        }
        public Art ExcluirAtividade(int artID, int atividadeTecnicaArtID, UsuarioLogado usuarioLogado)
        {
            var artBD = ObterArtPendenteParaEmissao(artID, usuarioLogado);

            if (!artBD.EhValido) return artBD;

            artBD.ExcluirAtividadeTecnica(atividadeTecnicaArtID, usuarioLogado.UsuarioID);

            if (!artBD.EhValido) return artBD;

            if (_repository.AtualizarComExclusao(artBD))
                artBD.AdicionarMensagemDeSucesso("Atividade técnica removida com sucesso!");
            else
                artBD.AdicionarQuebraDeRegra("Não foi possível remover atividade técnica!");

            return artBD;
        }
        public Art ValidarAtividadeTecnica(int artID, UsuarioLogado usuarioLogado)
        {
            var artBD = ObterArtPendenteParaEmissao(artID, usuarioLogado);
            if (!artBD.EhValido) return artBD;

            artBD.EstadoValidoAtividadeTecnica(referenciaCalculoCubRepository.ObterUltimaReferenciaAtiva());
            return artBD;
        }
        private void ConfigurarTOS(ref AtividadeTecnicaArt atividade)
        {
            var tipoObraServicoArt = tipoObraServicoArtRepository.ObterPorID(atividade?.TipoObraServicoArtID ?? 0);

            if (tipoObraServicoArt == null) return;

            if (tipoObraServicoArt.TipoObraServicoArtPaiID.HasValue)
            {
                atividade.TipoObraServicoArtID = tipoObraServicoArt.TipoObraServicoArtPaiID.Value;
                atividade.TipoObraServicoArt = tipoObraServicoArt.TipoObraServicoArtPai;
                atividade.TipoObraServicoComplementoArtID = tipoObraServicoArt.TipoObraServicoArtID;
                atividade.TipoObraServicoArtComplemento = tipoObraServicoArt;
            }
            else
                atividade.TipoObraServicoArt = tipoObraServicoArt;
        }
        private void ConfiguraCUB(ref AtividadeTecnicaArt atividade)
        {
            var cub = cubRepository.ObterCubAtividadeTipoObraServicoArtAtivo(
                atividade.AtividadeArtID, atividade.TipoObraServicoArtID ?? 0, atividade.TipoObraServicoComplementoArtID);

            if (cub == null) return;

            atividade.CubAtividadeTipoObraServicoArtID = cub.CubAtividadeTipoObraServicoArtID;
        }
        private void ConfigurarNivelAtividadeUnidade(ref AtividadeTecnicaArt atividade)
        {
            atividade.AtividadeArt = atividadeArtRepository.ObterPorID(atividade.AtividadeArtID);
            atividade.UnidadeMedidaAtividadeArt = unidadeAtividadeArtRepository.ObterPorID(atividade.UnidadeMedidaAtividadeArtID);

            if (!atividade.NivelOperacaoArtID.HasValue) return;
            atividade.NivelOperacaoArt = nivelOperacaoArtRepository.ObterPorID(atividade.NivelOperacaoArtID);
        }
    }
}
