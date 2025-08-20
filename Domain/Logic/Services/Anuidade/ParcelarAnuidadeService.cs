namespace Domain.Logic.Services.Anuidade
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Entities.Anuidade.Poco;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using FluentDateTime;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Anuidade;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public partial class ParcelarAnuidadeService : BaseService<Titulo>, IParcelarAnuidadeService, IParcelarAnuidadeServiceTest
    {
        private new readonly ITituloFinanceiroRepository _repository;
        private readonly IBoletoService _boletoService;
        private readonly IAnuidadeProfissionalService _anuidadeProfissionalService;
        private readonly IAnuidadeEmpresaService _anuidadeEmpresaService;
        private readonly IINPCService _inpcService;
        private readonly IFeriadoRepository feriadoRepository;
        private readonly int _parcelaUnica = 1;

        public ParcelarAnuidadeService(ITituloFinanceiroRepository repository, IBoletoService boletoService, IAnuidadeProfissionalService anuidadeProfissionalService, IAnuidadeEmpresaService anuidadeEmpresaService, IINPCService inpcService, IFeriadoRepository feriadoRepository) : base(repository)
        {
            _repository = repository;
            _boletoService = boletoService;
            _anuidadeProfissionalService = anuidadeProfissionalService;
            _anuidadeEmpresaService = anuidadeEmpresaService;
            _inpcService = inpcService;
            this.feriadoRepository = feriadoRepository;
        }

        public Titulo SalvarParcelamento(ParcelaAnuidadePoco parcelaAnuidade, UsuarioLogado usuarioLogado)
        {
            var parcela = ValidarTituloParaParcelamentoDeAnuidadeEMontarParcelas(parcelaAnuidade.TituloID, usuarioLogado);
            Titulo titulo;

            if (!parcela.EhValido)
            {
                titulo = new Titulo();
                titulo.AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                return titulo;
            }

            titulo = ObterTituloPorID(parcelaAnuidade.TituloID);
            titulo.VerificaSeNaoEstaParceladoPelaQuantidadeDeParcelas(parcelaAnuidade.QuantidadeDeParcelas);
            titulo.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios();

            if (!titulo.EhValido) return titulo;

            if (titulo.EhParcelamento)
            {
                titulo.CancelarParcelamento(usuarioLogado.UsuarioID);

                if (!titulo.EhValido) return titulo;

                if (titulo.EhParcelamento)
                {
                    titulo.AdicionarQuebraDeRegra("Não foi possível cancelar o parcelamento anterior da anuidade!");
                    return titulo;
                }
            }

            foreach (var guia in titulo.Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).ToList())
            {
                guia.Substituir(usuarioLogado.UsuarioID);
                titulo.GerarParcelasPorGuia(guia, usuarioLogado.UsuarioID, parcelaAnuidade.QuantidadeDeParcelas, DataInicioOperacao.LastDayOfMonth());
            }

            if (!titulo.EhValido) return titulo;

            titulo.AtribuirUsuarioDataDeAtualizacao(usuarioLogado.UsuarioID);
            titulo.DataVencimento = new DateTime(titulo.GuiasAtivas.Max(x => x.Exercicio), (int)EMes.MARÇO, 1).LastDayOfMonth();
            titulo.AtribuirTotalDeParcelasDeAcordoComGuiasAtivas();

            titulo.ValidarParcelamento();
            if (!titulo.EhValido) return titulo;

            using (var transacao = new TransactionScope())
            {
                titulo.EhValido = _repository.Atualizar(titulo);
                if (titulo.EhValido)
                {
                    switch (titulo.Pessoa)
                    {
                        case ProfissionalSistema _:
                            _anuidadeProfissionalService.InserirParcelasDeAnuidade(titulo, usuarioLogado);
                            break;
                        case EmpresaSistema _:
                            _anuidadeEmpresaService.InserirParcelasDeAnuidade(titulo, usuarioLogado);
                            break;
                    }
                }

                if (titulo.EhValido)
                    ConfiguraDataVencimentoGuiaParaDiaUtil(titulo);

                if (titulo.EhValido && _repository.Atualizar(titulo))
                {
                    titulo.AdicionarMensagemDeSucesso("Parcelamento realizado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    titulo.AdicionarQuebraDeRegra("Não foi possível realizar o parcelamento!");
                    transacao.Dispose();
                }
            }

            return titulo;
        }

        public ParcelaAnuidadePoco ValidarTituloParaParcelamentoDeAnuidadeEMontarParcelas(int tituloID, UsuarioLogado usuarioLogado)
        {
            var parcelaAnuidadePoco = new ParcelaAnuidadePoco();
            var titulo = ObterTituloPorID(tituloID);
            if (!titulo.EhValido)
            {
                parcelaAnuidadePoco.AdicionarQuebrasDeRegra(titulo.ObterMensagens());
                return parcelaAnuidadePoco;
            }

            ValidarTituloParaParcelamentoDeAnuidade(titulo, usuarioLogado);
            if (!titulo.EhValido)
            {
                parcelaAnuidadePoco.AdicionarQuebrasDeRegra(titulo.ObterMensagens());
                return parcelaAnuidadePoco;
            }

            MontarParcelas(parcelaAnuidadePoco, titulo);
            return parcelaAnuidadePoco;
        }

        /// <summary>
        /// Somente utilizar quando for teste
        /// </summary>
        /// <param name="titulo"></param>
        /// <param name="parcelaAnuidade"></param>
        /// <param name="dataInicioOperacao"></param>
        /// <param name="pessoa"></param>
        /// <param name="usuarioLogado"></param>
        /// <returns></returns>
        public Titulo SalvarParcelamento(ParcelaAnuidadePoco parcelaAnuidade, Pessoa pessoa, DateTime dataInicioOperacao, UsuarioLogado usuarioLogado)
        {
            DataInicioOperacao = dataInicioOperacao;
            parcelaAnuidade.Pessoa = pessoa;
            return SalvarParcelamento(parcelaAnuidade, usuarioLogado);
        }

        private void AjustarDataInicioOperacao(Titulo titulo)
        {
            if (DataInicioOperacao.Date < new DateTime(titulo.DataVencimento?.Year ?? 0, (int)EMes.JANEIRO, 1))
                DataInicioOperacao = new DateTime(titulo.DataVencimento?.Year ?? 0, (int)EMes.JANEIRO, 1);
        }
        private void ValidarTituloParaParcelamentoDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado)
        {
            if (titulo == null)
            {
                titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra("Obrigatório informar a anuidade!");
                return;
            }

            AjustarDataInicioOperacao(titulo);

            titulo.UsuarioLogado = usuarioLogado;
            titulo.ValidarTituloParaParcelamentoDeAnuidade(DataInicioOperacao);
            if (!titulo.EhValido) return;

            if (!titulo.EhRenegociacao && titulo.AnuidadesProfissionalAtivas.Count() > 1 || titulo.AnuidadesEmpresaAtivas.Count() > 1)
                titulo.AdicionarQuebraDeRegra("Anuidade de renegociação não pode ser parcelada!");
        }
        private void MontarParcelas(ParcelaAnuidadePoco parcelaAnuidadePoco, Titulo titulo)
        {
            var criterioCobranca = titulo.ObterGuiasAtivasPorParcela(_parcelaUnica).First(g => g.EhGuiaPrincipal).CriterioCobranca;

            parcelaAnuidadePoco.TituloID = titulo.TituloID;
            parcelaAnuidadePoco.TipoCriterioCobrancaID = (ETipoCriterioCobrancaAnuidade)titulo.TipoCriterioCobrancaID;
            parcelaAnuidadePoco.DataVencimento = titulo.DataVencimento ?? MinValue;
            parcelaAnuidadePoco.Valor = titulo.Valor;
            parcelaAnuidadePoco.Pessoa = titulo.Pessoa;
            parcelaAnuidadePoco.ValorMinimoParcela = criterioCobranca.ValorMinimoParcela;
            parcelaAnuidadePoco.MontarParcelas(criterioCobranca.QuantidadeMaximaParcelamento, parcelaAnuidadePoco.Valor, DataInicioOperacao.LastDayOfMonth(), titulo.NaoPermiteQueParcelamentoDeAnuidadeUltrapasseOExercicio(), criterioCobranca.ValorMinimoParcela);

            if (parcelaAnuidadePoco.Parcelas.Any()) return;

            parcelaAnuidadePoco.AdicionarQuebraDeRegra("Anuidade não pôde ser parcelada!");
        }
        private Titulo ObterTituloPorID(int tituloID)
        {
            var titulo = _repository.ObterPorID(tituloID);
            if (titulo != null) return titulo;

            titulo = new Titulo();
            titulo.AdicionarQuebraDeRegra("Anuidade não encontrada!");
            return titulo;
        }

        private void ConfiguraDataVencimentoGuiaParaDiaUtil(Titulo titulo)
        {
            foreach (var guia in titulo.GuiasAtivas)
            {
                if (feriadoRepository.EhDiaUtil(guia.DataVencimento)) continue;

                guia.DataVencimento = feriadoRepository.ObterDiaUtilMaisProximo(guia.DataVencimento);
            }
        }        
    }
}