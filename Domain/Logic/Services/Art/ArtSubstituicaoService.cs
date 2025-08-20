namespace Domain.Logic.Services.Art
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using Entities.Art;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Service.Modules.Art;
    using Interfaces.Service.Modules.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Autenticacao;
    public class ArtSubstituicaoService : BaseService<ArtSubstituicao>, IArtSubstituicaoService
    {
        private readonly IArtSubstituicaoRepository repository;
        private readonly IArtMotivoIndeferimentoSubstituicaoRepository artMotivoIndeferimentoSubstituicaoRepository;
        private readonly ITituloFinanceiroArtService tituloFinanceiroArtService;
        private readonly IConfiguracaoModuloRepository configuracaoModuloRepository;

        public ArtSubstituicaoService(IArtSubstituicaoRepository repository, IArtMotivoIndeferimentoSubstituicaoRepository artMotivoIndeferimentoSubstituicaoRepository,
            ITituloFinanceiroArtService tituloFinanceiroArtService, IConfiguracaoModuloRepository configuracaoModuloRepository) : base(repository)
        {
            this.repository = repository;
            this.artMotivoIndeferimentoSubstituicaoRepository = artMotivoIndeferimentoSubstituicaoRepository;
            this.tituloFinanceiroArtService = tituloFinanceiroArtService;
            this.configuracaoModuloRepository = configuracaoModuloRepository;
        }

        public Art GerarAnaliseDeSubstituicao(Art artSubstituicao, UsuarioLogado usuarioLogado)
        {
            if (!artSubstituicao.DevePorEmAnaliseASubstituicao())
            {
                artSubstituicao.AdicionarQuebraDeRegra($"A substituição da ART nº {artSubstituicao.Numero} não necessita de análise!");
                return artSubstituicao;
            }

            artSubstituicao.ArtSubstituida.AtualizarSituacao(ESituacaoART.EM_ANÁLISE, usuarioLogado.UsuarioID);
            artSubstituicao.AtualizarSituacao(ESituacaoART.AGUARDANDO_APROVAÇÃO, usuarioLogado.UsuarioID);
            artSubstituicao.ArtSubstituicao = new ArtSubstituicao(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO, usuarioLogado.UsuarioID);
            return artSubstituicao;
        }

        public ArtSubstituicao DeferirOuIndeferirSubstituicao(ArtSubstituicao artSubstituicao, UsuarioLogado usuarioLogado)
        {
            if (!artSubstituicao.EstadoValidoDeferirIndeferir()) return artSubstituicao;

            var analise = ObterParaAnalisar(artSubstituicao.ArtSubstituicaoID, usuarioLogado);
            if (!analise.EhValido)
            {
                artSubstituicao.AdicionarQuebrasDeRegra(analise.ObterMensagens());
                return artSubstituicao;
            }

            if (artSubstituicao.SituacaoAnaliseValorID == ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
            {
                analise.Deferir(usuarioLogado.UsuarioID);

                if (!analise.Art.ArtComplementarID.HasValue || analise.Art.ComplementarDeveGerarFinanceiro())
                {
                    analise.Art = tituloFinanceiroArtService.GerarTituloCalculandoDiferencaValor(analise.Art, usuarioLogado);

                    if (analise.Art.EhValido)
                        analise.Art.AtribuirSituacaoAtivaParaFinanceiro(usuarioLogado.UsuarioID, configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Receituário).ToList());

                    if (!analise.Art.EhValido)
                    {
                        analise.AdicionarQuebrasDeRegra(analise.Art.ObterMensagens());
                        return analise;
                    }
                }
            }
            else
            {

                var motivos = artMotivoIndeferimentoSubstituicaoRepository.ObterPorIds(artSubstituicao
                    .MotivosIndeferimento.Select(x => x.ArtMotivoIndeferimentoSubstituicaoID).ToList()).ToList();

                analise.Indeferir(motivos, usuarioLogado.UsuarioID);
            }

            if (repository.Atualizar(analise))
                analise.AdicionarMensagemDeSucesso($"{(artSubstituicao.SituacaoAnaliseValorID == ESituacaoAprovacaoSubstituicaoART.DEFERIDO ? "Deferimento" : "Indeferimento")} realizado com sucesso!");
            else
                analise.AdicionarQuebraDeRegra($"Não foi possível {(artSubstituicao.SituacaoAnaliseValorID == ESituacaoAprovacaoSubstituicaoART.DEFERIDO ? "deferir" : "indeferir")} a substituição!");

            return analise;
        }

        public ArtSubstituicao ObterParaAnalisar(int artSubstituicaoID, UsuarioLogado usuarioLogado)
        {
            var artSubstituicao = repository.ObterPorID(artSubstituicaoID);
            if (artSubstituicao == null)
            {
                artSubstituicao = new ArtSubstituicao { EhValido = false };
                artSubstituicao.AdicionarQuebraDeRegra("Não foi possível localizar a substituição da ART!");
            }
            else if (!artSubstituicao.PodeDeferirIndeferir)
                artSubstituicao.AdicionarQuebraDeRegra($"Não é possível realizar a análise pois a mesma já foi {artSubstituicao.SituacaoAnaliseValorID.Descricao()}!");
            else if (!usuarioLogado.EhFuncionarioDoCrea)
                artSubstituicao.AdicionarQuebraDeRegra("A análise da substituição só pode ser realizada pelo funcionário do CREA-MS!");

            return artSubstituicao;
        }

        public ArtSubstituicao ObterParaVisualizar(int artSubstituicaoID, UsuarioLogado usuarioLogado)
        {
            var artSubstituicao = repository.ObterPorID(artSubstituicaoID);
            if (artSubstituicao != null)
            {
                if (usuarioLogado.EhFuncionarioDoCrea || usuarioLogado.UsuarioID == artSubstituicao.UsuarioCadastroID) return artSubstituicao;

                artSubstituicao = new ArtSubstituicao();
                artSubstituicao.AdicionarQuebraDeRegra("Não é permitido visualizar a substituição de outro profissional!");
                return artSubstituicao;
            }

            artSubstituicao = new ArtSubstituicao();
            artSubstituicao.AdicionarQuebraDeRegra("Não foi possível localizar a substituição!");
            return artSubstituicao;
        }
    }
}