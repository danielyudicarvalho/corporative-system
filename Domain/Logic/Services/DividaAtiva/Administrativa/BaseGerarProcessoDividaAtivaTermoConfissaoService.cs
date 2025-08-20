namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;
    using static System.DateTime;
    public abstract class BaseGerarProcessoDividaAtivaTermoConfissaoService : BaseService<DividaAtiva>
    {
        protected readonly IDividaAtivaRepository repository;
        protected readonly IReceberProcessoAdministrativoService receberProcessoAdmService;
        protected readonly IINPCService inpcService;
        protected readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        protected BaseGerarProcessoDividaAtivaTermoConfissaoService(IDividaAtivaRepository repository, IReceberProcessoAdministrativoService receberProcessoAdmService, IINPCService inpcService, ICriterioCobrancaRepository criterioCobrancaRepository) : base(repository)
        {
            this.repository = repository;
            this.receberProcessoAdmService = receberProcessoAdmService;
            this.inpcService = inpcService;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
        }

        public DividaAtivaParcelaRescindida ObterValorCorrigidoDaParcela(decimal valor, DateTime dataVencimento)
        {
            var criterio = ObterCriterioAnuidadeDividaAtiva();
            if (!criterio.EhValido) return null;

            var parcela = new DividaAtivaParcelaRescindida {Valor = valor, DataVencimento = dataVencimento};
            CalcularValorCorrigidoParcela(parcela,criterio);
            return parcela;
        }

        protected void CalcularValorCorrigidoParcela(DividaAtivaParcelaRescindida parcela, CriterioCobranca criterio)
        {
            parcela.ValorCorrigido = parcela.Valor;
            parcela.ValorCorrigido += inpcService.CalcularINPC(parcela.DataVencimento, Today, parcela.ValorCorrigido);
            parcela.ValorCorrigido += criterio.CalcularValorJurosProRataDie(parcela.DataVencimento, Today, parcela.ValorCorrigido);
        }
        /// <summary>
        /// Critério utlizado somente para o calculo apresenteado em tela
        /// </summary>
        /// <returns></returns>
        protected CriterioCobranca ObterCriterioAnuidadeDividaAtiva()
        {
            var tipoCriterioCobranca = ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________;
            var criterioDividaAtiva = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioDividaAtiva != null) return criterioDividaAtiva;

            criterioDividaAtiva = new CriterioCobranca();
            criterioDividaAtiva.AdicionarQuebraDeRegra($"Não foi possível obter o critério de cobrança {tipoCriterioCobranca.Descricao()}!");
            return criterioDividaAtiva;
        }
        protected void ReceberProcessoAdm(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            if (dividaAtiva.ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue) return;

            var processoRecebimento = receberProcessoAdmService.Receber(dividaAtiva.ProcessoAdministrativoID, usuarioLogado);
            if (processoRecebimento.EhValido) return;

            dividaAtiva.AdicionarQuebrasDeRegra(processoRecebimento.ObterMensagens());
        }

    }
}