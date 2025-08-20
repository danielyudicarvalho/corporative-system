namespace Domain.Logic.Services.Anuidade.BaixaAnuidadeOutroCrea
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Anuidade;
    using Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class AprovarSolicitacaoBaixaAnuidadeService : BaseService<SolicitacaoBaixaAnuidade>, IAprovarSolicitacaoBaixaAnuidadeService, IAprovarSolicitacaoBaixaAnuidadeServiceTest
    {
        private new readonly ISolicitacaoBaixaAnuidadeRepository _repository;
        private readonly IAnuidadeProfissionalService _anuidadeProfissionalService;

        public AprovarSolicitacaoBaixaAnuidadeService(ISolicitacaoBaixaAnuidadeRepository repository, IAnuidadeProfissionalService anuidadeProfissionalService) : base(repository)
        {
            _repository = repository;
            _anuidadeProfissionalService = anuidadeProfissionalService;
        }

        public SolicitacaoBaixaAnuidade PodeDeferirOuIndeferirParcelasDaSolicitacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado)
        {
            solicitacaoBaixaAnuidade.VerificaSeEstaComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA);
            solicitacaoBaixaAnuidade.VerificaSePossuiParcelasAtivasComSituacao(ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO);
            if (usuarioLogado.EhFuncionarioDoCrea) return solicitacaoBaixaAnuidade;

            solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra("Somente o funcionário do CREA-MS pode realizar aprovação!");
            return solicitacaoBaixaAnuidade;
        }

        public SolicitacaoBaixaAnuidade DeferirOuIndeferirParcelasDaSolicitacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado)
        {
            var justificativa = solicitacaoBaixaAnuidade.Justificativa;
            var situacaoAprovacao = solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID;
            var parcelasJaPagas = solicitacaoBaixaAnuidade.ParcelasJaPagas;

            solicitacaoBaixaAnuidade = _repository.ObterPorID(solicitacaoBaixaAnuidade.SolicitacaoBaixaAnuidadeID);
            solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID = situacaoAprovacao;
            solicitacaoBaixaAnuidade.Justificativa = justificativa;
            solicitacaoBaixaAnuidade.ParcelasJaPagas = parcelasJaPagas;

            EstadoValidoAvaliarParcelasDaSolicitacao(solicitacaoBaixaAnuidade);
            if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;

            PodeDeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, usuarioLogado);
            if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;

            if (solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeAprovar.ARQUIVADA)
            {
                solicitacaoBaixaAnuidade.SituacaoValorID = ESituacaoSolicitacaoBaixaAnuidade.ARQUIVADA;
                solicitacaoBaixaAnuidade.Justificativa = solicitacaoBaixaAnuidade.Justificativa;
            }
            else
            {
                solicitacaoBaixaAnuidade.Justificativa = null;
                if (solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA
                    && solicitacaoBaixaAnuidade.ProfissionalSistema.AnuidadesProfissionalValidas.All(a => a.SolicitacaoBaixaAnuidadeID != solicitacaoBaixaAnuidade.SolicitacaoBaixaAnuidadeID))
                {
                    GerarAnuidadeProfissional(solicitacaoBaixaAnuidade, usuarioLogado);
                    if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;
                }

                DeferirOuIndeferirParcelasEBaixarParcelasAnuidade(solicitacaoBaixaAnuidade, solicitacaoBaixaAnuidade.ParcelasJaPagas, solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID.Value, solicitacaoBaixaAnuidade.Justificativa, usuarioLogado);
                if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;
            }

            solicitacaoBaixaAnuidade.DataAtualizacao = Now;
            solicitacaoBaixaAnuidade.UsuarioAtualizacaoID = usuarioLogado.UsuarioID;
            solicitacaoBaixaAnuidade.EhValido = _repository.Atualizar(solicitacaoBaixaAnuidade);
            if (solicitacaoBaixaAnuidade.EhValido)
            {
                var mensagemSucesso = solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeAprovar.ARQUIVADA ?
                    "Solicitação arquivada com sucesso!"
                    : $"A(s) parcela(s) {string.Join(",", solicitacaoBaixaAnuidade.ParcelasJaPagas)} foi(ram) {solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID.Descricao()} com sucesso!";
                solicitacaoBaixaAnuidade.AdicionarMensagem(mensagemSucesso, ETipoMensagem.SUCESSO);
            }
            else
                solicitacaoBaixaAnuidade.AdicionarMensagem($"Não foi possível {solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID.Descricao()} a solicitação!", ETipoMensagem.ERRO);

            return solicitacaoBaixaAnuidade;
        }

        /// <summary>
        /// Somente utilizar quando for testes
        /// </summary>
        /// <param name="solicitacaoBaixaAnuidade"></param>
        public SolicitacaoBaixaAnuidade PodeDeferirParcelasDaSolicitacaoTeste(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade)
        {
            PodeDeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade);
            return solicitacaoBaixaAnuidade;
        }

        private void EstadoValidoAvaliarParcelasDaSolicitacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade)
        {
            if (solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeAprovar.ARQUIVADA)
            {
                if (!string.IsNullOrWhiteSpace(solicitacaoBaixaAnuidade.Justificativa)) return;

                solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra($"Informe a justificativa quando a situação for {ESituacaoSolicitacaoBaixaAnuidadeAprovar.ARQUIVADA.Descricao()}!");
            }
            else
            {
                if (!solicitacaoBaixaAnuidade.ParcelasJaPagas.Any())
                    solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra("Informe as parcelas a serem deferidas/indeferidas!");

                if (!solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID.HasValue || solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID == 0)

                    solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra("Informe a situação!");

                if (solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeAprovar.INDEFERIDA
                    && string.IsNullOrWhiteSpace(solicitacaoBaixaAnuidade.Justificativa))
                    solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra($"Informe a justificativa quando a situação for {ESituacaoSolicitacaoBaixaAnuidadeAprovar.INDEFERIDA.Descricao()}!");

                if (solicitacaoBaixaAnuidade.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                    PodeDeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade);
            }
        }
        private void PodeDeferirParcelasDaSolicitacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade)
        {
            var anuidadeProfissional = new AnuidadeProfissional();
            anuidadeProfissional.VerificaSeAnuidadesPodemSerCanceladasAoDeferir(solicitacaoBaixaAnuidade);
            anuidadeProfissional.VerificaSeAnuidadesSaoDeRenegociacao(solicitacaoBaixaAnuidade);
            if (anuidadeProfissional.EhValido) return;

            solicitacaoBaixaAnuidade.EhValido = false;
            solicitacaoBaixaAnuidade.AdicionarMensagens(anuidadeProfissional.ObterMensagens());
        }
        private void GerarAnuidadeProfissional(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado)
        {
            foreach (var anuidadeProfissional in solicitacaoBaixaAnuidade.ProfissionalSistema.AnuidadesProfissionalValidas.Where(a => solicitacaoBaixaAnuidade.Anos.Any(ano => ano.Ano == a.Ano)))
            {
                anuidadeProfissional.Cancelar(usuarioLogado.UsuarioID);
                if (anuidadeProfissional.TituloID.HasValue)
                {
                    anuidadeProfissional.Titulo.Cancelar(usuarioLogado.UsuarioID);
                    if (!anuidadeProfissional.Titulo.EhValido)
                    {
                        solicitacaoBaixaAnuidade.EhValido = false;
                        solicitacaoBaixaAnuidade.AdicionarMensagens(anuidadeProfissional.Titulo.ObterMensagens());
                    }
                }
                if (anuidadeProfissional.EhValido) continue;

                solicitacaoBaixaAnuidade.EhValido = false;
                solicitacaoBaixaAnuidade.AdicionarMensagens(anuidadeProfissional.ObterMensagens());
            }

            if (!solicitacaoBaixaAnuidade.EhValido) return;

            var anuidades = _anuidadeProfissionalService.MontarAnuidadesSolicitacaoBaixaAnuidade(solicitacaoBaixaAnuidade, usuarioLogado);

            if (!anuidades.Any() || anuidades.Count != solicitacaoBaixaAnuidade.Anos.Count)
            {
                solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra($"Não foi possível gerar a(s) anuidade(s) de {string.Join(",", solicitacaoBaixaAnuidade.Anos.Select(a => a.Ano))}!");
                return;
            }

            anuidades.ForEach(a => { solicitacaoBaixaAnuidade.Anuidades.Add(a); });
        }
        private void DeferirOuIndeferirParcelasEBaixarParcelasAnuidade(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, List<int> parcelasJaPagas, ESituacaoSolicitacaoBaixaAnuidadeAprovar situacaoAprovacao, string justificativa, UsuarioLogado usuarioLogado)
        {
            foreach (var parcela in solicitacaoBaixaAnuidade.ParcelasValidas.Where(p => parcelasJaPagas.Any(x => x == p.NumeroParcela)))
            {
                parcela.UsuarioLogado = usuarioLogado;
                switch (situacaoAprovacao)
                {
                    case ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA:
                        parcela.Deferir();
                        break;
                    case ESituacaoSolicitacaoBaixaAnuidadeAprovar.INDEFERIDA:
                        parcela.Indeferir(justificativa);
                        break;
                }
                if (parcela.EhValido) continue;

                solicitacaoBaixaAnuidade.EhValido = false;
                solicitacaoBaixaAnuidade.AdicionarMensagens(parcela.ObterMensagens());
            }
        }
    }
}