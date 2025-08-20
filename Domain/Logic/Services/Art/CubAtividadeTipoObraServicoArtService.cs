namespace Domain.Logic.Services.Art
{
    using Architecture;
    using Commons.Util;
    using Entities.Art.Cub;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Repository.Modules.Art.Cub;
    using Interfaces.Service.Modules.Art;
    using System.Collections.Generic;
    using System.Linq;

    public class CubAtividadeTipoObraServicoArtService : BaseService<CubAtividadeTipoObraServicoArt>, ICubAtividadeTipoObraServicoArtService
    {
        private new readonly ICubAtividadeTipoObraServicoArtRepository _repository;
        private readonly IAtividadeArtRepository _atividadeArtRepository;

        public CubAtividadeTipoObraServicoArtService(ICubAtividadeTipoObraServicoArtRepository repository, IAtividadeArtRepository atividadeArtRepository) : base(repository)
        {
            _repository = repository;
            _atividadeArtRepository = atividadeArtRepository;
        }

        public CubAtividadeTipoObraServicoArt InserirLista(List<CubAtividadeTipoObraServicoArt> lista, UsuarioLogado usuarioLogado)
        {
            var cub = new CubAtividadeTipoObraServicoArt();

            if (lista == null || !lista.Any())
            {
                cub.AdicionarQuebraDeRegra("Informe a Obra/Serviço!");
                return cub;
            }

            foreach (var cubAtividadeTipoObraServico in lista)
            {
                cubAtividadeTipoObraServico.ConfigurarCadastro(usuarioLogado.UsuarioID);

                if (!cubAtividadeTipoObraServico.EstadoValido())
                    return cubAtividadeTipoObraServico;

                cub = cubAtividadeTipoObraServico;

                if (!ValidarAtividade(ref cub))
                    return cub;
            }

            cub.EhValido = _repository.Inserir(lista);

            if (cub.EhValido)
                cub.AdicionarMensagem("Obras/Serviços associados com sucesso!", ETipoMensagem.SUCESSO);
            else
                cub.AdicionarQuebraDeRegra("Não foi possível associar as obras/serviços a atividade!");

            return cub;
        }

        public CubAtividadeTipoObraServicoArt Cancelar(int id, UsuarioLogado usuarioLogado)
        {
            var cub = _repository.ObterPorID(id);
            if (cub == null)
            {
                cub = new CubAtividadeTipoObraServicoArt();
                cub.AdicionarQuebraDeRegra("Item não encontrado!");
                return cub;
            }

            cub.Cancelar(usuarioLogado.UsuarioID);

            cub.EhValido = _repository.Atualizar(cub);

            if (cub.EhValido)
                cub.AdicionarMensagem("Associação CUB excluida com sucesso!", ETipoMensagem.SUCESSO);
            else
                cub.AdicionarQuebraDeRegra("Não foi possível excluir a associação do CUB!");

            return cub;
        }

        private bool ValidarAtividade(ref CubAtividadeTipoObraServicoArt cub)
        {
            var atividade = _atividadeArtRepository.ObterPorID(cub.AtividadeArtID);
            if (atividade == null)
            {
                cub.AdicionarQuebraDeRegra("Atividade não encontrada!");
                return cub.EhValido;
            }

            if (!atividade.PermiteAssociacaoAoCub())
            {
                cub.AdicionarMensagens(atividade.ObterMensagens());
                cub.EhValido = false;
            }

            if (_repository.ExisteAssociacaoAtivaParaAtividadeObraServico(cub.AtividadeArtID, cub.TipoObraServicoArtID, cub.TipoObraServicoComplementoArtID))
            {
                cub.AdicionarQuebraDeRegra("Já existe a obra/serviço cadastrada para esta atividade!");
            }

            return cub.EhValido;
        }
    }
}