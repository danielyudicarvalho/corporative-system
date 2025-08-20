namespace Domain.Logic.Services.Art
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Autenticacao;
    using Entities.Art;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Service.Modules.Art;
    using System.Collections.Generic;
    using System.Linq;

    public class AlterarSituacaoArtService : BaseService<Art>, IAlterarSituacaoArtService
    {
        private readonly IArtRepository repository;
        private readonly IConfiguracaoModuloRepository configuracaoModuloRepository;

        public AlterarSituacaoArtService(IArtRepository repository, IConfiguracaoModuloRepository configuracaoModuloRepository) : base(repository)
        {
            this.repository = repository;
            this.configuracaoModuloRepository = configuracaoModuloRepository;
        }

        public List<Mensagem> AlterarSituacaoAposPagamento(UsuarioLogado usuarioLogado)
        {
            var mensagem = new List<Mensagem>();
            var arts = repository.ObterArtsComPagamentoQueNaoExecutouRotina().ToList();

            if (!arts.Any())
            {
                mensagem.Add(new Mensagem("Não foi encontrada ART com pagamento!", ETipoMensagem.AVISO));
                return mensagem;
            }

            foreach (var art in arts)
            {
                art.AlteraSituacaoAposRecebimentoPorBaixaAutomaticaOuRetornoOnline(usuarioLogado.UsuarioID, configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Receituário).ToList());
                if (art.EhValido) continue;

                mensagem.AddRange(art.ObterMensagens());
            }

            mensagem.Add(repository.AtualizarTodos(arts) ? new Mensagem($"{arts.Count(x => x.EhValido)} ART's ativas com sucesso!", ETipoMensagem.SUCESSO) : new Mensagem($"Nao foi possível ativar as {arts.Count(x => x.EhValido)} ART's", ETipoMensagem.ERRO));
            return mensagem;
        }

        public Art AlterarSituacaoConcluidaPorFaltaDePagamento(int artID, UsuarioLogado usuarioLogado)
        {
            var art = repository.ObterPorID(artID);

            if (art == null)
            {
                art = new Art();
                art.AdicionarQuebraDeRegra("Art não encontrada!");
                return art;
            }

            art.AlterarSituacaoConcluidaPorFaltaDePagamento(usuarioLogado.UsuarioID);

            if (!art.EhValido) return art;

            if(repository.Atualizar(art))
                art.AdicionarMensagemDeSucesso($"A situação da ART foi alterada para {art.SituacaoValorID.Descricao()} com sucesso!");
            else
                art.AdicionarQuebraDeRegra("Não foi possível alterar a situação da art!");


            return art;
        }
    }
}