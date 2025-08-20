namespace Domain.Logic.Services.RecuperacaoCredito.Passo2
{
    using Commons.Util;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using Entities.RecuperacaoCredito;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.Fiscalizacao.Cadastro;
    using Interfaces.Repository.Modules.RecuperacaoCredito;
    using Interfaces.Service.Modules.RecuperacaoCredito;
    using static System.DateTime;

    public partial class DividaRecuperacaoCreditoService : BaseRecuperacaoCreditoService, IDividaRecuperacaoCreditoService
    {
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IPenalidadeRepository _penalidadeRepository;
        private readonly IINPCRepository _inpcRepository;
        private readonly IConfiguracaoModuloRepository _configuracaoModuloRepository;

        public DividaRecuperacaoCreditoService(IRecuperacaoCreditoRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IPenalidadeRepository penalidadeRepository,
            IINPCRepository inpcRepository, IConfiguracaoModuloRepository configuracaoModuloRepository) : base(repository)
        {
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _penalidadeRepository = penalidadeRepository;
            _inpcRepository = inpcRepository;
            _configuracaoModuloRepository = configuracaoModuloRepository;
        }

        public RecuperacaoCredito ObterParaInformarDadosDivida(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_2________Dívida);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito = AtribuirValorDevidoComValorMultaAnuidadeParaRecuperacaoDeAnuidade(recuperacaoCredito, usuarioLogado.UsuarioID);
            return recuperacaoCredito;
        }

        public RecuperacaoCredito SalvarDadosPasso2(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = SalvarDadosPasso2OuDadosPasso2TermoConfissao(recuperacaoCreditoTela.RecuperacaoCreditoID, recuperacaoCreditoTela, usuarioLogado);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.SalvarDadosPasso2(usuarioLogado.UsuarioID);
            return !recuperacaoCredito.EhValido ? recuperacaoCredito : AtualizarRecuperacaoCreditoPasso2(recuperacaoCredito);
        }

        private RecuperacaoCredito AtualizarRecuperacaoCreditoPasso2(RecuperacaoCredito recuperacaoCredito)
        {
            recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
            recuperacaoCredito.AdicionarMensagem(recuperacaoCredito.EhValido ? $"{EPassoRecuperacaoCredito.Passo_2________Dívida.Descricao()} salvo com sucesso!" : $"Não foi possível salvar o {EPassoRecuperacaoCredito.Passo_2________Dívida.Descricao()}!", recuperacaoCredito.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return recuperacaoCredito;
        }
        private RecuperacaoCredito VerificaSeExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(RecuperacaoCredito recuperacaoCredito, string numeroProcesso)
        {
            if (recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração || !_repository.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(recuperacaoCredito.RecuperacaoCreditoID, numeroProcesso)) return recuperacaoCredito;

            recuperacaoCredito.AdicionarQuebraDeRegra($"O Processo Nº {numeroProcesso} já foi utilizado por outra Recuperação de Crédito!");
            return recuperacaoCredito;
        }
        private RecuperacaoCredito AtribuirValorDevidoComValorMultaAnuidadeParaRecuperacaoDeAnuidade(RecuperacaoCredito recuperacaoCredito, int usuarioID)
        {
            if (recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Anuidade) return recuperacaoCredito;

            var criterioCobranca = ObterCriterioCobrancaAnuidade(recuperacaoCredito);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            foreach (var anuidade in recuperacaoCredito.AnuidadesAtivas)
            {
                var valorDevido = ObterValorDevidoAnuidade(recuperacaoCredito.Pessoa, criterioCobranca, anuidade.ObterAno());
                var valorMulta = criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(valorDevido);

                anuidade.AtribuirValores(valorDevido, valorMulta, usuarioID);
                if (anuidade.EhValido) continue;

                recuperacaoCredito.EhValido = false;
                recuperacaoCredito.AdicionarMensagens(anuidade.ObterMensagens());
            }

            return recuperacaoCredito;
        }
        private CriterioCobranca ObterCriterioCobrancaAnuidade(RecuperacaoCredito recuperacaoCredito)
        {
            var tipoCriterioCobranca = recuperacaoCredito.ObterTipoCriterioCobrancaAnuidade();
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioCobranca != null) return criterioCobranca;

            recuperacaoCredito.AdicionarQuebraDeRegra($"Não foi localizado o critério de cobrança {tipoCriterioCobranca.Descricao()} para o exercício {Today.Year}!");
            return null;
        }
        private decimal ObterValorDevidoAnuidade(Pessoa pessoa, CriterioCobranca criterioCobranca, int ano)
        {
            decimal valorAnuidade;

            if (pessoa is ProfissionalSistema profissionalSistema)
            {
                var exercicioLimiteDescontoEmpresarioIndividual = _configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro;
                valorAnuidade = new AnuidadeProfissional().CalculaValorAnuidadeSemMulta(profissionalSistema, criterioCobranca, ano, DataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
            }
            else
                valorAnuidade = new AnuidadeEmpresa().CalculaValorAnuidadeSemMulta((EmpresaSistema)pessoa, criterioCobranca);

            return decimal.Round(valorAnuidade, 2);
        }
    }
}