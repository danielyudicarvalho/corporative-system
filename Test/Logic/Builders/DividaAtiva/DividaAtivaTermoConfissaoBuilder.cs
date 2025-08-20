namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaTermoConfissaoBuilder
    {
        private int _dividaAtivaTermoConfissaoID;
        private string _cpfCnpjInteressado;
        private string _nomeInteressado;
        private int _pessoaInteressadoID;
        private int _processoAdministrativoID;
        private int _quantidadeParcela;
        private int _totalParcelasPagas;
        private decimal _valor;
        private int? _calendarioID;
        private decimal _valorDevido;
        private decimal? _percentualDesconto;
        public decimal? _percentualMultaDescumprimento;
        private int _dividaAtivaMemoriaCalculoID;
        private string _numero;
        private DateTime _dataEmissao;
        private DateTime? _dataAssinatura;
        private int? _colaboradorID;
        private int? _processoAdmDocumentoID;
        private int? _usuarioPrimeiraTestemunhaID;
        private int? _usuarioSegundaTestemunhaID;
        private int? _usuarioRepresentanteLegalID;
        private int? _usuarioDevedorID;
        private string _identificacaoRepresentanteLegal;
        private ESituacaoDividaAtivaTermoConfissao _situacaoValorID;
        private Pessoa _pessoaInteressado;
        private DividaAtivaMemoriaCalculo _dividaAtivaMemoriaCalculo;
        private Colaborador _colaborador;
        private ProcessoAdministrativo _processoAdministrativo;
        private Usuario _primeiraTestemunha;
        private Usuario _segundaTestemunha;
        private Usuario _representanteLegal;
        private Usuario _usuarioDevedor;
        private ProcessoAdmDocumento _documentoTermoConfissao;
        private readonly List<DividaAtivaTermoConfissaoParcela> _parcelas = new List<DividaAtivaTermoConfissaoParcela>();
        private readonly List<DividaAtivaCobrancaPagamento> _pagamentos = new List<DividaAtivaCobrancaPagamento>();
        private readonly List<DividaAtivaTermoConfissaoHistorico> _historico = new List<DividaAtivaTermoConfissaoHistorico>();

        internal static DividaAtivaTermoConfissaoBuilder CriarUmaNovaDividaAtivaTermoConfissao()
        {
            return new DividaAtivaTermoConfissaoBuilder();
        }

        internal DividaAtivaTermoConfissaoBuilder ComDividaAtivaTermoConfissaoID(int dividaAtivaTermoConfissaoID)
        {
            _dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComCpfCnpjInteressado(string cpfCnpjInteressado)
        {
            _cpfCnpjInteressado = cpfCnpjInteressado;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComNomeInteressado(string nomeInteressado)
        {
            _nomeInteressado = nomeInteressado;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComPessoaInteressadoID(int pessoaInteressadoID)
        {
            _pessoaInteressadoID = pessoaInteressadoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComPessoaInteressado(Pessoa pessoaInteressado)
        {
            _pessoaInteressado = pessoaInteressado;
            _pessoaInteressadoID = pessoaInteressado.PessoaID;
            _cpfCnpjInteressado = pessoaInteressado.CpfCnpj;
            _nomeInteressado = pessoaInteressado.Nome;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComDocumentoTermoConfissao(ProcessoAdmDocumento documentoTermoConfissao)
        {
            _documentoTermoConfissao = documentoTermoConfissao;
            _processoAdmDocumentoID = documentoTermoConfissao.ProcessoAdmDocumentoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComQuantidadeParcela(int quantidadeParcela)
        {
            _quantidadeParcela = quantidadeParcela;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComTotalParcelasPagas(int totalParcelasPagas)
        {
            _totalParcelasPagas = totalParcelasPagas;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComCalendarioID(int calendarioID)
        {
            _calendarioID = calendarioID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComValorDevido(decimal valorDevido)
        {
            _valorDevido = valorDevido;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComPercentualDesconto(decimal percentualDesconto)
        {
            _percentualDesconto = percentualDesconto;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComPercentualMultaDescumprimento(decimal percentualMultaDescumprimento)
        {
            _percentualMultaDescumprimento = percentualMultaDescumprimento;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComDividaAtivaMemoriaCalculoID(int dividaAtivaMemoriaCalculoID)
        {
            _dividaAtivaMemoriaCalculoID = dividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculo dividaAtivaMemoriaCalculo)
        {
            _dividaAtivaMemoriaCalculo = dividaAtivaMemoriaCalculo;
            _dividaAtivaMemoriaCalculoID = dividaAtivaMemoriaCalculo.DividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComColaboradorID(int colaboradorID)
        {
            _colaboradorID = colaboradorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComColaborador(Colaborador colaborador)
        {
            _colaborador = colaborador;
            _colaboradorID = colaborador.ColaboradorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComDataEmissao(DateTime dataEmissao)
        {
            _dataEmissao = dataEmissao;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComDataAssinatura(DateTime dataAssinatura)
        {
            _dataAssinatura = dataAssinatura;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComUsuarioPrimeiraTestemunhaID(int usuarioPrimeiraTestemunhaID)
        {
            _usuarioPrimeiraTestemunhaID = usuarioPrimeiraTestemunhaID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComPrimeiraTestemunha(Usuario primeiraTestemunha)
        {
            _primeiraTestemunha = primeiraTestemunha;
            _usuarioPrimeiraTestemunhaID = primeiraTestemunha.UsuarioID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComUsuarioSegundaTestemunhaID(int usuarioSegundaTestemunhaID)
        {
            _usuarioSegundaTestemunhaID = usuarioSegundaTestemunhaID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComSegundaTestemunha(Usuario segundaTestemunha)
        {
            _segundaTestemunha = segundaTestemunha;
            _usuarioSegundaTestemunhaID = segundaTestemunha.UsuarioID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComUsuarioRepresentanteLegalID(int usuarioRepresentanteLegalID)
        {
            _usuarioRepresentanteLegalID = usuarioRepresentanteLegalID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComRepresentanteLegal(Usuario representanteLegal)
        {
            _representanteLegal = representanteLegal;
            _usuarioRepresentanteLegalID = representanteLegal.UsuarioID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComIdentificacaoRepresentanteLegal(string identificacaoRepresentanteLegal)
        {
            _identificacaoRepresentanteLegal = identificacaoRepresentanteLegal;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComUsuarioDevedorID(int usuarioDevedorID)
        {
            _usuarioDevedorID = usuarioDevedorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComUsuarioDevedor(Usuario usuarioDevedor)
        {
            _usuarioDevedor = usuarioDevedor;
            _usuarioDevedorID = usuarioDevedor.UsuarioID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder ComSituacao(ESituacaoDividaAtivaTermoConfissao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder AdicionarParcela(DividaAtivaTermoConfissaoParcela dividaAtivaTermoConfissaoParcela)
        {
            _parcelas.Add(dividaAtivaTermoConfissaoParcela);
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder AdicionarCobrancaPagamento(DividaAtivaCobrancaPagamento dividaAtivaCobrancaPagamento)
        {
            _pagamentos.Add(dividaAtivaCobrancaPagamento);
            return this;
        }

        internal DividaAtivaTermoConfissaoBuilder AdicionarHistorico(DividaAtivaTermoConfissaoHistorico dividaAtivaTermoConfissaoHistorico)
        {
            _historico.Add(dividaAtivaTermoConfissaoHistorico);
            return this;
        }

        internal DividaAtivaTermoConfissao Criar()
        {
            return new DividaAtivaTermoConfissao
            {
                MemoriaCalculo = _dividaAtivaMemoriaCalculo,
                Parcelas = _parcelas,
                DividaAtivaMemoriaCalculoID = _dividaAtivaMemoriaCalculoID,
                DividaAtivaTermoConfissaoID = _dividaAtivaTermoConfissaoID,
                QuantidadeParcela = _quantidadeParcela,
                TotalParcelasPagas = _totalParcelasPagas,
                Valor = _valor,
                CalendarioID = _calendarioID,
                ValorDevido = _valorDevido,
                PercentualDesconto = _percentualDesconto,
                PercentualMultaDescumprimento = _percentualMultaDescumprimento,
                Pagamentos = _pagamentos,
                SituacaoValorID = _situacaoValorID,
                Historicos = _historico,
                Colaborador = _colaborador,
                PrimeiraTestemunha = _primeiraTestemunha,
                ColaboradorID = _colaboradorID,
                RepresentanteLegal = _representanteLegal,
                IdentificacaoRepresentanteLegal = _identificacaoRepresentanteLegal,
                SegundaTestemunha = _segundaTestemunha,
                UsuarioPrimeiraTestemunhaID = _usuarioPrimeiraTestemunhaID,
                UsuarioRepresentanteLegalID = _usuarioRepresentanteLegalID,
                UsuarioSegundaTestemunhaID = _usuarioSegundaTestemunhaID,
                NomeInteressado = _nomeInteressado,
                PessoaInteressadoID = _pessoaInteressadoID,
                PessoaInteressado = _pessoaInteressado,
                CpfCnpjInteressado = _cpfCnpjInteressado,
                UsuarioDevedor = _usuarioDevedor,
                UsuarioDevedorID = _usuarioDevedorID,
                ProcessoAdministrativo = _processoAdministrativo,
                ProcessoAdministrativoID = _processoAdministrativoID,
                DataEmissao = _dataEmissao,
                Numero = _numero,
                DocumentoTermoConfissao = _documentoTermoConfissao,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID
            };
        }
    }
}