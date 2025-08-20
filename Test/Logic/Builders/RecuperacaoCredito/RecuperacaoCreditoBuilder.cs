namespace Test.Logic.Builders.RecuperacaoCredito
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System;
    using System.Collections.Generic;

    internal class RecuperacaoCreditoBuilder
    {
        private int _recuperacaoCreditoID;
        private int _recuperacaoCreditoCalendarioID;
        private ETipoDividaRecuperacaoCredito _tipoDividaRecuperacaoCreditoValorID;
        private int _pessoaID;
        private string _nome;
        private string _razaoSocial;
        private string _cpfCnpj;
        private string _processoAINumero;
        private DateTime? _processoAIDataUltimoJulgamento;
        private int? _processoAIPenalidadeID;
        private ESituacaoPenalidadeRecuperacaoCreditoProcessoAI? _processoAISituacaoPenalidadeValorID;
        private ESituacaoPagamentoRecuperacaoCredito? _situacaoPagamentoValorID;
        private int? _processoAIAno;
        private string _numeroTermo;
        private decimal? _valorTermoCelebrado;
        private DateTime? _dataCelebracaoTermo;
        private int? _quantidadeTotalParcelasTermo;
        private int? _quantidadeTotalParcelasPagasTermo;
        private decimal? _valorParcelaTermo;
        private decimal? _valorTotalJurosTermo;
        private int? _tituloID;
        private decimal? _valorDevido;
        private decimal? _valorTotalJuros;
        private decimal? _valorTotalJurosComDesconto;
        private decimal? _valorTotalDevido;
        private decimal? _valorTotalDevidoComDesconto;
        private int? _totalParcelas;
        private decimal? _porcentagemDescontoJuros;
        private int? _totalParcelasPagas;
        private int? _processoAdministrativoID;
        private int? _usuarioColaboradorCREAID;
        private int? _usuarioDevedorID;
        private int? _usuarioRepresentanteLegalID;
        private string _identificacaoRepresentanteLegal;
        private int? _usuarioPrimeiraTestemunhaID;
        private int? _usuarioSegundaTestemunhaID;
        private int? _processoAdmDocumentoID;
        private EPassoRecuperacaoCredito _passoValorID;
        private ESituacaoRecuperacaoCredito _situacaoValorID;
        private DateTime? _dataVencimentoPrimeiraParcela;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private RecuperacaoCreditoCalendario _calendario;
        private Pessoa _pessoa;
        private Titulo _titulo;
        private ProcessoAdministrativo _processoAdministrativo;
        private Usuario _usuarioColaboradorCREA;
        private Usuario _usuarioDevedor;
        private Usuario _usuarioRepresentanteLegal;
        private Usuario _usuarioPrimeiraTestemunha;
        private Usuario _usuarioSegundaTestemunha;
        private Penalidade _processoAIPenalidade;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private readonly List<RecuperacaoCreditoParcela> _parcelas = new List<RecuperacaoCreditoParcela>();
        private readonly List<RecuperacaoCreditoParcelaTermo> _parcelasTermoConfissao = new List<RecuperacaoCreditoParcelaTermo>();
        private readonly List<RecuperacaoCreditoAnuidade> _anuidades = new List<RecuperacaoCreditoAnuidade>();
        private readonly List<RecuperacaoCreditoDividaAtiva> _dividasAtiva = new List<RecuperacaoCreditoDividaAtiva>();

        internal static RecuperacaoCreditoBuilder CriarUmaNovaRecuperacaoCredito()
        {
            return new RecuperacaoCreditoBuilder();
        }

        internal RecuperacaoCreditoBuilder ComRecuperacaoCreditoID(int recuperacaoCreditoID)
        {
            _recuperacaoCreditoID = recuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComRecuperacaoCreditoCalendarioID(int recuperacaoCreditoCalendarioID)
        {
            _recuperacaoCreditoCalendarioID = recuperacaoCreditoCalendarioID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComRecuperacaoCreditoCalendario(RecuperacaoCreditoCalendario calendario)
        {
            _calendario = calendario;
            _recuperacaoCreditoCalendarioID = calendario.RecuperacaoCreditoCalendarioID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito tipoDividaRecuperacaoCreditoValorID)
        {
            _tipoDividaRecuperacaoCreditoValorID = tipoDividaRecuperacaoCreditoValorID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            _nome = pessoa.Nome;
            _cpfCnpj = pessoa.CpfCnpj;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComRazaoSocial(string razaoSocial)
        {
            _razaoSocial = razaoSocial;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComCpfCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAINumero(string numero)
        {
            _processoAINumero = numero;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAIDataUltimoJulgamento(DateTime dataUltimoJulgamento)
        {
            _processoAIDataUltimoJulgamento = dataUltimoJulgamento;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAIPenalidadeID(int penalidadeID)
        {
            _processoAIPenalidadeID = penalidadeID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAIPenalidade(Penalidade penalidade)
        {
            _processoAIPenalidade = penalidade;
            _processoAIPenalidadeID = penalidade.PenalidadeID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAISituacaoPenalidade(ESituacaoPenalidadeRecuperacaoCreditoProcessoAI situacaoPenalidadeValorID)
        {
            _processoAISituacaoPenalidadeValorID = situacaoPenalidadeValorID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAIAno(int ano)
        {
            _processoAIAno = ano;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComNumeroTermo(string numeroTermo)
        {
            _numeroTermo = numeroTermo;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComValorTermoCelebrado(decimal valorTermoCelebrado)
        {
            _valorTermoCelebrado = valorTermoCelebrado;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComDataCelebracaoTermo(DateTime dataCelebracaoTermo)
        {
            _dataCelebracaoTermo = dataCelebracaoTermo;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComQuantidadeTotalParcelasTermo(int quantidadeTotalParcelasTermo)
        {
            _quantidadeTotalParcelasTermo = quantidadeTotalParcelasTermo;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComQuantidadeTotalParcelasPagasTermo(int quantidadeTotalParcelasPagasTermo)
        {
            _quantidadeTotalParcelasPagasTermo = quantidadeTotalParcelasPagasTermo;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComValorParcelaTermo(decimal valorParcelaTermo)
        {
            _valorParcelaTermo = valorParcelaTermo;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComValorTotalJurosTermo(decimal valorTotalJurosTermo)
        {
            _valorTotalJurosTermo = valorTotalJurosTermo;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComValorTotalDevido(decimal valorTotalDevido)
        {
            _valorTotalDevido = valorTotalDevido;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComValorTotalDevidoComDesconto(decimal valorTotalDevidoComDesconto)
        {
            _valorTotalDevidoComDesconto = valorTotalDevidoComDesconto;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComValorTotalJurosComDesconto(decimal valorTotalJurosComDesconto)
        {
            _valorTotalJurosComDesconto = valorTotalJurosComDesconto;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComTitulo(Titulo titulo)
        {
            _titulo = titulo;
            _tituloID = titulo.TituloID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComValorDevido(decimal valorDevido)
        {
            _valorDevido = valorDevido;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComValorTotalJuros(decimal valorTotalJuros)
        {
            _valorTotalJuros = valorTotalJuros;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComTotalParcelas(int totalParcelas)
        {
            _totalParcelas = totalParcelas;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComPorcentagemDescontoJuros(decimal porcentagemDescontoJuros)
        {
            _porcentagemDescontoJuros = porcentagemDescontoJuros;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComTotalParcelasPagas(int totalParcelasPagas)
        {
            _totalParcelasPagas = totalParcelasPagas;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioColaboradorCREAID(int usuarioColaboradorCREAID)
        {
            _usuarioColaboradorCREAID = usuarioColaboradorCREAID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioColaboradorCREA(Usuario usuarioColaboradorCREA)
        {
            _usuarioColaboradorCREA = usuarioColaboradorCREA;
            _usuarioColaboradorCREAID = usuarioColaboradorCREA.UsuarioID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioDevedorID(int usuarioDevedorID)
        {
            _usuarioDevedorID = usuarioDevedorID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioDevedor(Usuario usuarioDevedor)
        {
            _usuarioDevedor = usuarioDevedor;
            _usuarioDevedorID = usuarioDevedor.UsuarioID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioRepresentanteLegalID(int usuarioRepresentanteLegalID)
        {
            _usuarioRepresentanteLegalID = usuarioRepresentanteLegalID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioRepresentanteLegal(Usuario usuarioRepresentanteLegal)
        {
            _usuarioRepresentanteLegal = usuarioRepresentanteLegal;
            _usuarioRepresentanteLegalID = usuarioRepresentanteLegal.UsuarioID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComIdentificacaoRepresentanteLegal(string identificacaoRepresentanteLegal)
        {
            _identificacaoRepresentanteLegal = identificacaoRepresentanteLegal;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioPrimeiraTestemunhaID(int usuarioPrimeiraTestemunhaID)
        {
            _usuarioPrimeiraTestemunhaID = usuarioPrimeiraTestemunhaID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioPrimeiraTestemunha(Usuario usuarioPrimeiraTestemunha)
        {
            _usuarioPrimeiraTestemunha = usuarioPrimeiraTestemunha;
            _usuarioPrimeiraTestemunhaID = usuarioPrimeiraTestemunha.UsuarioID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioSegundaTestemunhaID(int usuarioSegundaTestemunhaID)
        {
            _usuarioSegundaTestemunhaID = usuarioSegundaTestemunhaID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioSegundaTestemunha(Usuario usuarioSegundaTestemunha)
        {
            _usuarioSegundaTestemunha = usuarioSegundaTestemunha;
            _usuarioSegundaTestemunhaID = usuarioSegundaTestemunha.UsuarioID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComPasso(EPassoRecuperacaoCredito passoValorID)
        {
            _passoValorID = passoValorID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComSituacao(ESituacaoRecuperacaoCredito situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComSituacaoPagamento(ESituacaoPagamentoRecuperacaoCredito situacaoPagamentoValorID)
        {
            _situacaoPagamentoValorID = situacaoPagamentoValorID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComDataVencimentoPrimeiraParcela(DateTime dataVencimentoPrimeiraParcela)
        {
            _dataVencimentoPrimeiraParcela = dataVencimentoPrimeiraParcela;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal RecuperacaoCreditoBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            _processoAdmDocumento = processoAdmDocumento;
            return this;
        }

        internal RecuperacaoCreditoBuilder AdicionarParcela(RecuperacaoCreditoParcela parcela)
        {
            _parcelas.Add(parcela);
            return this;
        }

        internal RecuperacaoCreditoBuilder AdicionarParcelaTermoConfissao(RecuperacaoCreditoParcelaTermo recuperacaoCreditoParcelaTermo)
        {
            _parcelasTermoConfissao.Add(recuperacaoCreditoParcelaTermo);
            return this;
        }

        internal RecuperacaoCreditoBuilder AdicionarDividaAtiva(RecuperacaoCreditoDividaAtiva dividaAtiva)
        {
            _dividasAtiva.Add(dividaAtiva);
            return this;
        }

        internal RecuperacaoCreditoBuilder AdicionarAnuidade(RecuperacaoCreditoAnuidade anuidade)
        {
            _anuidades.Add(anuidade);
            return this;
        }

        internal RecuperacaoCredito Criar()
        {
            return new RecuperacaoCredito
            {
                Anuidades = _anuidades,
                Calendario = _calendario,
                CpfCnpj = _cpfCnpj,
                DataCadastro = _dataCadastro,
                DataCelebracaoTermo = _dataCelebracaoTermo,
                DataVencimentoPrimeiraParcela = _dataVencimentoPrimeiraParcela,
                DividasAtivas = _dividasAtiva,
                Nome = _nome,
                NumeroTermo = _numeroTermo,
                Parcelas = _parcelas,
                Pessoa = _pessoa,
                PessoaID = _pessoaID,
                PorcentagemDescontoJuros = _porcentagemDescontoJuros,
                ProcessoAdministrativo = _processoAdministrativo,
                ProcessoAdministrativoID = _processoAdministrativoID,
                ProcessoAIDataUltimoJulgamento = _processoAIDataUltimoJulgamento,
                ProcessoAINumero = _processoAINumero,
                ProcessoAIAno = _processoAIAno,
                ProcessoAIPenalidadeID = _processoAIPenalidadeID,
                ProcessoAISituacaoPenalidadeValorID = _processoAISituacaoPenalidadeValorID,
                ProcessoAIPenalidade = _processoAIPenalidade,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                ProcessoAdmDocumento = _processoAdmDocumento,
                QuantidadeTotalParcelasPagasTermo = _quantidadeTotalParcelasPagasTermo,
                QuantidadeTotalParcelasTermo = _quantidadeTotalParcelasTermo,
                RazaoSocial = _razaoSocial,
                RecuperacaoCreditoCalendarioID = _recuperacaoCreditoCalendarioID,
                RecuperacaoCreditoID = _recuperacaoCreditoID,
                SituacaoValorID = _situacaoValorID,
                SituacaoPagamentoValorID = _situacaoPagamentoValorID,
                TipoDividaRecuperacaoCreditoValorID = _tipoDividaRecuperacaoCreditoValorID,
                Titulo = _titulo,
                TituloID = _tituloID,
                TotalParcelas = _totalParcelas,
                TotalParcelasPagas = _totalParcelasPagas,
                PassoValorID = _passoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                UsuarioColaboradorCREA = _usuarioColaboradorCREA,
                UsuarioColaboradorCREAID = _usuarioColaboradorCREAID,
                UsuarioDevedor = _usuarioDevedor,
                UsuarioDevedorID = _usuarioDevedorID,
                UsuarioPrimeiraTestemunha = _usuarioPrimeiraTestemunha,
                UsuarioPrimeiraTestemunhaID = _usuarioPrimeiraTestemunhaID,
                UsuarioRepresentanteLegalID = _usuarioRepresentanteLegalID,
                UsuarioRepresentanteLegal = _usuarioRepresentanteLegal,
                IdentificacaoRepresentanteLegal = _identificacaoRepresentanteLegal,
                UsuarioSegundaTestemunha = _usuarioSegundaTestemunha,
                UsuarioSegundaTestemunhaID = _usuarioSegundaTestemunhaID,
                ValorDevido = _valorDevido,
                ValorParcelaTermo = _valorParcelaTermo,
                ValorTermoCelebrado = _valorTermoCelebrado,
                ValorTotalJuros = _valorTotalJuros,
                ValorTotalJurosTermo = _valorTotalJurosTermo,
                ParcelasTermoConfissao = _parcelasTermoConfissao,
                ValorTotalDevido = _valorTotalDevido,
                ValorTotalDevidoComDesconto = _valorTotalDevidoComDesconto,
                ValorTotalJurosComDesconto = _valorTotalJurosComDesconto
            };
        }
    }
}