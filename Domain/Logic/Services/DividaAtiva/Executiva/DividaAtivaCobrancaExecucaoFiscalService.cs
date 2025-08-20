namespace Domain.Logic.Services.DividaAtiva.Executiva
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Administracao;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.Executiva;
    using Entities.Processo.Administrativo;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.Processo;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Executiva;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public partial class DividaAtivaCobrancaExecucaoFiscalService : BaseService<DividaAtivaCobrancaExecucaoFiscal>, IDividaAtivaCobrancaExecucaoFiscalService
    {
        private readonly IDividaAtivaRepository dividaAtivaRepository;
        private readonly IDividaAtivaCobrancaRepository dividaAtivaCobrancaRepository;
        private readonly INovoProcessoAdministrativoService novoProcessoAdmService;
        private readonly IRelacionarProcessoAdministrativoService relacionarProcessoAdmService;
        private readonly IUsuarioRepository usuarioRepository;
        private readonly ICredencialAcessoProcessoAdministrativoService credencialAcessoProcessoAdmService;
        private readonly IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService;
        private readonly IExecucaoFiscalAcompanhamentoTipoRepository execucaoFiscalAcompanhamentoTipoRepository;
        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService;
        private readonly IDocumentoService documentoService;
        private readonly IProcessoMotivoRepository processoMotivoRepository;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;

        public DividaAtivaCobrancaExecucaoFiscalService(IDividaAtivaCobrancaExecucaoFiscalRepository repository, IDividaAtivaRepository dividaAtivaRepository,
            IDividaAtivaCobrancaRepository dividaAtivaCobrancaRepository, INovoProcessoAdministrativoService novoProcessoAdmService, IRelacionarProcessoAdministrativoService relacionarProcessoAdmService,
            IUsuarioRepository usuarioRepository, ICredencialAcessoProcessoAdministrativoService credencialAcessoProcessoAdmService, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService,
            IExecucaoFiscalAcompanhamentoTipoRepository execucaoFiscalAcompanhamentoTipoRepository, IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService,
            IDocumentoService documentoService, IProcessoMotivoRepository processoMotivoRepository, ICriterioCobrancaRepository criterioCobrancaRepository) : base(repository)
        {
            this.dividaAtivaRepository = dividaAtivaRepository;
            this.dividaAtivaCobrancaRepository = dividaAtivaCobrancaRepository;
            this.novoProcessoAdmService = novoProcessoAdmService;
            this.relacionarProcessoAdmService = relacionarProcessoAdmService;
            this.usuarioRepository = usuarioRepository;
            this.credencialAcessoProcessoAdmService = credencialAcessoProcessoAdmService;
            this.dividaAtivaMemoriaCalculoService = dividaAtivaMemoriaCalculoService;
            this.execucaoFiscalAcompanhamentoTipoRepository = execucaoFiscalAcompanhamentoTipoRepository;
            this.documentoProcessoAdministrativoService = documentoProcessoAdministrativoService;
            this.documentoService = documentoService;
            this.processoMotivoRepository = processoMotivoRepository;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
        }

        public DividaAtivaCobrancaExecucaoFiscal ObterPorID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            var dividaAtivaCobrancaExecucaoFiscal = _repository.ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);
            if (dividaAtivaCobrancaExecucaoFiscal != null) return dividaAtivaCobrancaExecucaoFiscal;

            dividaAtivaCobrancaExecucaoFiscal = new DividaAtivaCobrancaExecucaoFiscal();
            dividaAtivaCobrancaExecucaoFiscal.AdicionarQuebraDeRegra("Não foi possível localizar o processo de execução fiscal!");
            return dividaAtivaCobrancaExecucaoFiscal;
        }

        public DividaAtivaCobrancaExecucaoFiscal CadastrarProcessoJudicial(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, decimal valor, List<int> dividas, UsuarioLogado usuarioLogado)
        {
            return CadastrarProcessoJudicialOuEnviarProcessoParaExecucaoFiscal(false, execucaoFiscal, valor, dividas, usuarioLogado);
        }

        public DividaAtivaCobrancaExecucaoFiscal EnviarProcessoParaExecucaoFiscal(List<int> dividas, UsuarioLogado usuarioLogado)
        {
            return CadastrarProcessoJudicialOuEnviarProcessoParaExecucaoFiscal(true, null, null, dividas, usuarioLogado);
        }

        private DividaAtivaCobrancaExecucaoFiscal CadastrarProcessoJudicialOuEnviarProcessoParaExecucaoFiscal(bool digital, DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, decimal? valor, List<int> dividas, UsuarioLogado usuarioLogado)
        {
            var dividasAtivas = dividaAtivaRepository.ObterPorIds(dividas).ToList();
            execucaoFiscal = execucaoFiscal ?? new DividaAtivaCobrancaExecucaoFiscal();

            if (!digital)
            {
                execucaoFiscal = ValidarNumeroProcessoJudicialJaFoiCadastrado(execucaoFiscal);
                if (!execucaoFiscal.EhValido) return execucaoFiscal;
            }

            execucaoFiscal = ValidarCDAsSelecionadas(execucaoFiscal, dividasAtivas);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            execucaoFiscal = ValidarUsuarioLogadoEstaNaDividaAtiva(execucaoFiscal, usuarioLogado);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            var ordem = dividasAtivas.Max(d => d.DividaAtivaCobrancaValida.Ordem) + 1;
            var cobranca = new DividaAtivaCobranca(ETipoCobrancaDividaAtiva.Execução_Fiscal, EFaseDividaAtiva.Executiva, ordem, usuarioLogado.UsuarioID);
            if (digital)
            {
                execucaoFiscal = dividaAtivaMemoriaCalculoService.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(execucaoFiscal, dividasAtivas, usuarioLogado);
                if (!execucaoFiscal.EhValido) return execucaoFiscal;

                cobranca.InformarExecucaoFiscalProcessoDigital(execucaoFiscal, dividasAtivas, usuarioLogado.UsuarioID);
            }
            else
                cobranca.InformarExecucaoFiscalProcessoFisico(execucaoFiscal, valor ?? 0, dividasAtivas, usuarioLogado.UsuarioID);

            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            if (!cobranca.EhValido)
            {
                execucaoFiscal.AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                return execucaoFiscal;
            }

            if (!cobranca.EstadoValido())
            {
                execucaoFiscal.AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                return execucaoFiscal;
            }

            var cdas =  string.Join("; ", cobranca.ExecucaoFiscal.ObterNumeroCDAs()).RemoveMascara();
            cdas = cdas.Length > 166 ? "múltiplas" : cdas;
            execucaoFiscal.ProcessoAdministrativo = new ProcessoAdministrativo(ENivelAcessoProcessoAdministrativo.Restrito,
                    $"Ação de execução fiscal - CDA(s): {cdas}",
                    EArea.ÁREA_DE_DÍVIDA_ATIVA,
                    EArea.ÁREA_DE_DÍVIDA_ATIVA,
                    EArea.ÁREA_DE_DÍVIDA_ATIVA,
                    ENaturezaProcessoAdministrativo.Digital,
                    EServico.Cobrança_Judicial, usuarioLogado.UsuarioID,
                    new List<ProcessoAdmInteressado> { new ProcessoAdmInteressado(dividasAtivas.First().ObterInteressado().Pessoa) });

            using (var ts = new TransactionScope())
            {
                execucaoFiscal = CadastrarProcessoAdministrativo(execucaoFiscal, usuarioLogado);
                if (!execucaoFiscal.EhValido) return execucaoFiscal;

                cobranca.ExecucaoFiscal.ProcessoAdministrativoID = execucaoFiscal.ProcessoAdministrativo.ProcessoAdministrativoID;

                if (dividaAtivaCobrancaRepository.Inserir(cobranca))
                {
                    cobranca.AtribuirCobrancaValidaAposEnviarParaExecucaoFiscal();
                    execucaoFiscal.EhValido = dividaAtivaCobrancaRepository.Atualizar(cobranca);
                }

                if (execucaoFiscal.EhValido)
                {
                    execucaoFiscal.AdicionarMensagem("Processos enviados para execução fiscal com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                    execucaoFiscal.AdicionarQuebraDeRegra("Não foi possível enviar os processos para execução fiscal!");
            }

            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            execucaoFiscal = RelacionarProcessosAdministrativos(execucaoFiscal, cobranca, usuarioLogado);
            execucaoFiscal = AdicionarUsuariosDJUeDividaAtivaNoProcessoADM(execucaoFiscal, cobranca, usuarioLogado);
            return execucaoFiscal;
        }
        private DividaAtivaCobrancaExecucaoFiscal ValidarNumeroProcessoJudicialJaFoiCadastrado(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal)
        {
            if (!dividaAtivaRepository.NumeroProcessoJudicialJaFoiCadastrado(execucaoFiscal.NumeroProcessoJudicial, execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID)) return execucaoFiscal;

            execucaoFiscal.AdicionarQuebraDeRegra($"O número {execucaoFiscal.NumeroProcessoJudicial} do processo judicial já foi cadastrado!");
            return execucaoFiscal;
        }
        private DividaAtivaCobrancaExecucaoFiscal ValidarCDAsSelecionadas(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, List<DividaAtiva> dividas)
        {
            if (!dividas.Any())
                execucaoFiscal.AdicionarQuebraDeRegra("Informe a(s) CDA(s) para enviar para execução fiscal!");
            else if (dividas.Any(x => x.ObterInteressado().CpfCnpj != dividas.First().ObterInteressado().CpfCnpj))
                execucaoFiscal.AdicionarQuebraDeRegra("A(s) CDA(s) devem pertencer ao mesmo interessado para enviar para execução fiscal!");

            return execucaoFiscal;
        }
        private DividaAtivaCobrancaExecucaoFiscal ValidarUsuarioLogadoEstaNaDividaAtiva(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado.PertenceAhArea((int)EArea.ÁREA_DE_DÍVIDA_ATIVA)) return execucaoFiscal;

            execucaoFiscal.AdicionarQuebraDeRegra($"Usuário {usuarioLogado.Nome} não pertence a {EArea.ÁREA_DE_DÍVIDA_ATIVA.Descricao()}");
            return execucaoFiscal;
        }
        private DividaAtivaCobrancaExecucaoFiscal AdicionarUsuariosDJUeDividaAtivaNoProcessoADM(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, DividaAtivaCobranca cobranca, UsuarioLogado usuarioLogado)
        {
            var usuariosDividaAtiva = usuarioRepository.ObterUsuariosLotadosNaArea((int)EArea.ÁREA_DE_DÍVIDA_ATIVA).ToList();
            var usuariosDJU = usuarioRepository.ObterUsuariosLotadosNaArea((int)EArea.DEPARTAMENTO_JURÍDICO);

            if (usuariosDJU.Any()) usuariosDividaAtiva.AddRange(usuariosDJU);

            if (!usuariosDividaAtiva.Any()) return execucaoFiscal;

            var ids = usuariosDividaAtiva.Where(x => x.UsuarioID != usuarioLogado.UsuarioID).Select(t => t.UsuarioID).Distinct().ToList();
            if (!ids.Any()) return execucaoFiscal;

            var processoRetorno = credencialAcessoProcessoAdmService.AdicionarUsuario(cobranca.ExecucaoFiscal.ProcessoAdministrativoID ?? 0, ids, usuarioLogado);
            if (processoRetorno.EhValido) return execucaoFiscal;

            execucaoFiscal.AdicionarMensagens(processoRetorno.ObterMensagens());
            return execucaoFiscal;
        }
        private DividaAtivaCobrancaExecucaoFiscal RelacionarProcessosAdministrativos(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, DividaAtivaCobranca cobranca, UsuarioLogado usuarioLogado)
        {
            foreach (var divida in cobranca.Dividas)
            {
                var processoRetorno = relacionarProcessoAdmService.RelacionarProcesso(cobranca.ExecucaoFiscal.ProcessoAdministrativoID ?? 0, divida.ProcessoAdministrativo.NumeroProtocolo, usuarioLogado);
                if (processoRetorno.EhValido) continue;

                execucaoFiscal.AdicionarMensagens(processoRetorno.ObterMensagens());
            }

            return execucaoFiscal;
        }
        private DividaAtivaCobrancaExecucaoFiscal CadastrarProcessoAdministrativo(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, UsuarioLogado usuarioLogado)
        {
            execucaoFiscal.ProcessoAdministrativo = novoProcessoAdmService.Novo(execucaoFiscal.ProcessoAdministrativo, usuarioLogado);
            if (execucaoFiscal.ProcessoAdministrativo.EhValido) return execucaoFiscal;

            execucaoFiscal.AdicionarQuebrasDeRegra(execucaoFiscal.ProcessoAdministrativo.ObterMensagens());
            return execucaoFiscal;
        }
    }
}