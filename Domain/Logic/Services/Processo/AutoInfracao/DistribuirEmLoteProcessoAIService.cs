namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Distribuicao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Service.Modules.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class DistribuirEmLoteProcessoAIService : BaseService<ProcessoAIDistribuicaoLote>, IDistribuirEmLoteProcessoAIService
    {
        private readonly IProcessoAIDistribuicaoLoteRepository repository;
        private readonly IProcessoAutoInfracaoRepository processoAutoInfracaoRepository;
        private readonly IProfissionalSistemaRepository profissionalSistemaRepository;
        private readonly IProcessoAIInstanciaJulgadoraRepository instanciaJulgadoraRepository;
        private readonly IProcessoAutoInfracaoService processoAutoInfracaoService;
        public DistribuirEmLoteProcessoAIService(IProcessoAIDistribuicaoLoteRepository repository, IProcessoAutoInfracaoRepository processoAutoInfracaoRepository, IProfissionalSistemaRepository profissionalSistemaRepository, IProcessoAIInstanciaJulgadoraRepository instanciaJulgadoraRepository, IProcessoAutoInfracaoService processoAutoInfracaoService) : base(repository)
        {
            this.repository = repository;
            this.processoAutoInfracaoRepository = processoAutoInfracaoRepository;
            this.profissionalSistemaRepository = profissionalSistemaRepository;
            this.instanciaJulgadoraRepository = instanciaJulgadoraRepository;
            this.processoAutoInfracaoService = processoAutoInfracaoService;
        }

        public ProcessoAIDistribuicaoLote GerarLote(ProcessoAIDistribuicaoLote distribuicaoLote, UsuarioLogado usuarioLogado)
        {
            ValidarTipoDistribuicaoEInstanciaJulgador(distribuicaoLote);
            if (!distribuicaoLote.EhValido) return distribuicaoLote;

            if (repository.ExisteDistribuicaoAguardandoProcessamento(distribuicaoLote.TipoDistribuicaoValorID, distribuicaoLote.ProcessoAIInstanciaJulgadoraID, distribuicaoLote.NivelInstanciaValorID, distribuicaoLote.SituacaoProcessoAIValorID, distribuicaoLote.ProfissionalPessoaID, usuarioLogado.UsuarioID))
            {
                distribuicaoLote.AdicionarQuebraDeRegra($"Já existe uma distribuição aguardando processamento para esta situação {distribuicaoLote.SituacaoProcessoAIValorID.Descricao()}!");
                return distribuicaoLote;
            }

            var processos = distribuicaoLote.TipoDistribuicaoValorID == ETipoDistribuicao.Relato ?
                processoAutoInfracaoRepository.ObterProcessosParaDistribuicaoEmLote(distribuicaoLote.ProcessoAIInstanciaJulgadoraID, distribuicaoLote.NivelInstanciaValorID, distribuicaoLote.SituacaoProcessoAIValorID, distribuicaoLote.EhSomenteComInstrucao, distribuicaoLote.TipoProcessoProcessoAIValorID, distribuicaoLote.ProfissionalPessoaID).ToList() :
                processoAutoInfracaoRepository.ObterProcessosParaInstrucaoTecnicaEmLote(distribuicaoLote.ProcessoAIInstanciaJulgadoraID, distribuicaoLote.NivelInstanciaValorID, distribuicaoLote.SituacaoProcessoAIValorID, distribuicaoLote.TipoProcessoProcessoAIValorID, distribuicaoLote.ProfissionalPessoaID).ToList();

            if (!processos.Any())
            {
                distribuicaoLote.AdicionarQuebraDeRegra($"Não foram encontrados processos AI para esta situação {distribuicaoLote.SituacaoProcessoAIValorID.Descricao()}!");
                return distribuicaoLote;
            }

            var profissionais = distribuicaoLote.TipoDistribuicaoValorID == ETipoDistribuicao.Relato ?
                profissionalSistemaRepository.ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(distribuicaoLote.ProcessoAIInstanciaJulgadoraID, distribuicaoLote.ProfissionalPessoaID ?? 0).ToList() :
                profissionalSistemaRepository.ObterAnalistasTecnicosQuePodemRelatarInstrucaoTecnicaPelaInstanciaJulgadoraExcetoProfissionalPessoaID(distribuicaoLote.ProcessoAIInstanciaJulgadoraID, distribuicaoLote.ProfissionalPessoaID ?? 0).ToList();

            if (!profissionais.Any())
            {
                distribuicaoLote.AdicionarQuebraDeRegra($"Não foi encontrado nenhum conselheiro/analista para Instância Informada {distribuicaoLote.NivelInstanciaValorID.Descricao()}");
                return distribuicaoLote;
            }

            return GerarNovoLoteParaDistribuicao(distribuicaoLote, usuarioLogado, processos, profissionais);
        }

        public ProcessoAIDistribuicaoLote ProcessarDistribuicao(int processoAIDistribuicaoLoteID, UsuarioLogado usuarioLogado)
        {
            return GerarDistribuicao(repository.ObterPorID(processoAIDistribuicaoLoteID), usuarioLogado);
        }

        private void ValidarTipoDistribuicaoEInstanciaJulgador(ProcessoAIDistribuicaoLote distribuicaoLote)
        {
            distribuicaoLote.InstanciaJulgadora = instanciaJulgadoraRepository.ObterPorID(distribuicaoLote.ProcessoAIInstanciaJulgadoraID);
            distribuicaoLote.VerificaSeOTipoDaDistribuicaoFoiInformada();
            distribuicaoLote.VerificaSeInstanciaJulgadoraFoiInformadaESeNaoEhPlenario();
        }
        private ProcessoAIDistribuicaoLote GerarNovoLoteParaDistribuicao(ProcessoAIDistribuicaoLote distribuicaoLote, UsuarioLogado usuarioLogado, List<ProcessoAutoInfracao> processos, List<ProfissionalSistema> profissionais)
        {
            var novaDistribuicao = new ProcessoAIDistribuicaoLote(distribuicaoLote.TipoDistribuicaoValorID, distribuicaoLote.InstanciaJulgadora, distribuicaoLote.NivelInstanciaValorID, distribuicaoLote.SituacaoProcessoAIValorID, distribuicaoLote.TipoProcessoProcessoAIValorID, distribuicaoLote.ProfissionalPessoaID, usuarioLogado.UsuarioID);

            foreach (var processoAI in processos)
                novaDistribuicao.AdicionarProcesso(processoAI, usuarioLogado.UsuarioID);

            var random = new Random();
            foreach (var profissionalSistema in profissionais.OrderBy(x => random.Next()))
                novaDistribuicao.AdicionarProfissional(profissionalSistema, usuarioLogado.UsuarioID);

            if (!novaDistribuicao.EstadoValido()) return novaDistribuicao;

            novaDistribuicao.DistribuirProcessos();
            if (!novaDistribuicao.EhValido) return distribuicaoLote;

            if (repository.Inserir(novaDistribuicao))
            {
                novaDistribuicao.AdicionarMensagem($"Um novo lote de processos foi gerado {novaDistribuicao.SituacaoValorID.Descricao()} para distribuição!", ETipoMensagem.SUCESSO);
                GerarDistribuicao(novaDistribuicao, usuarioLogado);
            }
            else
                novaDistribuicao.AdicionarQuebraDeRegra("Não foi possível gerar o lote de processos para distribuição!");

            return novaDistribuicao;
        }
        private ProcessoAIDistribuicaoLote GerarDistribuicao(ProcessoAIDistribuicaoLote distribuicaoLote, UsuarioLogado usuarioLogado)
        {
            if (distribuicaoLote == null)
            {
                distribuicaoLote = new ProcessoAIDistribuicaoLote();
                distribuicaoLote.AdicionarQuebraDeRegra("Não foi possível obter a distribuição!");
                return distribuicaoLote;
            }

            distribuicaoLote.VerificaSeUsuarioPodeGerarDistribuicao(usuarioLogado.UsuarioID);
            if (!distribuicaoLote.EhValido) return distribuicaoLote;

            foreach (var processo in distribuicaoLote.ProcessoAguardandoDistribuicao)
            {
                Distribuir(processo, usuarioLogado);

                if (repository.Atualizar(distribuicaoLote)) continue;

                distribuicaoLote.AdicionarQuebraDeRegra("Não foi possível atualizar a distribuição!");
                break;
            }

            if (!distribuicaoLote.EhValido) return distribuicaoLote;

            distribuicaoLote.AtribuirSituacaoProcessada(usuarioLogado.UsuarioID);

            if (repository.Atualizar(distribuicaoLote))
                distribuicaoLote.AdicionarMensagem(distribuicaoLote.ObterMensagemPosProcessamento(), ETipoMensagem.INFORMATIVO);
            else
                distribuicaoLote.AdicionarQuebraDeRegra("Não foi possível atualizar a distribuição!");

            return distribuicaoLote;
        }
        private void Distribuir(ProcessoAIDistribuicaoLoteProcesso processo, UsuarioLogado usuarioLogado)
        {
            var distribuicao = processo.DistribuicaoEmLote.TipoDistribuicaoValorID == ETipoDistribuicao.Relato ? processoAutoInfracaoService.Distribuir(processo.ProcessoAutoInfracaoID, new ProcessoAIJulgamentoRelator { RelatorPessoaID = processo.ProfissionalDistribuicao.ConselheiroPessoaID, ProcessoAIJulgamentoID = processo.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID ?? 0 }, usuarioLogado) : processoAutoInfracaoService.DistribuirInstrucaoTecnica(processo.ProcessoAutoInfracaoID, processo.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID ?? 0, processo.ProfissionalDistribuicao.ConselheiroPessoaID, usuarioLogado);

            processo.InformarResultadoDaDistribuicao(distribuicao, usuarioLogado.UsuarioID);
        }
    }
}