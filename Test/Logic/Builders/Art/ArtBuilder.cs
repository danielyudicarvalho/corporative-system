namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Receituario;
    using System;
    using System.Collections.Generic;

    internal class ArtBuilder
    {
        private int _artID;
        private ETipoArt _tipoArtValorID;
        private string _numero;
        private int? _artVinculadaID;
        private int? _artSubstituidaID;
        private string _numeroArtVinculada;
        private int? _artComplementarID;
        private ETipoVinculoParticipacaoTecnica? _tipoVinculoParticipacaoTecnicaValorID;
        private ETipoParticipacaoTecnica? _tipoParticipacaoTecnicaValorID;
        private int? _empresaContratadaID;
        private int _profissionalID;
        private string _observacao;
        private int? _entidadeClasseID;
        private bool? _lei9307;
        private bool? _decreto5296;
        private bool? _possuiContratosSubEmpreitada;
        private int? _tituloFinanceiroID;
        private ESituacaoART _situacaoValorID;
        private DateTime? _dataConclusao;
        private DateTime? _dataBaixa;
        private DateTime? _dataCancelamento;
        private EMotivosCancelamentoART? _motivoCancelamentoValorID;
        private int? _usuarioCancelamentoID;
        private bool _ehAposteriori;
        private string _numeroArtSubstituida;
        private int? _usuarioAprovouDeferiuSubID;
        private string _motivoIndeferimentoSubstituicao;
        private bool _excluido;
        private DateTime? _dataExclusao;
        private int? _faixaContrato;
        private int? _faixaPagamento;
        private int? _faixaCriterioCobrancaID;
        private int? _numeroSubstituicoes;
        private decimal? _valorPrimeiraSubstituicaoLegado;
        private DateTime? _dataTransmissao;
        private DateTime? _dataTransmissaoBaixa;
        private DateTime? _dataTransmissaoCancelamento;
        private DateTime? _dataTransmissaoAnulacao;
        private bool _substituicaoDoSistemaLegado;
        private string _cpfProfissional;
        private string _rnpProfissional;
        private string _nomeProfissional;
        private string _numeroRegistroProfissional;
        private string _numeroVistoProfissional;
        private string _cnpjEmpresaContratada;
        private string _nomeEmpresaContratada;
        private string _razaoSocialEmpresaContratada;
        private string _numeroRegistroEmpresaContratada;
        private string _numeroVistoEmpresaContratada;
        private string _cnpjEntidadeClasse;
        private string _nomeEntidadeClasse;
        private string _razaoSocialEntidadeClasse;
        private int? qtdMaximaRA;
        private int? saldoRA;
        private DateTime? dataValidadeSaldoRA;
        private EmpresaSistema _empresaContratada;
        private ProfissionalSistema _profissional;
        private PessoaJuridica _entidadeClasse;
        private Art _artComplementar;
        private Art _artSubstituida;
        private Art _artVinculada;
        private Titulo _tituloFinanceiro;
        private Usuario _usuarioAprovouDeferiuSubstituicao;
        private Usuario _usuarioCancelamento;
        private ArtSubstituicao _artSubstituicao;
        private FaixaCriterioCobranca _faixaCriterioCobranca;
        private readonly List<AtividadeTecnicaArt> _atividadesTecnicas = new List<AtividadeTecnicaArt>();
        private readonly List<Art> _complementares = new List<Art>();
        private readonly List<Art> _vinculadas = new List<Art>();
        private readonly List<CertidaoAcervoTecnico> _certidoes = new List<CertidaoAcervoTecnico>();
        private readonly List<TituloProfissionalArt> _titulos = new List<TituloProfissionalArt>();
        private readonly List<SolicitacaoItemArt> _solicitacoesItemArt = new List<SolicitacaoItemArt>();
        private readonly List<QuadroTecnico> _quadrosTecnicos = new List<QuadroTecnico>();
        private readonly List<BlocoReceitaAgronomica> _blocosReceitaAgronomica = new List<BlocoReceitaAgronomica>();
        private readonly List<ContratanteArt> _contratantes = new List<ContratanteArt>();

        internal static ArtBuilder CriarUmaNovaArt()
        {
            return new ArtBuilder();
        }

        internal ArtBuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal ArtBuilder ComTipoArt(ETipoArt tipoArtValorID)
        {
            _tipoArtValorID = tipoArtValorID;
            return this;
        }

        internal ArtBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal ArtBuilder ComArtVinculadaID(int artVinculadaID)
        {
            _artVinculadaID = artVinculadaID;
            return this;
        }

        internal ArtBuilder ComNumeroArtVinculada(string numeroArtVinculada)
        {
            _numeroArtVinculada = numeroArtVinculada;
            return this;
        }

        internal ArtBuilder ComArtVinculada(Art artVinculada)
        {
            _artVinculada = artVinculada;
            _artVinculadaID = artVinculada.ArtID;
            _numeroArtVinculada = artVinculada.Numero;
            return this;
        }

        internal ArtBuilder ComArtSubstituidaID(int artSubstituidaID)
        {
            _artSubstituidaID = artSubstituidaID;
            return this;
        }

        internal ArtBuilder ComNumeroArtSubstituida(string numeroArtSubstituida)
        {
            _numeroArtSubstituida = numeroArtSubstituida;
            return this;
        }

        internal ArtBuilder ComArtSubstituida(Art artSubstituida)
        {
            _artSubstituida = artSubstituida;
            _artSubstituidaID = artSubstituida.ArtID;
            _numeroArtSubstituida = artSubstituida.Numero;
            return this;
        }

        internal ArtBuilder ComArtComplementarID(int artComplementarID)
        {
            _artComplementarID = artComplementarID;
            return this;
        }

        internal ArtBuilder ComArtComplementar(Art artComplementar)
        {
            _artComplementar = artComplementar;
            _artComplementarID = artComplementar.ArtID;
            return this;
        }

        internal ArtBuilder ComTipoVinculoParticipacaoTecnica(ETipoVinculoParticipacaoTecnica tipoVinculoParticipacaoTecnicaValorID)
        {
            _tipoVinculoParticipacaoTecnicaValorID = tipoVinculoParticipacaoTecnicaValorID;
            return this;
        }

        internal ArtBuilder ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica tipoParticipacaoTecnicaValorID)
        {
            _tipoParticipacaoTecnicaValorID = tipoParticipacaoTecnicaValorID;
            return this;
        }

        internal ArtBuilder ComEmpresaContratadaID(int empresaContratadaID)
        {
            _empresaContratadaID = empresaContratadaID;
            return this;
        }

        internal ArtBuilder ComEmpresaContratada(EmpresaSistema empresaContratada)
        {
            _empresaContratada = empresaContratada;
            _empresaContratadaID = empresaContratada.PessoaID;
            return this;
        }

        internal ArtBuilder SendoSubstituicaoDoSistemaLegado()
        {
            _substituicaoDoSistemaLegado = true;
            return this;
        }

        internal ArtBuilder ComCpfProfissional(string cpfProfissional)
        {
            _cpfProfissional = cpfProfissional;
            return this;
        }

        internal ArtBuilder ComRnpProfissional(string rnpProfissional)
        {
            _rnpProfissional = rnpProfissional;
            return this;
        }

        internal ArtBuilder ComNomeProfissional(string nomeProfissional)
        {
            _nomeProfissional = nomeProfissional;
            return this;
        }

        internal ArtBuilder ComNumeroRegistroProfissional(string numeroRegistroProfissional)
        {
            _numeroRegistroProfissional = numeroRegistroProfissional;
            return this;
        }

        internal ArtBuilder ComNumeroVistoProfissional(string numeroVistoProfissional)
        {
            _numeroVistoProfissional = numeroVistoProfissional;
            return this;
        }

        internal ArtBuilder ComCnpjEmpresaContratada(string cnpjEmpresaContratada)
        {
            _cnpjEmpresaContratada = cnpjEmpresaContratada;
            return this;
        }

        internal ArtBuilder ComNomeEmpresaContratada(string nomeEmpresaContratada)
        {
            _nomeEmpresaContratada = nomeEmpresaContratada;
            return this;
        }

        internal ArtBuilder ComRazaoSocialEmpresaContratada(string razaoSocialEmpresaContratada)
        {
            _razaoSocialEmpresaContratada = razaoSocialEmpresaContratada;
            return this;
        }

        internal ArtBuilder ComNumeroRegistroEmpresaContratada(string numeroRegistroEmpresaContratada)
        {
            _numeroRegistroEmpresaContratada = numeroRegistroEmpresaContratada;
            return this;
        }

        internal ArtBuilder ComNumeroVistoEmpresaContratada(string numeroVistoEmpresaContratada)
        {
            _numeroVistoEmpresaContratada = numeroVistoEmpresaContratada;
            return this;
        }

        internal ArtBuilder ComCnpjEntidadeClasse(string cnpjEntidadeClasse)
        {
            _cnpjEntidadeClasse = cnpjEntidadeClasse;
            return this;
        }

        internal ArtBuilder ComNomeEntidadeClasse(string nomeEntidadeClasse)
        {
            _nomeEntidadeClasse = nomeEntidadeClasse;
            return this;
        }

        internal ArtBuilder ComRazaoSocialEntidadeClasse(string razaoSocialEntidadeClasse)
        {
            _razaoSocialEntidadeClasse = razaoSocialEntidadeClasse;
            return this;
        }

        internal ArtBuilder ComProfissionalID(int profissionalID)
        {
            _profissionalID = profissionalID;
            return this;
        }

        internal ArtBuilder ComProfissional(ProfissionalSistema profissional)
        {
            _profissional = profissional;
            _profissionalID = profissional.PessoaID;
            return this;
        }

        internal ArtBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal ArtBuilder ComEntidadeClasseID(int entidadeClasseID)
        {
            _entidadeClasseID = entidadeClasseID;
            return this;
        }

        internal ArtBuilder ComEntidadeClasse(PessoaJuridica entidadeClasse)
        {
            _entidadeClasse = entidadeClasse;
            _entidadeClasseID = entidadeClasse.PessoaID;
            return this;
        }

        internal ArtBuilder ComLei9307()
        {
            _lei9307 = true;
            return this;
        }

        internal ArtBuilder ComDecreto5296()
        {
            _decreto5296 = true;
            return this;
        }

        internal ArtBuilder ComContratosSubEmpreitada()
        {
            _possuiContratosSubEmpreitada = true;
            return this;
        }

        internal ArtBuilder ComTituloFinanceiroID(int tituloFinanceiroID)
        {
            _tituloFinanceiroID = tituloFinanceiroID;
            return this;
        }

        internal ArtBuilder ComTituloFinanceiro(Titulo tituloFinanceiro)
        {
            _tituloFinanceiro = tituloFinanceiro;
            _tituloFinanceiroID = tituloFinanceiro.TituloID;
            return this;
        }

        internal ArtBuilder ComSituacao(ESituacaoART situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ArtBuilder ComDataConclusao(DateTime dataConclusao)
        {
            _dataConclusao = dataConclusao;
            return this;
        }

        internal ArtBuilder ComDataBaixa(DateTime dataBaixa)
        {
            _dataBaixa = dataBaixa;
            return this;
        }

        internal ArtBuilder ComDataCancelamento(DateTime dataCancelamento)
        {
            _dataCancelamento = dataCancelamento;
            return this;
        }

        internal ArtBuilder ComMotivoCancelamento(EMotivosCancelamentoART motivoCancelamentoValorID)
        {
            _motivoCancelamentoValorID = motivoCancelamentoValorID;
            return this;
        }

        internal ArtBuilder ComUsuarioCancelamentoID(int usuarioCancelamentoID)
        {
            _usuarioCancelamentoID = usuarioCancelamentoID;
            return this;
        }

        internal ArtBuilder ComUsuarioCancelamento(Usuario usuarioCancelamento)
        {
            _usuarioCancelamento = usuarioCancelamento;
            _usuarioCancelamentoID = usuarioCancelamento.UsuarioID;
            return this;
        }

        internal ArtBuilder Aposteriori()
        {
            _ehAposteriori = true;
            return this;
        }

        internal ArtBuilder ComUsuarioAprovouDeferiuSubID(int usuarioAprovouDeferiuSubID)
        {
            _usuarioAprovouDeferiuSubID = usuarioAprovouDeferiuSubID;
            return this;
        }

        internal ArtBuilder ComUsuarioAprovouDeferiuSubstituicao(Usuario usuarioAprovouDeferiuSubstituicao)
        {
            _usuarioAprovouDeferiuSubstituicao = usuarioAprovouDeferiuSubstituicao;
            _usuarioAprovouDeferiuSubID = usuarioAprovouDeferiuSubstituicao.UsuarioID;
            return this;
        }

        internal ArtBuilder ComMotivoIndeferimentoSubstituicao(string motivoIndeferimentoSubstituicao)
        {
            _motivoIndeferimentoSubstituicao = motivoIndeferimentoSubstituicao;
            return this;
        }

        internal ArtBuilder Excluida()
        {
            _excluido = true;
            return this;
        }

        internal ArtBuilder ComDataExclusao(DateTime dataExclusao)
        {
            _dataExclusao = dataExclusao;
            return this;
        }

        internal ArtBuilder ComFaixaContrato(int faixaContrato)
        {
            _faixaContrato = faixaContrato;
            return this;
        }

        internal ArtBuilder ComFaixaPagamento(int faixaPagamento)
        {
            _faixaPagamento = faixaPagamento;
            return this;
        }

        internal ArtBuilder ComFaixaCriterioCobrancaID(int faixaCriterioCobrancaID)
        {
            _faixaCriterioCobrancaID = faixaCriterioCobrancaID;
            return this;
        }

        internal ArtBuilder ComFaixaCriterioCobranca(FaixaCriterioCobranca faixaCriterioCobranca)
        {
            _faixaCriterioCobranca = faixaCriterioCobranca;
            _faixaCriterioCobrancaID = faixaCriterioCobranca.FaixaCriterioCobrancaID;
            return this;
        }

        internal ArtBuilder ComNumeroSubstituicoes(int numeroSubstituicoes)
        {
            _numeroSubstituicoes = numeroSubstituicoes;
            return this;
        }

        internal ArtBuilder ComValorPrimeiraSubstituicaoLegado(decimal valorPrimeiraSubstituicaoLegado)
        {
            _valorPrimeiraSubstituicaoLegado = valorPrimeiraSubstituicaoLegado;
            return this;
        }


        internal ArtBuilder ComSaldoRA(int saldoRA)
        {
            this.saldoRA = saldoRA;
            return this;
        }

        internal ArtBuilder ComQtdMaximaRA(int qtdMaximaRA)
        {
            this.qtdMaximaRA = qtdMaximaRA;
            return this;
        }

        internal ArtBuilder ComDataValidadeSaldoRA(DateTime dataValidadeSaldoRA)
        {
            this.dataValidadeSaldoRA = dataValidadeSaldoRA;
            return this;
        }

        internal ArtBuilder ComDataTransmissao(DateTime dataTransmissao)
        {
            _dataTransmissao = dataTransmissao;
            return this;
        }

        internal ArtBuilder ComDataTransmissaoBaixa(DateTime dataTransmissaoBaixa)
        {
            _dataTransmissaoBaixa = dataTransmissaoBaixa;
            return this;
        }

        internal ArtBuilder ComDataTransmissaoCancelamento(DateTime dataTransmissaoCancelamento)
        {
            _dataTransmissaoCancelamento = dataTransmissaoCancelamento;
            return this;
        }

        internal ArtBuilder ComDataTransmissaoAnulacao(DateTime dataTransmissaoAnulacao)
        {
            _dataTransmissaoAnulacao = dataTransmissaoAnulacao;
            return this;
        }

        internal ArtBuilder ComArtSubstituicao(ArtSubstituicao artSubstituicao)
        {
            _artSubstituicao = artSubstituicao;
            return this;
        }

        internal ArtBuilder AdicionarAtividadeTecnica(AtividadeTecnicaArt atividadeTecnicaArt)
        {
            _atividadesTecnicas.Add(atividadeTecnicaArt);
            return this;
        }

        internal ArtBuilder AdicionarArtComplementar(Art artComplementar)
        {
            _complementares.Add(artComplementar);
            return this;
        }

        internal ArtBuilder AdicionarArtVinculada(Art artVinculada)
        {
            _vinculadas.Add(artVinculada);
            return this;
        }

        internal ArtBuilder AdicionarCertidaoAcervoTecnico(CertidaoAcervoTecnico certidaoAcervoTecnico)
        {
            _certidoes.Add(certidaoAcervoTecnico);
            return this;
        }

        internal ArtBuilder AdicionarTituloProfissional(TituloProfissionalArt tituloProfissionalArt)
        {
            _titulos.Add(tituloProfissionalArt);
            return this;
        }

        internal ArtBuilder AdicionarSolicitacaoItem(SolicitacaoItemArt solicitacaoItemArt)
        {
            _solicitacoesItemArt.Add(solicitacaoItemArt);
            return this;
        }

        internal ArtBuilder AdicionarQuadroTecnico(QuadroTecnico quadroTecnico)
        {
            _quadrosTecnicos.Add(quadroTecnico);
            return this;
        }

        internal ArtBuilder AdicionarBlocoReceitaAgronomica(BlocoReceitaAgronomica blocoReceitaAgronomica)
        {
            _blocosReceitaAgronomica.Add(blocoReceitaAgronomica);
            return this;
        }

        internal ArtBuilder AdicionarContratante(ContratanteArt contratanteArt)
        {
            _contratantes.Add(contratanteArt);
            return this;
        }

        internal Art Criar()
        {
            return new Art
            {
                ArtID = _artID,
                TipoArtValorID = _tipoArtValorID,
                Numero = _numero,
                Profissional = _profissional,
                ProfissionalID = _profissionalID,
                SituacaoValorID = _situacaoValorID,
                DataCancelamento = _dataCancelamento,
                MotivoCancelamentoValorID = _motivoCancelamentoValorID,
                UsuarioCancelamentoID = _usuarioCancelamentoID,
                ArtSubstituida = _artSubstituida,
                ArtSubstituidaID = _artSubstituidaID,
                NumeroSubstituicoes = _numeroSubstituicoes,
                EmpresaContratada = _empresaContratada,
                EmpresaContratadaID = _empresaContratadaID,
                TipoParticipacaoTecnicaValorID = _tipoParticipacaoTecnicaValorID,
                Contratantes = _contratantes,
                ArtComplementar = _artComplementar,
                ArtComplementarID = _artComplementarID,
                AtividadesTecnicas = _atividadesTecnicas,
                ArtSubstituicao = _artSubstituicao,
                ArtVinculada = _artVinculada,
                ArtVinculadaID = _artVinculadaID,
                BlocosReceitaAgronomica = _blocosReceitaAgronomica,
                Certidoes = _certidoes,
                Complementares = _complementares,
                DataBaixa = _dataBaixa,
                DataConclusao = _dataConclusao,
                DataExclusao = _dataExclusao,
                DataTransmissao = _dataTransmissao,
                DataTransmissaoAnulacao = _dataTransmissaoAnulacao,
                DataTransmissaoBaixa = _dataTransmissaoBaixa,
                DataTransmissaoCancelamento = _dataTransmissaoCancelamento,
                Decreto5296 = _decreto5296,
                EhAposteriori = _ehAposteriori,
                EntidadeClasse = _entidadeClasse,
                EntidadeClasseID = _entidadeClasseID,
                Excluido = _excluido,
                FaixaContrato = _faixaContrato,
                FaixaCriterioCobranca = _faixaCriterioCobranca,
                FaixaCriterioCobrancaID = _faixaCriterioCobrancaID,
                FaixaPagamento = _faixaPagamento,
                Lei9307 = _lei9307,
                MotivoIndeferimentoSubstituicao = _motivoIndeferimentoSubstituicao,
                NumeroArtSubstituida = _numeroArtSubstituida,
                NumeroRegistroVistoProfissional = _motivoIndeferimentoSubstituicao,
                NumeroArtVinculada = _numeroArtVinculada,
                Observacao = _observacao,
                PossuiContratosSubEmpreitada = _possuiContratosSubEmpreitada,
                QuadrosTecnicos = _quadrosTecnicos,
                SolicitacoesItemArt = _solicitacoesItemArt,
                TipoVinculoParticipacaoTecnicaValorID = _tipoVinculoParticipacaoTecnicaValorID,
                TituloFinanceiro = _tituloFinanceiro,
                TituloFinanceiroID = _tituloFinanceiroID,
                Titulos = _titulos,
                UsuarioAprovouDeferiuSubID = _usuarioAprovouDeferiuSubID,
                UsuarioAprovouDeferiuSubstituicao = _usuarioAprovouDeferiuSubstituicao,
                ValorPrimeiraSubstituicaoLegado = _valorPrimeiraSubstituicaoLegado,
                Vinculadas = _vinculadas,
                UsuarioCancelamento = _usuarioCancelamento,
                CnpjEmpresaContratada = _cnpjEmpresaContratada,
                CnpjEntidadeClasse = _cnpjEntidadeClasse,
                NomeEmpresaContratada = _nomeEmpresaContratada,
                NomeEntidadeClasse = _nomeEntidadeClasse,
                SubstituicaoDoSistemaLegado = _substituicaoDoSistemaLegado,
                CpfProfissional = _cpfProfissional,
                RnpProfissional = _rnpProfissional,
                NumeroRegistroProfissional = _numeroRegistroProfissional,
                NumeroVistoProfissional = _numeroVistoProfissional,
                NumeroRegistroEmpresaContratada = _numeroRegistroEmpresaContratada,
                NumeroVistoEmpresaContratada = _numeroVistoEmpresaContratada,
                RazaoSocialEmpresaContratada = _razaoSocialEmpresaContratada,
                RazaoSocialEntidadeClasse = _razaoSocialEntidadeClasse,
                NomeProfissional = _nomeProfissional,
                SaldoRA = saldoRA,
                QtdMaximaRA = qtdMaximaRA,
                DataValidadeSaldoRA = dataValidadeSaldoRA
            };
        }
    }
}