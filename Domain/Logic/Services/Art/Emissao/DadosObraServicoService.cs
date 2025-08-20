namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;

    public partial class EmissaoArtService
    {
        public Art InformarDadosObraServico(int artID, ObraServicoArt dadosObraServico, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            ConfigurarParaInformarDadosDaObraServico(dadosObraServico);
            art.InformarDadosObraServico(dadosObraServico, usuarioLogado);
            if (!art.EhValido) return art;

            if (_repository.AtualizarComExclusao(art))
                art.AdicionarMensagemDeSucesso($"{art.PassoAtualDescricao} informado com sucesso!");
            else
                art.AdicionarQuebraDeRegra($"Não foi possível informar {art.PassoAtualDescricao}!");

            return art;
        }

        private void ConfigurarParaInformarDadosDaObraServico(ObraServicoArt dadosObraServico)
        {
            dadosObraServico.FinalidadeArt = dadosObraServico.FinalidadeArtID.HasValue ? _finalidadeArtRepository.ObterPorID(dadosObraServico.FinalidadeArtID.Value) : null;

            if (!dadosObraServico.TipoAcaoInstitucionalValorID.HasValue || string.IsNullOrWhiteSpace(dadosObraServico.NumeroConvenio)) return;

            dadosObraServico.Convenio = _convenioRepository.ObterConvenioPorTipoENumero(dadosObraServico.TipoAcaoInstitucionalValorID.Value, dadosObraServico.NumeroConvenio);
        }
    }
}