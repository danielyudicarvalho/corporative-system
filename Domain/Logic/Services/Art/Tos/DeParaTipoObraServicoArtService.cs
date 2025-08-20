namespace Domain.Logic.Services.Art.Tos
{
    using Architecture;
    using Commons.Util;
    using Entities.Art.Tos;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Art.Tos;
    using Interfaces.Service.Modules.Art.Tos;

    public class DeParaTipoObraServicoArtService : BaseService<TipoObraServicoArt>, IDeParaTipoObraServicoArtService
    {
        private readonly ITipoObraServicoArtRepository repository;

        public DeParaTipoObraServicoArtService(ITipoObraServicoArtRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public TipoObraServicoArt Informar(int tipoObraServicoID, int novoTipoObraServicoID, UsuarioLogado usuarioLogado)
        {
            var obraServico = ObterPorID(tipoObraServicoID);

            if (!obraServico.EhValido) return obraServico;

            var novaObraServico = ObterPorID(novoTipoObraServicoID);

            if (!novaObraServico.EhValido) return obraServico;

            obraServico.InformarDePara(novaObraServico, usuarioLogado.UsuarioID);

            if (!obraServico.EhValido) return obraServico;

            if (repository.Atualizar(obraServico))
                obraServico.AdicionarMensagem("De X Para informado com sucesso!", ETipoMensagem.SUCESSO);
            else
                obraServico.AdicionarQuebraDeRegra("Não foi possível informar o De X Para!");

            return obraServico;
        }

        public TipoObraServicoArt CancelarDePara(int tipoObraServicoArtID, UsuarioLogado usuarioLogado)
        {
            var tipoObraServicoArt = ObterPorID(tipoObraServicoArtID);
            if (!tipoObraServicoArt.EhValido) return tipoObraServicoArt;

            tipoObraServicoArt.CancelarDePara(usuarioLogado.UsuarioID);
            if (!tipoObraServicoArt.EhValido) return tipoObraServicoArt;

            tipoObraServicoArt.EhValido = repository.Atualizar(tipoObraServicoArt);
            tipoObraServicoArt.AdicionarMensagem(tipoObraServicoArt.EhValido ? "De x Para cancelado com sucesso!" : "Não foi possível cancelar o De x Para!", tipoObraServicoArt.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return tipoObraServicoArt;
        }

        private TipoObraServicoArt ObterPorID(int id)
        {
            var tipoObraServico = repository.ObterPorID(id);
            if (tipoObraServico != null) return tipoObraServico;

            tipoObraServico = new TipoObraServicoArt();
            tipoObraServico.AdicionarQuebraDeRegra("Não foi possível obter o item da Obra/Serviço!");
            return tipoObraServico;
        }
    }
}
