namespace Test.Logic.Builders.Financeiro
{
    using Anuidade.Empresa;
    using Anuidade.Profissional.AnuidadeProfissional;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    internal class TituloBuilder
    {
        private int _tituloID;
        private ETipoTitulo _tipoTituloValorID;
        private int _pessoaID;
        private int? _servicoID;
        private int _tipoCriterioCobrancaID;
        private decimal _valor;
        private decimal _saldo;
        private int? _restricaoID;
        private int? _naturezaFinanceiraID;
        private int? _debitoPlanoContasContabilID;
        private int? _creditoPlanoContasContabilID;
        private int _totalParcelas;
        private string _observacao;
        private string _mensagemBoleto;
        private long? _faixaReferenciaPrimaryKeyID;
        private DateTime? _dataVencimento;
        private ESituacaoTitulo _situacaoValorID;
        private bool _geradoManual;
        private DateTime _dataCadastro;
        private Pessoa _pessoa;
        private TipoCriterioCobranca _tipoCriterioCobranca;
        private readonly IList<Guia> _guias = new List<Guia>();
        private readonly IList<TituloMovimento> _tituloMovimentos = new List<TituloMovimento>();
        private readonly IList<Titulo> _titulosDeOrigem = new List<Titulo>();
        private readonly IList<AnuidadeProfissional> _anuidadesProfissionais = new List<AnuidadeProfissional>();
        private readonly IList<AnuidadeEmpresa> _anuidadesEmpresas = new List<AnuidadeEmpresa>();
        private readonly IList<Solicitacao> _solicitacoes = new List<Solicitacao>();
        private readonly IList<Art> _arts = new List<Art>();

        internal static TituloBuilder CriarUmTitulo()
        {
            return new TituloBuilder();
        }

        internal TituloBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal TituloBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal TituloBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal TituloBuilder ComservicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal TituloBuilder ComCreditoPlanoContasContabilID(int creditoPlanoContasContabilID)
        {
            _creditoPlanoContasContabilID = creditoPlanoContasContabilID;
            return this;
        }

        internal TituloBuilder ComDebitoPlanoContasContabilID(int debitoPlanoContasContabilID)
        {
            _debitoPlanoContasContabilID = debitoPlanoContasContabilID;
            return this;
        }

        internal TituloBuilder ComNaturezaFinanceiraID(int naturezaFinanceiraID)
        {
            _naturezaFinanceiraID = naturezaFinanceiraID;
            return this;
        }

        internal TituloBuilder ComRestricaoID(int restricaoID)
        {
            _restricaoID = restricaoID;
            return this;
        }

        internal TituloBuilder GeradoManual(bool geradoManual)
        {
            _geradoManual = geradoManual;
            return this;
        }

        internal TituloBuilder ComTotalDeParcelas(int totalParcelas)
        {
            _totalParcelas = totalParcelas;
            return this;
        }

        internal TituloBuilder ComFaixaReferenciaPrimaryKey(int faixaReferenciaPrimaryKeyID)
        {
            _faixaReferenciaPrimaryKeyID = faixaReferenciaPrimaryKeyID;
            return this;
        }
        private TituloBuilder ComDataVencimento(int ano)
        {
            if (Today.Month == EMes.FEVEREIRO.ToInt16() && Today.Day == 29 && !DateTime.IsLeapYear(ano))
                _dataVencimento = new DateTime(ano, Today.Month, 28);
            else
                _dataVencimento = new DateTime(ano, Today.Month, Today.Day);
            return this;
        }


        internal TituloBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal TituloBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal TituloBuilder ComSaldo(decimal saldo)
        {
            _saldo = saldo;
            return this;
        }

        internal TituloBuilder ComPagamento(decimal valorPago)
        {
            _tituloMovimentos.Add(new TituloMovimento { Valor = valorPago, SituacaoValorID = ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO });

            return this;
        }

        internal TituloBuilder ComPagamentoOnLine(decimal valorPago)
        {
            _tituloMovimentos.Add(new TituloMovimento { Valor = valorPago, SituacaoValorID = ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE });

            return this;
        }

        internal TituloBuilder ComSituacao(ESituacaoTitulo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal TituloBuilder ComTipoTitulo(ETipoTitulo tipoTituloValorID)
        {
            _tipoTituloValorID = tipoTituloValorID;
            return this;
        }

        internal TituloBuilder ComTipoCriterioCobrancaID(ETipoCriterioCobranca tipoCriterioCobrancaID)
        {
            _tipoCriterioCobrancaID = (int)tipoCriterioCobrancaID;
            return this;
        }

        internal TituloBuilder ComTipoCriterioCobranca(TipoCriterioCobranca tipoCriterioCobranca)
        {
            _tipoCriterioCobrancaID = tipoCriterioCobranca.TipoCriterioCobrancaID;
            _tipoCriterioCobranca = tipoCriterioCobranca;
            return this;
        }

        internal TituloBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal TituloBuilder AdicionarGuia(Guia guia)
        {
            _guias.Add(guia);
            return this;
        }

        internal TituloBuilder AdicionarMovimento(TituloMovimento tituloMovimento)
        {
            _tituloMovimentos.Add(tituloMovimento);
            return this;
        }

        internal TituloBuilder AdicionarSolicitacao(Solicitacao solicitacao)
        {
            _solicitacoes.Add(solicitacao);
            return this;
        }

        internal TituloBuilder ComDuasAnuidadesRenegociadasDeProfissional(int exercicioAnuidade, decimal valorAnuidade)
        {
            var titulo = CriarUmTitulo()
                .ComPessoaID(_pessoaID)
                .ComDataVencimento(exercicioAnuidade)
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .ComSituacao(ESituacaoTitulo.SUBSTITUÍDO)
                .Criar();
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(exercicioAnuidade)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.CANCELADA)
                .AdicionarParcela(AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();

            titulo.AnuidadesProfissional.Add(anuidadeProfissional);
            _titulosDeOrigem.Add(titulo);

            anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(exercicioAnuidade)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .AdicionarParcela(AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();

            _anuidadesProfissionais.Add(anuidadeProfissional);

            titulo = CriarUmTitulo()
                .ComPessoaID(_pessoaID)
                .ComDataVencimento(exercicioAnuidade - 1)
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .ComSituacao(ESituacaoTitulo.SUBSTITUÍDO)
                .Criar();
            anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.CANCELADA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .AdicionarParcela(AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();

            titulo.AnuidadesProfissional.Add(anuidadeProfissional);
            _titulosDeOrigem.Add(titulo);

            anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(exercicioAnuidade - 1)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .AdicionarParcela(AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();

            _anuidadesProfissionais.Add(anuidadeProfissional);

            return this;
        }

        internal TituloBuilder ComDuasAnuidadesRenegociadasDeEmpresa(int exercicioAnuidade, decimal valorAnuidade)
        {
            var titulo = CriarUmTitulo()
                .ComPessoaID(_pessoaID)
                .ComTituloID(1)
                .ComDataVencimento(exercicioAnuidade)
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .ComSituacao(ESituacaoTitulo.SUBSTITUÍDO)
                .Criar();
            var anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoAnuidade.CANCELADA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .AdicionarParcela(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();

            titulo.AnuidadesEmpresa.Add(anuidadeEmpresa);
            _titulosDeOrigem.Add(titulo);

            anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTituloID(_tituloID)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(exercicioAnuidade)
                .AdicionarParcela(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();

            _anuidadesEmpresas.Add(anuidadeEmpresa);

            titulo = CriarUmTitulo()
                .ComPessoaID(_pessoaID)
                .ComTituloID(2)
                .ComDataVencimento(exercicioAnuidade - 1)
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .ComSituacao(ESituacaoTitulo.SUBSTITUÍDO)
                .Criar();
            anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTitulo(titulo)
                .ComAno(exercicioAnuidade - 1)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.CANCELADA)
                .AdicionarParcela(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();

            titulo.AnuidadesEmpresa.Add(anuidadeEmpresa);
            _titulosDeOrigem.Add(titulo);

            anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTituloID(_tituloID)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .AdicionarParcela(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();

            _anuidadesEmpresas.Add(anuidadeEmpresa);

            return this;
        }

        internal TituloBuilder ComDuasAnuidadesRenegociadasDeProfissionalCargaInicial(int exercicioAnuidade, decimal valorAnuidade)
        {
            var titulo = CriarUmTitulo()
                .ComPessoaID(_pessoaID)
                .ComDataVencimento(exercicioAnuidade)
                .ComSituacao(ESituacaoTitulo.SUBSTITUÍDO)
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .Criar();
            _titulosDeOrigem.Add(titulo);
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .AdicionarParcela(AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();
            anuidade.Titulo = titulo;
            anuidade.Titulo.TitulosOrigem.Add(titulo);
            _anuidadesProfissionais.Add(anuidade);

            titulo = CriarUmTitulo()
                .ComPessoaID(_pessoaID)
                .ComDataVencimento(exercicioAnuidade - 1)
                .ComSituacao(ESituacaoTitulo.SUBSTITUÍDO)
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .Criar();
            _titulosDeOrigem.Add(titulo);
            anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .AdicionarParcela(AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();
            anuidade.Titulo = titulo;
            anuidade.Titulo.TitulosOrigem.Add(titulo);
            _anuidadesProfissionais.Add(anuidade);

            return this;
        }

        internal TituloBuilder ComDuasAnuidadesRenegociadasDeEmpresaCargaInicial(int exercicioAnuidade, decimal valorAnuidade)
        {
            var titulo = CriarUmTitulo()
                .ComPessoaID(_pessoaID)
                .ComDataVencimento(exercicioAnuidade)
                .ComSituacao(ESituacaoTitulo.SUBSTITUÍDO)
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .Criar();
            _titulosDeOrigem.Add(titulo);
            var anuidade = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .AdicionarParcela(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();
            anuidade.Titulo = titulo;
            anuidade.Titulo.TitulosOrigem.Add(titulo);
            _anuidadesEmpresas.Add(anuidade);

            titulo = CriarUmTitulo()
                .ComPessoaID(_pessoaID)
                .ComDataVencimento(exercicioAnuidade - 1)
                .ComSituacao(ESituacaoTitulo.SUBSTITUÍDO)
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .Criar();
            _titulosDeOrigem.Add(titulo);
            anuidade = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(exercicioAnuidade - 1)
                .AdicionarParcela(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar())
                .Criar();
            anuidade.Titulo = titulo;
            anuidade.Titulo.TitulosOrigem.Add(titulo);
            _anuidadesEmpresas.Add(anuidade);

            return this;
        }

        internal TituloBuilder ComAnuidadeProfissionalDoExercicioComUmaParcela(int exercicioAnuidade, decimal valorAnuidade)
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .ComTotalDeParcelas(1)
                .Criar();
            _anuidadesProfissionais.Add(anuidade);

            return this;
        }

        internal TituloBuilder ComAnuidadeEmpresaDoExercicioComUmaParcela(decimal valorAnuidade, int exercicioAnuidade)
        {
            var anuidade = AnuidadeEmpresaBuilder.CriarUmaNovaAnuidadeEmpresa()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .ComTotalDeParcelas(1)
                .Criar();
            _anuidadesEmpresas.Add(anuidade);

            return this;
        }

        internal TituloBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoaID = pessoa.PessoaID;
            _pessoa = pessoa;
            return this;
        }

        internal TituloBuilder ComMensagemBoleto(string mensagemBoleto)
        {
            _mensagemBoleto = mensagemBoleto;
            return this;
        }

        public TituloBuilder AdicionarArt(Art art)
        {
            _arts.Add(art);
            return this;
        }

        internal Titulo Criar()
        {
            var titulo = new Titulo
            {
                TituloID = _tituloID,
                TipoTituloValorID = _tipoTituloValorID,
                PessoaID = _pessoaID,
                ServicoID = _servicoID,
                TipoCriterioCobrancaID = _tipoCriterioCobrancaID,
                Valor = _valor,
                Saldo = _saldo,
                RestricaoID = _restricaoID,
                NaturezaFinanceiraID = _naturezaFinanceiraID,
                DebitoPlanoContasContabilID = _debitoPlanoContasContabilID,
                CreditoPlanoContasContabilID = _creditoPlanoContasContabilID,
                TotalParcelas = _totalParcelas,
                Observacao = _observacao,
                MensagemBoleto = _mensagemBoleto,
                FaixaReferenciaPrimaryKeyID = _faixaReferenciaPrimaryKeyID,
                DataVencimento = _dataVencimento,
                SituacaoValorID = _situacaoValorID,
                GeradoManual = _geradoManual,
                DataCadastro = _dataCadastro,
                Movimentos = _tituloMovimentos,
                Guias = _guias,
                TitulosOrigem = _titulosDeOrigem,
                AnuidadesProfissional = _anuidadesProfissionais,
                AnuidadesEmpresa = _anuidadesEmpresas,
                Pessoa = _pessoa ?? new Pessoa(),
                TipoCriterioCobranca = _tipoCriterioCobranca,
                Solicitacoes = _solicitacoes,
                Arts = _arts
            };

            return titulo;
        }
    }
}