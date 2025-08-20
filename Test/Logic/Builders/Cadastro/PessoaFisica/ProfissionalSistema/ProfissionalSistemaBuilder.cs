namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Eleicao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Endereco;
    using Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Financeiro.Anuidade.Profissional.BaixaAnuidadeOutroCrea;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    internal class ProfissionalSistemaBuilder
    {
        private string _numeroRegistro;
        private string _numeroVisto;
        private int _pontuacao;
        private string _registroNacionalProfissional;
        private EUF _ufRegistroID;
        private DateTime? _dataInicioDesconto;
        private ETipoDataDeDescontoProfissional? _tipoDataDeDescontoValorID;
        private ESituacaoProfissionalSistema _situacaoProfissionalValorID;
        private EMotivoSituacaoProfissionalSistema? _motivoSituacaoValorID;
        private DateTime? _dataRegistro;
        private DateTime? _dataSolicitacaoRegistro;
        private bool _teveDescontoPrimeiroRegistro;
        private ETipoProfissional? _tipoProfissional;
        private string _nome;
        private string _cpfCnpj;
        private int _pessoaID;
        private DateTime? _dataTransmissao;
        private string _statusTransmissao;
        private DateTime? _dataAtualizacaoProfissional;
        private int? _usuarioAtualizacaoProfissionalID;
        private PessoaFisica _pessoaFisica;
        private readonly List<Restricao> _restricoes = new List<Restricao>();
        private readonly List<ProfissionalSistemaConselheiro> _conselheiros = new List<ProfissionalSistemaConselheiro>();
        private readonly List<AnuidadeProfissional> _anuidades = new List<AnuidadeProfissional>();
        private readonly List<Endereco> _enderecos = new List<Endereco>();
        private readonly List<ProfissionalTitulo> _titulos = new List<ProfissionalTitulo>();
        private readonly List<SolicitacaoBaixaAnuidade> _solicitacoesDeBaixasDeAnuidadePagaEmOutroCrea = new List<SolicitacaoBaixaAnuidade>();
        private readonly List<Usuario> _usuarios = new List<Usuario>();
        private readonly List<AnuidadeCobranca> _anuidadeCobrancas = new List<AnuidadeCobranca>();
        private readonly IList<OpcaoLocalVotacao> _opcoesLocaisVotacao = new List<OpcaoLocalVotacao>();
        private readonly List<ProfissionalSistemaAnotacaoCurso> _cursos = new List<ProfissionalSistemaAnotacaoCurso>();
        private readonly IList<QuadroTecnico> _quadroTecnicos = new List<QuadroTecnico>();
        private readonly IList<Art> _arts = new List<Art>();
        private readonly IList<ProfissionalSistemaMovimentoRA> _movimentoRas = new List<ProfissionalSistemaMovimentoRA>();
        private readonly IList<ProfissionalSistemaAnalistaTecnico> _autorizacoesAnalistaTecnicos = new List<ProfissionalSistemaAnalistaTecnico>();
        private List<ProcessoAIJulgamentoRelator> _julgamentosRelatores = new List<ProcessoAIJulgamentoRelator>();

        internal static ProfissionalSistemaBuilder CriarUmNovoProfissional()
        {
            return new ProfissionalSistemaBuilder();
        }

        internal ProfissionalSistemaBuilder AdicionarAnuidade(AnuidadeProfissional anuidade)
        {
            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder ComNumeroDeRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal ProfissionalSistemaBuilder ComNumeroDeVisto(string numeroVisto)
        {
            _numeroVisto = numeroVisto;
            return this;
        }

        internal ProfissionalSistemaBuilder ComPontuacao(int pontuacao)
        {
            _pontuacao = pontuacao;
            return this;
        }

        internal ProfissionalSistemaBuilder ComRegistroNacionalProfissional(string registroNacionalProfissional)
        {
            _registroNacionalProfissional = registroNacionalProfissional;
            return this;
        }

        internal ProfissionalSistemaBuilder ComUfRegistro(EUF uFRegistroID)
        {
            _ufRegistroID = uFRegistroID;
            return this;
        }

        internal ProfissionalSistemaBuilder ComDataInicioDesconto(DateTime dataInicioDesconto)
        {
            _dataInicioDesconto = dataInicioDesconto;
            return this;
        }

        internal ProfissionalSistemaBuilder ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional? tipoDataDeDescontoValorID)
        {
            _tipoDataDeDescontoValorID = tipoDataDeDescontoValorID;
            return this;
        }

        internal ProfissionalSistemaBuilder ComSituacao(ESituacaoProfissionalSistema situacaoProfissionalValorID)
        {
            _situacaoProfissionalValorID = situacaoProfissionalValorID;
            return this;
        }

        internal ProfissionalSistemaBuilder ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema motivoSituacaoValorID)
        {
            _motivoSituacaoValorID = motivoSituacaoValorID;
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarART(Art art)
        {
            _arts.Add(art);
            return this;
        }

        internal ProfissionalSistemaBuilder ComDataDeRegistroEm(DateTime dataDeRegistro)
        {
            _dataRegistro = dataDeRegistro;
            return this;
        }

        internal ProfissionalSistemaBuilder ComDataSolicitacaoRegistro(DateTime dataSolicitacaoRegistro)
        {
            _dataSolicitacaoRegistro = dataSolicitacaoRegistro;
            return this;
        }

        internal ProfissionalSistemaBuilder TendoDescontoPrimeiroRegistro()
        {
            _teveDescontoPrimeiroRegistro = true;
            return this;
        }

        internal ProfissionalSistemaBuilder ComTipoProfissional(ETipoProfissional tipoProfissional)
        {
            _tipoProfissional = tipoProfissional;
            return this;
        }

        internal ProfissionalSistemaBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal ProfissionalSistemaBuilder ComCpf(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal ProfissionalSistemaBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarOpcaoLocalVotacao(OpcaoLocalVotacao opcaoLocalVotacao)
        {
            _opcoesLocaisVotacao.Add(opcaoLocalVotacao);
            return this;
        }

        internal ProfissionalSistemaBuilder ComPrimeiraAnuidadeEmAberto(decimal valorAnuidade, int exercicioAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var primeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);
            _anuidades.Add(primeiraAnuidadeEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComPrimeiraAnuidadeQuitada(decimal valorAnuidade, int exercicioAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var primeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .Quite(valorAnuidade, exercicioAnuidade)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);
            _anuidades.Add(primeiraAnuidadeEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComRenegociacaoEmAberto(int exercicioAnuidade, decimal valorAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidadeDeRenegociacaoEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(exercicioAnuidade, valorAnuidade)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeDeRenegociacaoEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeDeRenegociacaoEmAberto);
            _anuidades.Add(anuidadeDeRenegociacaoEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComQuatroAnuidadesEmAberto(decimal valorAnuidade, int exercicioAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 2)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComAno(exercicioAnuidade - 3)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTrêsAnuidadesEmAberto(decimal valorAnuidade, int exercicioAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 2)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTrêsAnuidadesEmAbertoENiveisDiferentes(decimal valorAnuidade, int exercicioAnuidade)
        {
            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 2)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComDuasAnuidadesEmAberto(decimal valorAnuidade, int exercicioAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComAno(exercicioAnuidade)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .EmAberto(valorAnuidade, exercicioAnuidade - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComPagamentoIniciadoEmAberto(int exercicioAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var data = new DateTime(exercicioAnuidade, 1, 1);

            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComPagamentoIniciadoEmAberto(data)
                .SendoDeParcelamento()
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComDataDePagamento(data)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);

            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeDoExercicioEmAberto(decimal valorAnuidade, int exercicioAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);

            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal ProfissionalSistemaBuilder ComEnderecoDeCorrespondencia()
        {
            var enderecoDeCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComBairro("Teste")
                .ComLogradouro("Teste")
                .ComCep("99999999")
                .Criar();

            _enderecos.Add(enderecoDeCorrespondencia);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeDoExercicioQuitada(int exercicioAnuidade, decimal valorAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .Quite(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidade.Titulo.AnuidadesProfissional.Add(anuidade);

            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeDoExercicioBaixadaManualmente(int exercicioAnuidade, decimal valorAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade, DateTime dataBaixa)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .QuiteManual(valorAnuidade, dataBaixa)
                .Criar();
            anuidade.Titulo.AnuidadesProfissional.Add(anuidade);

            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeRecebidaDoConfea(int exercicioAnuidade, decimal valorAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComSituacaoEnvioRecebimento(ESituacaoEnvioRecebimento.Recebida)
                .ComCodigoCreaPagamento(EConselhoRegional.CREA___PR)
                .ComSituacaoPagamento(ESituacaoPagamento.Quite)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .ComDataDePagamento(Today)
                .QuiteConfea(valorAnuidade)
                .Criar();
            anuidade.Titulo.AnuidadesProfissional.Add(anuidade);

            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloSuperiorProvisorioValido()
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(4444112)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo)
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo, NivelFormacaoID = ENivelFormacao.GRADUAÇÃO, Abreviacao = "Eng. Agrônomo", TituloMasculino = "Engenheiro Agrônomo", TituloFeminino = "Engenheiro Agrônomo" })
                .ComDataFim(Today.AddYears(1))
                .ComInstituicaoCurso(instituicaoCurso)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComAtribuicao("Atribuição")
                .Criar();

            _titulos.Add(profissionalTitulo);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloSuperiorProvisorioVencido()
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(44412547)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComInstituicaoCurso(instituicaoCurso)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo)
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo, NivelFormacaoID = ENivelFormacao.GRADUAÇÃO, Abreviacao = "Eng. Agrônomo", TituloMasculino = "Engenheiro Agrônomo", TituloFeminino = "Engenheiro Agrônomo" })
                .ComDataFim(Today.AddDays(-1))
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .ComAtribuicao("Atribuição")
                .Criar();

            _titulos.Add(profissionalTitulo);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloSuperiorDefinitivoValido()
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(523233324)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .ComDataColacaoConclusaoCurso(Today.AddYears(-10))
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo)
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo, NivelFormacaoID = ENivelFormacao.GRADUAÇÃO, Abreviacao = "Eng. Agrônomo", TituloMasculino = "Engenheiro Agrônomo", TituloFeminino = "Engenheiro Agrônomo", ModalidadeCursoValorID = EModalidadeCurso.AGRONOMIA.ToInt16(), ModalidadeCurso = new Valor(EModalidadeCurso.AGRONOMIA.ToInt16(), EModalidadeCurso.AGRONOMIA.Descricao(), 1) { AreasModalidadesCurso = new List<Area> { new Area { AreaID = EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16(), Descricao = EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.Descricao() } } } })
                .ComInstituicaoCurso(instituicaoCurso)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComAtribuicao("Atribuição")
                .Criar();

            _titulos.Add(profissionalTitulo);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloTecnicoProvisorioValido()
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(11121456)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Técnico_em_Agropecuária)
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Técnico_em_Agropecuária, NivelFormacaoID = ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO, Abreviacao = "Téc. em Agro.", TituloMasculino = "Técnico em Agropecuária", TituloFeminino = "Técnico em Agropecuária" })
                .ComDataFim(Today.AddYears(1))
                .ComInstituicaoCurso(instituicaoCurso)
                .ComAtribuicao("Atribuição")
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .Criar();

            _titulos.Add(profissionalTitulo);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloTecnicoProvisorioVencido()
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(52356214)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Técnico_em_Agropecuária)
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Técnico_em_Agropecuária, NivelFormacaoID = ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO, Abreviacao = "Téc. em Agro.", TituloMasculino = "Técnico em Agropecuária", TituloFeminino = "Técnico em Agropecuária" })
                .ComDataFim(Today.AddDays(-1))
                .ComInstituicaoCurso(instituicaoCurso)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComAtribuicao("Atribuição")
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .Criar();

            _titulos.Add(profissionalTitulo);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloTecnicoDefinitivoValido()
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(15863)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Técnico_em_Agropecuária)
                .ComDataColacaoConclusaoCurso(Today.AddYears(-10))
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Técnico_em_Agropecuária, NivelFormacaoID = ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO, Abreviacao = "Téc. em Agro.", TituloMasculino = "Técnico em Agropecuária", TituloFeminino = "Técnico em Agropecuária" })
                .ComInstituicaoCurso(instituicaoCurso)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComAtribuicao("Atribuição")
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .Criar();

            _titulos.Add(profissionalTitulo);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloSuperiorDefinitivoValidoETecnicoProvisorioVencido()
        {
            ComTituloSuperiorDefinitivoValido();
            ComTituloTecnicoProvisorioVencido();
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloTecnicoDefinitivoValidoESuperiorProvisorioVencido()
        {
            ComTituloTecnicoDefinitivoValido();
            ComTituloSuperiorProvisorioVencido();
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloSuperiorEDataColacaoRegistroValido(DateTime dataColacao, int pessoaID)
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var tituloProfissional = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(456213316)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo)
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo, NivelFormacaoID = ENivelFormacao.GRADUAÇÃO, Abreviacao = "Eng. Agrônomo", TituloMasculino = "Engenheiro Agrônomo", TituloFeminino = "Engenheiro Agrônomo" })
                .ComDataColacaoConclusaoCurso(dataColacao)
                .ComPessoaID(pessoaID)
                .ComProcessoID(1)
                .ComAtribuicao("Atribuição")
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComInstituicaoCurso(instituicaoCurso)
                .Criar();

            _titulos.Add(tituloProfissional);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloTecnicoEDataColacaoRegistroValido(DateTime dataColacao, int pessoaID)
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(15863)
                .ComPessoaID(pessoaID)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Técnico_em_Agropecuária)
                .ComDataColacaoConclusaoCurso(dataColacao)
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Técnico_em_Agropecuária, NivelFormacaoID = ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO, Abreviacao = "Téc. em Agro.", TituloMasculino = "Técnico em Agropecuária", TituloFeminino = "Técnico em Agropecuária" })
                .ComInstituicaoCurso(instituicaoCurso)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComAtribuicao("Atribuição")
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .Criar();

            _titulos.Add(profissionalTitulo);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloSuperiorVencido()
        {
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var tituloProfissional = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(12457852)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo)
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo, NivelFormacaoID = ENivelFormacao.GRADUAÇÃO, Abreviacao = "Eng. Agrônomo", TituloMasculino = "Engenheiro Agrônomo", TituloFeminino = "Engenheiro Agrônomo" })
                .ComDataFim(Today.AddDays(-1))
                .ComInstituicaoCurso(instituicaoCurso)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComAtribuicao("Atribuição")
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .Criar();

            _titulos.Add(tituloProfissional);
            return this;
        }

        internal ProfissionalSistemaBuilder ComTituloQueEmiteRA()
        {
            var instituicao = new Domain.Logic.Entities.Cadastro.PJ.PessoaJuridica
            {
                PessoaID = 1,
                Nome = "Instituição",
                RazaoSocial = "Instituição"
            };
            var instituicaoCampus = new InstituicaoCampus
            {
                Email = "Email",
                Nome = "InstituicaoCampus",
                Instituicao = instituicao,
                InstituicaoCampusID = 1,
                SituacaoValorID = ESituacao.ATIVO
            };
            var curso = new Curso
            {
                CursoID = 1,
                Nome = "Curso",
            };
            var instituicaoCurso = new InstituicaoCurso
            {
                Curso = curso,
                CursoID = curso.CursoID,
                InstituicaoCursoID = 1,
                InstituicaoCampus = instituicaoCampus,
                InstituicaoCampusID = instituicaoCampus.InstituicaoCampusID,
                SituacaoValorID = ESituacao.ATIVO
            };
            var tituloProfissional = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComProfissionalTituloID(142147714)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo)
                .ComDataColacaoConclusaoCurso(Today.AddYears(-10))
                .ComTituloProfissional(new TituloProfissional { TituloProfissionalID = (int)ETituloProfissionalEmiteRA.Engenheiro_Agrônomo, NivelFormacaoID = ENivelFormacao.GRADUAÇÃO, PodeEmitirRA = true, Abreviacao = "Eng. Agrônomo", TituloMasculino = "Engenheiro Agrônomo", TituloFeminino = "Engenheiro Agrônomo" })
                .ComInstituicaoCurso(instituicaoCurso)
                .ComProcesso(new Processo
                {
                    ProcessoID = 1,
                    Solicitacao = new Solicitacao { SolicitacaoID = 1, ServicoID = (int)EServicoPF.Registro }
                })
                .ComGeorreferenciamento()
                .ComAtribuicao("Atribuição")
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .Criar();

            _titulos.Add(tituloProfissional);
            return this;
        }

        internal ProfissionalSistemaBuilder ComRestricaoValida(ETipoRestricao tipoRestricao)
        {
            _restricoes.Add(new Restricao { Tipos = new List<Valor> {new Valor {ValorID = tipoRestricao.ToInt32()}}, SituacaoValorID = ESituacaoRestricao.ATIVO });
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeDoExercicioSemBoleto(int exercicioAnuidade, decimal valorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(0)
                .EmAbertoSemBoleto(valorAnuidadeSuperior, exercicioAnuidade)
                .Criar();
            anuidade.Titulo.AnuidadesProfissional.Add(anuidade);

            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeDoSistemaLegado(int exercicioAnuidade, decimal valorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(0)
                .EmAbertoComNossoNumero(valorAnuidadeSuperior, exercicioAnuidade)
                .Criar();
            anuidade.Titulo.AnuidadesProfissional.Add(anuidade);

            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeVinculadaSolicitacaoDeBaixaDeAnuidadePagaEmOutroCrea(int exercicioAnuidade)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(0)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .Criar();

            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder ComSolicitacaoDeBaixaDeAnuidadePagaEmOutroCreaEmAberto(List<int> exerciciosAnuidade)
        {
            var solicitacaoDeBaixaDeAnuidadePagaEmOutroCrea = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComAno(exerciciosAnuidade)
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComTotalParcelas(5)
                .ComTotalParcelasPagas(2)
                .Criar();
            _solicitacoesDeBaixasDeAnuidadePagaEmOutroCrea.Add(solicitacaoDeBaixaDeAnuidadePagaEmOutroCrea);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeDoExercicioQuitadaPorBaixaAutomatica(int exercicioAnuidade, decimal valorAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .QuiteAutomatico(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidade.Titulo.AnuidadesProfissional.Add(anuidade);

            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAnuidadeDoExercicioComPagamentoAMenor(int exercicioAnuidade, decimal valorAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidade)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAnuidade)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidade.Titulo.AnuidadesProfissional.Add(anuidade);
            anuidade.Titulo.Movimentos.Add(new TituloMovimento { SituacaoValorID = ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO });

            _anuidades.Add(anuidade);
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarPessoaFisica(PessoaFisica pessoaFisica)
        {
            _pessoaFisica = pessoaFisica;
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarUsuario(Usuario usuario)
        {
            _usuarios.Add(usuario);
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarQuadroTecnico(QuadroTecnico quadro)
        {
            _quadroTecnicos.Add(quadro);
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarAnuidadeCobranca(AnuidadeCobranca anuidadeCobranca)
        {
            _anuidadeCobrancas.Add(anuidadeCobranca);
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarAnotacaoCurso(ProfissionalSistemaAnotacaoCurso anotacaoCurso)
        {
            _cursos.Add(anotacaoCurso);
            return this;
        }

        internal ProfissionalSistemaBuilder ComAutorizacaoParecerTecnico()
        {
            AdicionarAutorizacaoAnalistaTecnico(ProfissionalSistemaAnalistaTecnicoBuilder
                .CriarUmaNovaProfissionalSistemaAnalistaTecnicoBuilder()
                .ComDataInicio(Today)
                .ComTipoAutorizacaoValorID(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI)
                .Criar());
            return this;
        }


        internal ProfissionalSistemaBuilder AdicionarAutorizacaoAnalistaTecnico(ProfissionalSistemaAnalistaTecnico autorizacaoAnalistaTecnico)
        {
            _autorizacoesAnalistaTecnicos.Add(autorizacaoAnalistaTecnico);
            return this;
        }


        internal ProfissionalSistemaBuilder ComDataTransmissao(DateTime dataTransmissao)
        {
            _dataTransmissao = dataTransmissao;
            return this;
        }

        internal ProfissionalSistemaBuilder ComStatusTransmissao(string statusTransmissao)
        {
            _statusTransmissao = statusTransmissao;
            return this;
        }

        internal ProfissionalSistemaBuilder ComDataAtualizacaoProfissional(DateTime dataAtualizacaoProfissional)
        {
            _dataAtualizacaoProfissional = dataAtualizacaoProfissional;
            return this;
        }

        internal ProfissionalSistemaBuilder ComUsuarioAtualizacaoProfissionalID(int usuarioAtualizacaoProfissionalID)
        {
            _usuarioAtualizacaoProfissionalID = usuarioAtualizacaoProfissionalID;
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarResponsabilidadeTecnica(QuadroTecnico quadroTecnico)
        {
            _quadroTecnicos.Add(quadroTecnico);
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarMovimentoRA(ProfissionalSistemaMovimentoRA movimentoRA)
        {
            _movimentoRas.Add(movimentoRA);
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarJulgamentoRelator(ProcessoAIJulgamentoRelator julgamentoRelator)
        {
            _julgamentosRelatores.Add(julgamentoRelator);
            return this;
        }

        internal ProfissionalSistemaBuilder AdicionarConselheiro(ProfissionalSistemaConselheiro conselheiro)
        {
            _conselheiros.Add(conselheiro);
            return this;
        }

        internal ProfissionalSistema Criar()
        {
            var profissionalSistema = new ProfissionalSistema();
            if (_pessoaFisica != null)
            {
                profissionalSistema.RG = _pessoaFisica.RG;
                profissionalSistema.UFRG = _pessoaFisica.UFRG;
                profissionalSistema.TipoEstadoCivilID = _pessoaFisica.TipoEstadoCivilID;
                profissionalSistema.TipoSexoID = _pessoaFisica.TipoSexoID;
                profissionalSistema.DataNascimento = _pessoaFisica.DataNascimento;
                profissionalSistema.Naturalidade = _pessoaFisica.Naturalidade;
                profissionalSistema.MunicipioNaturalidadeID = _pessoaFisica.MunicipioNaturalidadeID;
                profissionalSistema.MunicipioEleitoralID = _pessoaFisica.MunicipioEleitoralID;
                profissionalSistema.NomePai = _pessoaFisica.NomePai;
                profissionalSistema.NomeMae = _pessoaFisica.NomeMae;
                profissionalSistema.PaisNaturalidadeID = _pessoaFisica.PaisNaturalidadeID;
                profissionalSistema.PaisNacionalidadeID = _pessoaFisica.PaisNacionalidadeID;
                profissionalSistema.TipoNecessidadeEspecialValorID = _pessoaFisica.TipoNecessidadeEspecialValorID;
                profissionalSistema.TipoSanguineoValorID = _pessoaFisica.TipoSanguineoValorID;
                profissionalSistema.FatorRHValorID = _pessoaFisica.FatorRHValorID;
                profissionalSistema.DataEmissaoRG = _pessoaFisica.DataEmissaoRG;
                profissionalSistema.OrgaoEmissorID = _pessoaFisica.OrgaoEmissorID;
                profissionalSistema.NumeroTituloEleitoral = _pessoaFisica.NumeroTituloEleitoral;
                profissionalSistema.ZonaEleitoral = _pessoaFisica.ZonaEleitoral;
                profissionalSistema.SecaoEleitoral = _pessoaFisica.SecaoEleitoral;
                profissionalSistema.MunicipioNaturalidade = _pessoaFisica.MunicipioNaturalidade;
                profissionalSistema.MunicipioEleitoral = _pessoaFisica.MunicipioEleitoral;
                profissionalSistema.OrgaoEmissor = _pessoaFisica.OrgaoEmissor;
                profissionalSistema.Usuarios = _pessoaFisica.Usuarios;
                profissionalSistema.FichasDeVisitasFiscalizadas = _pessoaFisica.FichasDeVisitasFiscalizadas;
                profissionalSistema.Denuncias = _pessoaFisica.Denuncias;
                profissionalSistema.PessoaID = _pessoaFisica.PessoaID > 0 ? _pessoaFisica.PessoaID : _pessoaID;
                profissionalSistema.Nome = _pessoaFisica.Nome;
                profissionalSistema.CpfCnpj = _pessoaFisica.CpfCnpj;
                profissionalSistema.Email = _pessoaFisica.Email;
                profissionalSistema.SituacaoValorID = _pessoaFisica.SituacaoValorID;
                profissionalSistema.UsuarioCadastroID = _pessoaFisica.UsuarioCadastroID;
                profissionalSistema.DataCadastro = _pessoaFisica.DataCadastro;
                profissionalSistema.UsuarioAtualizacaoID = _pessoaFisica.UsuarioAtualizacaoID;
                profissionalSistema.DataAtualizacao = _pessoaFisica.DataAtualizacao;
                profissionalSistema.Solicitacoes = _pessoaFisica.Solicitacoes;
                profissionalSistema.Enderecos = _pessoaFisica.Enderecos;
                profissionalSistema.Telefones = _pessoaFisica.Telefones;
                profissionalSistema.Tarefas = _pessoaFisica.Tarefas;
                profissionalSistema.PessoasAreas = _pessoaFisica.PessoasAreas;
                profissionalSistema.TitulosFinanceiro = _pessoaFisica.TitulosFinanceiro;
                profissionalSistema.Restricoes = _pessoaFisica.Restricoes;
                profissionalSistema.ResponsavelFichaVisita = _pessoaFisica.ResponsavelFichaVisita;
                profissionalSistema.LogEmails = _pessoaFisica.LogEmails;
                profissionalSistema.Usuarios = _pessoaFisica.Usuarios;
                profissionalSistema.ContasBancarias = _pessoaFisica.ContasBancarias;
                profissionalSistema.Colaboradores = _pessoaFisica.Colaboradores;
            }
            else
            {
                profissionalSistema.Enderecos = _enderecos;
                profissionalSistema.Nome = _nome;
                profissionalSistema.CpfCnpj = _cpfCnpj;
                profissionalSistema.PessoaID = _pessoaID;
            }

            profissionalSistema.DataTransmissao = _dataTransmissao;
            profissionalSistema.StatusTransmissao = _statusTransmissao;
            profissionalSistema.UsuarioAtualizacaoID = _usuarioAtualizacaoProfissionalID;
            profissionalSistema.DataAtualizacao = _dataAtualizacaoProfissional;
            profissionalSistema.NumeroRegistro = _numeroRegistro;
            profissionalSistema.NumeroVisto = _numeroVisto;
            profissionalSistema.Pontuacao = _pontuacao;
            profissionalSistema.RegistroNacionalProfissional = _registroNacionalProfissional;
            profissionalSistema.UFRegistroID = _ufRegistroID;
            profissionalSistema.DataInicioDesconto = _dataInicioDesconto;
            profissionalSistema.TipoDataDeDescontoValorID = _tipoDataDeDescontoValorID;
            profissionalSistema.SituacaoProfissionalValorID = _situacaoProfissionalValorID;
            profissionalSistema.MotivoSituacaoValorID = _motivoSituacaoValorID;
            profissionalSistema.DataRegistro = _dataRegistro;
            profissionalSistema.DataSolicitacaoRegistro = _dataSolicitacaoRegistro;
            profissionalSistema.TeveDescontoPrimeiroRegistro = _teveDescontoPrimeiroRegistro;
            profissionalSistema.TipoProfissional = _tipoProfissional;
            profissionalSistema.AnuidadesProfissional = _anuidades;
            profissionalSistema.Titulos = _titulos;
            profissionalSistema.Restricoes = _restricoes;

            if (!profissionalSistema.Usuarios.Any())
                profissionalSistema.Usuarios = _usuarios;

            profissionalSistema.Conselheiros = _conselheiros;
            profissionalSistema.JulgamentosRelatores = _julgamentosRelatores;
            profissionalSistema.SolicitacoesBaixaAnuidade = _solicitacoesDeBaixasDeAnuidadePagaEmOutroCrea;
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade => anuidade.ProfissionalSistema = profissionalSistema);
            profissionalSistema.AnuidadeCobrancas = _anuidadeCobrancas;
            profissionalSistema.AnuidadeCobrancas.ToList().ForEach(anuidade => anuidade.ProfissionalSistema = profissionalSistema);
            profissionalSistema.OpcoesLocalVotacao = _opcoesLocaisVotacao;
            profissionalSistema.Cursos = _cursos;
            profissionalSistema.Empresas = _quadroTecnicos;
            profissionalSistema.Arts = _arts;
            profissionalSistema.MovimentosReceitasAgronomicas = _movimentoRas;
            profissionalSistema.AutorizacoesAnalistaTecnicos = _autorizacoesAnalistaTecnicos;

            return profissionalSistema;
        }

        
    }
}