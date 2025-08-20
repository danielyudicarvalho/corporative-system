namespace Domain.Logic.Services.Anuidade.Renegociacao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Entities.Anuidade.Poco;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using FluentDateTime;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.RecuperacaoCredito;
    using Interfaces.Service.Modules.Anuidade;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class RenegociacaoAnuidadeService : BaseService<Titulo>, IRenegociacaoAnuidadeService, IRenegociacaoAnuidadeServiceTest
    {
        private readonly ITituloFinanceiroRepository repository;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        private readonly IAnuidadeProfissionalService anuidadeProfissionalService;
        private readonly IAnuidadeEmpresaService anuidadeEmpresaService;
        private readonly IRecuperacaoCreditoCalendarioRepository recuperacaoCreditoCalendarioRepository;
        private readonly IConfiguracaoModuloRepository configuracaoModuloRepository;
        private readonly IProfissionalSistemaRepository profissionalSistemaRepository;
        private readonly IEmpresaSistemaRepository empresaSistemaRepository;
        private readonly IFeriadoRepository feriadoRepository;
        protected readonly decimal Pow = (decimal)Math.Pow(10, 2);

        private const int parcelaUnica = 1;

        public RenegociacaoAnuidadeService(ITituloFinanceiroRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository,
            IAnuidadeProfissionalService anuidadeProfissionalService, IAnuidadeEmpresaService anuidadeEmpresaService,
             IRecuperacaoCreditoCalendarioRepository recuperacaoCreditoCalendarioRepository, IConfiguracaoModuloRepository configuracaoModuloRepository,
            IProfissionalSistemaRepository profissionalSistemaRepository, IEmpresaSistemaRepository empresaSistemaRepository, IFeriadoRepository feriadoRepository) : base(repository)
        {
            this.repository = repository;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
            this.anuidadeProfissionalService = anuidadeProfissionalService;
            this.anuidadeEmpresaService = anuidadeEmpresaService;
            this.recuperacaoCreditoCalendarioRepository = recuperacaoCreditoCalendarioRepository;
            this.configuracaoModuloRepository = configuracaoModuloRepository;
            this.profissionalSistemaRepository = profissionalSistemaRepository;
            this.empresaSistemaRepository = empresaSistemaRepository;
            this.feriadoRepository = feriadoRepository;
        }

        public RenegociarAnuidadePoco MontarRenegociacao(int pessoaID, int exercicio, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = profissionalSistemaRepository.ObterPorID(pessoaID);
            if (profissionalSistema != null)
            {
                profissionalSistema = PodeGerarRenegociacaoProfissionalSistema(profissionalSistema, exercicio  , usuarioLogado);
                if (profissionalSistema.EhValido) return MontarRenegociacao(profissionalSistema, null, exercicio, true);

                var renegociarAnuidadeProfissional = new RenegociarAnuidadePoco();
                renegociarAnuidadeProfissional.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return renegociarAnuidadeProfissional;
            }

            var empresaSistema = empresaSistemaRepository.ObterPorID(pessoaID);
            empresaSistema = PodeGerarRenegociacaoSistema(empresaSistema, exercicio, usuarioLogado);
            if (empresaSistema.EhValido) return MontarRenegociacao(null, empresaSistema, exercicio, true);

            var renegociarAnuidadeEmpresa = new RenegociarAnuidadePoco();
            renegociarAnuidadeEmpresa.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
            return renegociarAnuidadeEmpresa;
        }

        public Titulo GerarRenegociacao(RenegociarAnuidadePoco renegociarAnuidadePoco, UsuarioLogado usuarioLogado)
        {
            renegociarAnuidadePoco.ProfissionalSistema = profissionalSistemaRepository.ObterPorID(renegociarAnuidadePoco.PessoaID);
            if (renegociarAnuidadePoco.ProfissionalSistema != null) return GerarRenegociacaoProfissionalSistema(renegociarAnuidadePoco, usuarioLogado);

            renegociarAnuidadePoco.EmpresaSistema = empresaSistemaRepository.ObterPorID(renegociarAnuidadePoco.PessoaID);
            return GerarRenegociacaoEmpresaSistema(renegociarAnuidadePoco, usuarioLogado);
        }

        /// <summary>
        /// Utilizar este método somente para teste
        /// </summary>
        /// <param name="renegociarAnuidadePoco"></param>
        /// <param name="dataInicioOperacao"></param>
        /// <param name="usuarioLogado"></param>
        /// <returns></returns>
        public Titulo GerarRenegociacao(RenegociarAnuidadePoco renegociarAnuidadePoco, DateTime dataInicioOperacao, UsuarioLogado usuarioLogado)
        {
            DataInicioOperacao = dataInicioOperacao;

            if (renegociarAnuidadePoco.ProfissionalSistema != null) return GerarRenegociacaoProfissionalSistema(renegociarAnuidadePoco, usuarioLogado);

            return GerarRenegociacaoEmpresaSistema(renegociarAnuidadePoco, usuarioLogado);
        }

        public Titulo CancelarRenegociacao(int tituloID, UsuarioLogado usuarioLogado)
        {
            var titulo = ObterTituloPorID(tituloID);
            if (!titulo.EhValido) return titulo;

            PodeCancelarRenegociacao(titulo);
            if (!titulo.EhValido) return titulo;

            CancelarTituloRenegociacao(titulo, usuarioLogado);
            if (!titulo.EhValido) return titulo;

            if (titulo.AnuidadesProfissionalAtivas.Any())
            {
                titulo = CancelarRenegociacaoProfissionalSistema(titulo, usuarioLogado);
                if (!titulo.EhValido) return titulo;
            }
            else
            {
                titulo = CancelarRenegociacaoEmpresaSistema(titulo, usuarioLogado);
                if (!titulo.EhValido) return titulo;
            }

            if (repository.Atualizar(titulo))
                titulo.AdicionarMensagemDeSucesso("Renegociação cancelada com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra("Não foi possível cancelar a renegociação!");

            return titulo;
        }

        private void PodeCancelarRenegociacao(Titulo titulo)
        {
            if (!titulo.EhRenegociacao)
            {
                titulo.AdicionarQuebraDeRegra("Anuidade não é do tipo renegociação. Portanto não pode ser cancelada.");
                return;
            }

            titulo.VerificaSeTituloEstaComASituacao(ESituacaoTitulo.ATIVO);
            titulo.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios();

            if (!titulo.EhValido) return;

            if (titulo.AnuidadesProfissionalAtivas.Any())
            {
                titulo.AnuidadesProfissionalAtivas.First().VerificaSePossuiParcelamentoComPagamento();
                if (titulo.AnuidadesProfissionalAtivas.First().EhValido) return;

                titulo.AdicionarQuebrasDeRegra(titulo.AnuidadesProfissionalAtivas.First().ObterMensagens());
                return;
            }

            titulo.AnuidadesEmpresaAtivas.First().VerificaSePossuiParcelamentoComPagamento();
            if (titulo.AnuidadesEmpresaAtivas.First().EhValido) return;

            titulo.AdicionarQuebrasDeRegra(titulo.AnuidadesEmpresaAtivas.First().ObterMensagens());
            return;
        }
        private Titulo ObterTituloPorID(int tituloID)
        {
            var titulo = _repository.ObterPorID(tituloID);
            if (titulo != null) return titulo;

            titulo = new Titulo();
            titulo.AdicionarQuebraDeRegra("Anuidade não encontrada!");
            return titulo;
        }
        private void CancelarTituloRenegociacao(Titulo titulo, UsuarioLogado usuarioLogado)
        {
            titulo.TitulosOrigem.ToList().ForEach(tituloOrigem => tituloOrigem.Ativar(usuarioLogado.UsuarioID));

            titulo.VerificaSeTodosOsTitulosDeOrigemEstaoComASituacao(ESituacaoTitulo.ATIVO);
            if (!titulo.EhValido) return;

            titulo.Cancelar(usuarioLogado.UsuarioID);
            if (!titulo.EhValido) return;

            titulo.VerificaSeTituloEstaComASituacao(ESituacaoTitulo.CANCELADO);
        }
        private void SalvarRenegociacao(Titulo titulo)
        {
            titulo.VerificaSeTituloDeRenegociacaoPossuiTitulosDeOrigem();
            titulo.VerificaSeTodosOsTitulosDeOrigemEstaoComASituacao(ESituacaoTitulo.SUBSTITUÍDO);
            titulo.VerificaSeTodasAsGuiasDosTitulosDeOrigemEstaoComASituacaoDiferenteAtiva();
            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();

            if (!titulo.EhValido) return;

            if (!repository.Inserir(titulo))
                titulo.AdicionarMensagem("Não foi possível gerar a renegociação!", ETipoMensagem.ERRO);

        }
        private RenegociarAnuidadePoco MontarRenegociacao(ProfissionalSistema profissionalSistema, EmpresaSistema empresaSistema, int exercicio, bool validandoValorMinimoParcela)
        {
            var renegociarAnuidadePoco = profissionalSistema != null ? new RenegociarAnuidadePoco(profissionalSistema, exercicio) : new RenegociarAnuidadePoco(empresaSistema, exercicio);

            if (renegociarAnuidadePoco.ProfissionalSistema != null)
                MontarDividasRenegociacaoProfissionalSistema(renegociarAnuidadePoco);
            else
                MontarDividasRenegociacaoEmpresaSistema(renegociarAnuidadePoco);

            return MontarParcelasRenegociacao(renegociarAnuidadePoco, validandoValorMinimoParcela);
        }
        private RenegociarAnuidadePoco MontarParcelasRenegociacao(RenegociarAnuidadePoco renegociarAnuidadePoco, bool validandoValorMinimoParcela)
        {
            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();
            var tipoCriterioCobrancaRenegociacao = renegociarAnuidadePoco?.ProfissionalSistema?.TipoCriterioCobrancaAnuidadeRenegociacao ?? ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ;
            var criterioCobrancaRenegociacao = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)tipoCriterioCobrancaRenegociacao, Today.Year);

            renegociarAnuidadePoco.ValorMinimoParcela = criterioCobrancaRenegociacao?.ValorMinimoParcela ?? 0;

            foreach (var divida in renegociarAnuidadePoco.Dividas.OrderBy(d => d.Exercicio))
            {
                var parcelasDivida = new Dictionary<int, List<ParcelaAnuidadePoco>>();
                for (var numeroParcela = 1; numeroParcela <= criterioCobrancaRenegociacao.QuantidadeMaximaParcelamento; numeroParcela++)
                {
                    decimal valorDivida = 0;
                    foreach (var dividaFiltradaPorExercicio in renegociarAnuidadePoco.Dividas.Where(d => d.Exercicio <= divida.Exercicio))
                    {
                        var novoValor = dividaFiltradaPorExercicio.ValorCorrigido;
                        if (DataInicioOperacao.Month < (int)EMes.ABRIL && dividaFiltradaPorExercicio.Exercicio >= DataInicioOperacao.Year && numeroParcela == 1 && divida.Exercicio == dividaFiltradaPorExercicio.Exercicio)
                        {
                            var tipoCriterioCobranca = divida.AnuidadeProfissional?.ProfissionalSistema.TipoCriterioCobrancaAnuidade ?? ETipoCriterioCobrancaAnuidade.Anuidade_PJ;
                            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)tipoCriterioCobranca, divida.Exercicio);

                            if (divida.AnuidadeProfissional == null || divida.AnuidadeProfissional.TipoAnuidadeValorID == ETipoAnuidade.Integral && divida.AnuidadeProfissional.PodeConcederDesconto10Ou5PorCento(divida.AnuidadeProfissional.ProfissionalSistema, criterioCobranca, DataInicioOperacao, divida.Exercicio, exercicioLimiteDescontoEmpresarioIndividual))
                                novoValor -= criterioCobranca.CalculaValorDeDesconto(novoValor, DataInicioOperacao);
                        }

                        valorDivida += novoValor;
                    }

                    parcelasDivida.Add(numeroParcela, new List<ParcelaAnuidadePoco>());
                    var dataVencimentoPrimeiraParcela = DataInicioOperacao.LastDayOfMonth().Date;

                    for (var parcela = 1; parcela <= numeroParcela; parcela++)
                    {
                        var novoValor = Math.Truncate(valorDivida / numeroParcela * Pow) / Pow;
                        var parcelaAnterior = parcelasDivida[numeroParcela].LastOrDefault(p => p.Parcela < parcela);
                        var dataVencimento = parcela == parcelaUnica ? dataVencimentoPrimeiraParcela : parcelaAnterior.DataVencimento.NextMonth().LastDayOfMonth();

                        parcelasDivida[numeroParcela].Add(new ParcelaAnuidadePoco(novoValor, dataVencimento, parcela));

                        if (numeroParcela > parcelaUnica && parcela == numeroParcela)
                            parcelasDivida[numeroParcela][parcela - 1].Valor = Math.Truncate((novoValor + (valorDivida - novoValor * parcela)) * Pow) / Pow;

                        if (!validandoValorMinimoParcela || parcela == parcelaUnica) continue;

                        //if(novoValor < criterioCobrancaRenegociacao.ValorMinimoParcela || divida.ParcelamentoNaoPodeUltrapassarExercicio && dataVencimento > dataVencimentoPrimeiraParcela.LastDayOfYear() || renegociarAnuidadePoco.Dividas.Count > 2)
                        if(novoValor < criterioCobrancaRenegociacao.ValorMinimoParcela || divida.ParcelamentoNaoPodeUltrapassarExercicio && dataVencimento > dataVencimentoPrimeiraParcela.LastDayOfYear())
                        {
                            parcelasDivida.Remove(numeroParcela);
                            numeroParcela = criterioCobrancaRenegociacao.QuantidadeMaximaParcelamento;
                            break;
                        }
                    }
                }

                renegociarAnuidadePoco.Parcelas.Add(divida.Exercicio, parcelasDivida);
            }

            return renegociarAnuidadePoco;
        }
        private void AjustarDataInicioOperacao(List<int> exercicios)
        {
            var primeiroDeJaneiro = new DateTime(exercicios.Max(), (int)EMes.JANEIRO, 1);
            if (DataInicioOperacao.Date < primeiroDeJaneiro) DataInicioOperacao = primeiroDeJaneiro;
        }

        private void ConfiguraDataVencimentoGuiaParaDiaUtil(Titulo titulo)
        {
            if (!titulo.EhValido) return;

            foreach (var guia in titulo.GuiasAtivas)
            {
                if (feriadoRepository.EhDiaUtil(guia.DataVencimento)) continue;

                guia.DataVencimento = feriadoRepository.ObterDiaUtilMaisProximo(guia.DataVencimento);

            }

            titulo.EhValido = repository.Atualizar(titulo);
        }
    }
}