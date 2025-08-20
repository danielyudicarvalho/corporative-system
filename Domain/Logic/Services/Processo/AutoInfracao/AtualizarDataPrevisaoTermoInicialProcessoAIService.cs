namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Processo.AutoInfracao;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.Linq;
    public class AtualizarDataPrevisaoTermoInicialProcessoAIService : BaseService<ProcessoAutoInfracao>, IAtualizarDataPrevisaoTermoInicialProcessoAIService
    {

        private readonly IProcessoAutoInfracaoRepository repository;
        private readonly IGerarProcessoDividaAtivaAutoInfracaoService gerarProcessoDividaAIService;
        public AtualizarDataPrevisaoTermoInicialProcessoAIService(IProcessoAutoInfracaoRepository repository, IGerarProcessoDividaAtivaAutoInfracaoService gerarProcessoDividaAiService) : base(repository)
        {
            this.repository = repository;
            gerarProcessoDividaAIService = gerarProcessoDividaAiService;
        }

        public IList<Mensagem> AtulizarDataPrevisaoTermoInicialDosProcessos(UsuarioLogado usuarioLogado)
        {
            var mensagens = new List<Mensagem>();

            var processos = repository.ObterProcessosParaAtualizarDataPrevisaoTermoInicial().ToList();

            if (!processos.Any())
            {
                mensagens.Add(new Mensagem("Não foi encontrado nenhum processo aguardando atualizar data termo inicial!", ETipoMensagem.INFORMATIVO));
                return mensagens;
            }

            foreach (var processo in processos)
            {
                processo.InformarDataPrevisaoTermoInicial(gerarProcessoDividaAIService.CalcularDataTermoInicialDividaAtiva(processo.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial()),
                    usuarioLogado.UsuarioID);

                if (processo.EhValido) repository.Atualizar(processo);
            }

            if (processos.Any(t => t.EhValido))
                mensagens.Add(new Mensagem($"{processos.Count(t => t.EhValido)} processos foram atulizados.", ETipoMensagem.SUCESSO));

            if (processos.Any(t => !t.EhValido))
                mensagens.Add(new Mensagem($"Não foi possível atualizar {processos.Count(t => !t.EhValido)} processos!", ETipoMensagem.ERRO));

            return mensagens;
        }
    }
}