namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Administracao;
    using ConstantTypes.Financeiro;
    using Domain.Logic.ConstantTypes;
    using Entities.Anuidade;
    using Entities.Anuidade.Cobranca;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Anuidade.Cobranca;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class GerarProcessoDividaAtivaAnuidadeService : BaseService<DividaAtiva>, IGerarProcessoDividaAtivaAnuidadeService
    {
        private new readonly IDividaAtivaRepository _repository;
        private readonly IAnuidadeCobrancaRepository _anuidadeCobrancaRepository;
        private readonly IReceberProcessoAdministrativoService _receberProcessoAdmService;
        private readonly IINPCService _inpcService;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IConfiguracaoModuloRepository _configuracaoModuloRepository;

        public GerarProcessoDividaAtivaAnuidadeService(IDividaAtivaRepository repository, IAnuidadeCobrancaRepository anuidadeCobrancaRepository, IReceberProcessoAdministrativoService receberProcessoAdmService,
            ICriterioCobrancaRepository criterioCobrancaRepository, IINPCService inpcService, IConfiguracaoModuloRepository configuracaoModuloRepository) : base(repository)
        {
            _repository = repository;
            _anuidadeCobrancaRepository = anuidadeCobrancaRepository;
            _receberProcessoAdmService = receberProcessoAdmService;
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _inpcService = inpcService;
            _configuracaoModuloRepository = configuracaoModuloRepository;
        }

        public AnuidadeCobranca ObterPorIDParaEncaminharParaDividaAtiva(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = ObterAnuidadeCobrancaPorID(anuidadeCobrancaID);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            anuidadeCobranca.VerificaSePodeColocarEmDividaAtiva(usuarioLogado);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            anuidadeCobranca = CalcularValorOriginalValorDevidoAnuidade(anuidadeCobranca);
            return anuidadeCobranca;
        }

        public DividaAtiva Gerar(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            DividaAtiva dividaAtiva;

            var cobranca = _anuidadeCobrancaRepository.ObterPorID(anuidadeCobrancaID);
            if (cobranca == null)
            {
                dividaAtiva = new DividaAtiva();
                dividaAtiva.AdicionarQuebraDeRegra("Cobrança de Anuidade não encontrada!");
                return dividaAtiva;
            }

            cobranca.AtribuirSituacaoEmDividaAtiva(usuarioLogado);
            if (!cobranca.EhValido)
            {
                dividaAtiva = new DividaAtiva();
                dividaAtiva.AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                return dividaAtiva;
            }

            cobranca = CalcularValorOriginalValorDevidoAnuidade(cobranca);
            if (!cobranca.EhValido)
            {
                dividaAtiva = new DividaAtiva();
                dividaAtiva.AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                return dividaAtiva;
            }

            dividaAtiva = new DividaAtiva(cobranca, usuarioLogado.UsuarioID);
            dividaAtiva.CancelarCancelarGuiasSemPagamentoAnuidade(usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            CalcularValorCorrigidoAnuidade(dividaAtiva);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EstadoValidoGerarDividaAnuidade();
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                dividaAtiva.EhValido = _repository.Inserir(dividaAtiva);
                if (dividaAtiva.EhValido)
                    ReceberProcessoAdm(usuarioLogado, cobranca, dividaAtiva);

                if (dividaAtiva.EhValido)
                {
                    dividaAtiva.AdicionarMensagem("Dívida cadastrada com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    dividaAtiva.AdicionarQuebraDeRegra("Não foi possível cadastrar a dívida!");
                    transacao.Dispose();
                }
            }

            return dividaAtiva;
        }

        public DividaAtivaAnuidade ObterValorCorrigidoAnuidadeEPrescricao(int exercicio, decimal valorDevido)
        {
            return ObterValorCorrigidoAnuidadeEPrescricao(Today, exercicio, valorDevido, null, null);
        }

        public DividaAtivaAnuidade ObterValorCorrigidoAnuidadeEPrescricao(int exercicio, decimal valorDevido, DateTime dataRecebimento)
        {
            return ObterValorCorrigidoAnuidadeEPrescricao(dataRecebimento, exercicio, valorDevido, null, null);
        }

        public DividaAtivaAnuidade ObterValorCorrigidoAnuidadeEPrescricao(int anuidadeCobrancaID, int exercicio, decimal valorDevido, int usuarioID)
        {
            return ObterValorCorrigidoAnuidadeEPrescricao(Today, exercicio, valorDevido, usuarioID, anuidadeCobrancaID);
        }

        private DividaAtivaAnuidade ObterValorCorrigidoAnuidadeEPrescricao(DateTime dataRecebimento, int exercicio, decimal valorDevido, int? usuarioID, int? anuidadeCobrancaID)
        {
            var criterio = ObterCriterioAnuidadeDividaAtiva();
            if (!criterio.EhValido) return null;

            var anuidade = new DividaAtivaAnuidade { Exercicio = exercicio, ValorDevido = valorDevido };

            if (anuidadeCobrancaID.HasValue && usuarioID.HasValue)
            {
                var anuidadeCobranca = ObterAnuidadeCobrancaPorID(anuidadeCobrancaID.Value);
                if (!anuidadeCobranca.EhValido) return null;

                anuidade = new DividaAtivaAnuidade(anuidadeCobranca.ExerciciosAtivos.First(a => a.Exercicio == exercicio), usuarioID.Value) { ValorDevido = valorDevido };
            }
            else
            {
                anuidade.DataTermoInicial = anuidade.ObterDataPrimeiroAbrilExercicio(exercicio);
                anuidade.DataPrescricao = anuidade.DataTermoInicial.CalcularPrazoPrescricional();
            }

            CalcularValorCorrigidoAnuidade(anuidade, criterio, dataRecebimento);
            return anuidade;
        }
        private AnuidadeCobranca ObterAnuidadeCobrancaPorID(int anuidadeCobrancaID)
        {
            var anuidadeCobranca = _anuidadeCobrancaRepository.ObterPorID(anuidadeCobrancaID);
            if (anuidadeCobranca != null) return anuidadeCobranca;

            anuidadeCobranca = new AnuidadeCobranca();
            anuidadeCobranca.AdicionarQuebraDeRegra("Não foi possível localizar a cobrança!");
            return anuidadeCobranca;
        }
        private void CalcularValorCorrigidoAnuidade(DividaAtiva dividaAtiva)
        {
            if (!dividaAtiva.AnuidadesAtivas.All(x => x.Exercicio > 0 && x.ValorDevido > 0)) return;

            var criterio = ObterCriterioAnuidadeDividaAtiva();
            if (!criterio.EhValido)
            {
                dividaAtiva.AdicionarMensagens(criterio.ObterMensagens());
                dividaAtiva.EhValido = false;
                return;
            }

            foreach (var anuidadeExercicio in dividaAtiva.AnuidadesAtivas)
                CalcularValorCorrigidoAnuidade(anuidadeExercicio, criterio, Today);
        }
        private void CalcularValorCorrigidoAnuidade(DividaAtivaAnuidade anuidade, CriterioCobranca criterio, DateTime dataRecebimento)
        {
            var dataInicial = anuidade.ObterDataPrimeiroAbrilExercicio(anuidade.Exercicio);

            if (anuidade.ParcelasAtivas.Any())
            {
                foreach (var parcela in anuidade.ParcelasAtivas)
                {
                    parcela.ValorCorrigido += _inpcService.CalcularINPC(parcela.DataVencimento, dataRecebimento, parcela.Valor);
                    parcela.ValorCorrigido += criterio.CalcularValorJurosProRataDie(parcela.DataVencimento, dataRecebimento, parcela.ValorCorrigido);
                }

                anuidade.ValorCorrigido += anuidade.ParcelasAtivas.Sum(p => p.Valor + p.ValorCorrigido);
            }
            else
            {
                anuidade.ValorCorrigido = anuidade.ValorDevido;
                anuidade.ValorCorrigido += _inpcService.CalcularINPC(dataInicial, dataRecebimento, anuidade.ValorDevido);
                anuidade.ValorCorrigido += criterio.CalcularValorJurosProRataDie(dataInicial, dataRecebimento, anuidade.ValorCorrigido);
                anuidade.ValorCorrigido += criterio.CalcularValorMultaIndependenteDoPeriodo(anuidade.ValorCorrigido);
            }
        }
        private AnuidadeCobranca CalcularValorOriginalValorDevidoAnuidade(AnuidadeCobranca anuidadeCobranca)
        {
            var exercicioLimiteDescontoEmpresarioIndividual = _configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro;

            foreach (var exercicio in anuidadeCobranca.ExerciciosAtivos)
            {
                var valorOriginalAnuidadeExercicios = new decimal(0);
                var valorDevidoAnuidadeExercicios = new decimal(0);
                var valorPagoAnuidadeExercicios = new decimal(0);

                if (anuidadeCobranca.ProfissionalSistemaID.HasValue)
                {
                    foreach (var anuidadeProfissional in anuidadeCobranca.ProfissionalSistema.AnuidadesProfissionalValidas.Where(a => a.Ano == exercicio.Exercicio && a.AnuidadeEmAbertoSemPagamento))
                    {
                        if (anuidadeProfissional.NaoQuitouNenhumaParcela)
                        {
                            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(exercicio.ObterTipoCriterioCobrancaAnuidade(), exercicio.Exercicio);
                            var valorAnuidade = CalcularValorAnuidadeProfissionalSistema(anuidadeProfissional, criterioCobranca, DataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
                                
                                //anuidadeProfissional.CalculaValorAnuidadeSemMulta(anuidadeCobranca.ProfissionalSistema, criterioCobranca, exercicio.Exercicio,DataInicioOperacao , exercicioLimiteDescontoEmpresarioIndividual);

                            valorOriginalAnuidadeExercicios += valorAnuidade;
                            valorDevidoAnuidadeExercicios += valorAnuidade;
                        }
                        else
                        {
                            valorOriginalAnuidadeExercicios += anuidadeProfissional.Titulo.GuiasAtivas.Any() ? anuidadeProfissional.ObterSomaGuiasPorExercicioParaCobrancaDeAnuidade() : anuidadeProfissional.Titulo.Valor;
                            valorDevidoAnuidadeExercicios += anuidadeProfissional.Titulo.GuiasAtivas.Any() ? anuidadeProfissional.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade() : anuidadeProfissional.Titulo.Valor;
                            valorPagoAnuidadeExercicios += anuidadeProfissional.ObterValorPago();
                        }

                        exercicio.AtribuirTotalParcelasPagasTotalParcelasEmAberto(anuidadeProfissional.ParcelasValidas.Count(p => p.ParcelaEstaPaga), anuidadeProfissional.ParcelasValidas.Count(p => !p.ParcelaEstaPaga));
                    }
                }
                else
                {
                    foreach (var anuidadeEmpresa in anuidadeCobranca.EmpresaSistema.AnuidadesEmpresaValidas.Where(a => a.Ano == exercicio.Exercicio && a.AnuidadeEmAbertoSemPagamento))
                    {
                        if (anuidadeEmpresa.NaoQuitouNenhumaParcela)
                        {
                            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(exercicio.ObterTipoCriterioCobrancaAnuidade(), exercicio.Exercicio);
                            var valorAnuidade = anuidadeEmpresa.ReCalcularValorAnuidadeEmpresaSistema(criterioCobranca);
                                //new AnuidadeEmpresa().CalculaValorAnuidadeSemMulta(anuidadeCobranca.EmpresaSistema, criterioCobranca);

                            valorOriginalAnuidadeExercicios += valorAnuidade;
                            valorDevidoAnuidadeExercicios += valorAnuidade;
                        }
                        else
                        {
                            valorOriginalAnuidadeExercicios += anuidadeEmpresa.Titulo.GuiasAtivas.Any() ? anuidadeEmpresa.ObterSomaGuiasPorExercicioParaCobrancaDeAnuidade() : anuidadeEmpresa.Titulo.Valor;
                            valorDevidoAnuidadeExercicios += anuidadeEmpresa.Titulo.GuiasAtivas.Any() ? anuidadeEmpresa.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade() : anuidadeEmpresa.Titulo.Valor;
                            valorPagoAnuidadeExercicios += anuidadeEmpresa.ObterValorPago();
                        }

                        exercicio.AtribuirTotalParcelasPagasTotalParcelasEmAberto(anuidadeEmpresa.ParcelasAtivas.Count(p => p.ParcelaEstaPaga), anuidadeEmpresa.ParcelasAtivas.Count(p => !p.ParcelaEstaPaga));
                    }
                }

                exercicio.AtribuirValorOriginalValorDevidoValorPago(valorOriginalAnuidadeExercicios, valorDevidoAnuidadeExercicios, valorPagoAnuidadeExercicios);
            }

            return anuidadeCobranca;
        }


        private decimal CalcularValorAnuidadeProfissionalSistema(AnuidadeProfissional anuidade, CriterioCobranca criterioCobranca, DateTime dataInicioOperacao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            DateTime dataSolicitacao = anuidade.DataSolicitacao ?? anuidade.Titulo.DataCadastro;

            switch (anuidade.TipoAnuidadeValorID)
            {
                case ETipoAnuidade.Primeira_Anuidade:
                    return anuidade.CalculaValorAnuidadeRegistro(anuidade.ProfissionalSistema, criterioCobranca, dataSolicitacao, (EMes)dataSolicitacao.Month, exercicioLimiteDescontoEmpresarioIndividual);
                case ETipoAnuidade.Proporcional_de_Reabilitação:
                case ETipoAnuidade.Complementar:
                    if (dataSolicitacao.Year != criterioCobranca.AnoReferencia)
                        dataSolicitacao = new DateTime(criterioCobranca.AnoReferencia, dataSolicitacao.Month, dataSolicitacao.Day);
                    return anuidade.CalcularValorAnuidadeDuodecimo(dataSolicitacao, anuidade.ProfissionalSistema, anuidade.Ano, criterioCobranca, exercicioLimiteDescontoEmpresarioIndividual);
                case ETipoAnuidade.Proporcional_de_Interrupção:
                    return anuidade.CalculaValorAtualizacaoAnuidadeInterrupcaoSemMulta(anuidade.ProfissionalSistema, criterioCobranca, dataInicioOperacao, anuidade.Ano, (EMes)dataSolicitacao.Month, exercicioLimiteDescontoEmpresarioIndividual);
                default:
                    return anuidade.CalculaValorAnuidadeIndividualSemMulta(dataInicioOperacao, anuidade.ProfissionalSistema, anuidade.Ano, criterioCobranca, exercicioLimiteDescontoEmpresarioIndividual);
            }
        }


        private CriterioCobranca ObterCriterioAnuidadeDividaAtiva()
        {
            var tipoCriterioCobranca = ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________;
            var criterioDividaAtiva = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioDividaAtiva != null) return criterioDividaAtiva;

            criterioDividaAtiva = new CriterioCobranca();
            criterioDividaAtiva.AdicionarQuebraDeRegra($"Não foi possível obter o critério de cobrança {tipoCriterioCobranca.Descricao()}!");
            return criterioDividaAtiva;
        }
        private void ReceberProcessoAdm(UsuarioLogado usuarioLogado, AnuidadeCobranca cobranca, DividaAtiva dividaAtiva)
        {
            if (cobranca.ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue) return;

            var processoRecebimento = _receberProcessoAdmService.Receber(cobranca.ProcessoAdministrativoID, usuarioLogado);
            if (processoRecebimento.EhValido) return;

            dividaAtiva.AdicionarMensagens(processoRecebimento.ObterMensagens());
            dividaAtiva.EhValido = false;
        }
    }
}