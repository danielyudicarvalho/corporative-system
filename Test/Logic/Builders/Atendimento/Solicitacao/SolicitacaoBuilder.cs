namespace Test.Logic.Builders.Atendimento.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Financeiro;
    using System.Collections.Generic;

    internal class SolicitacaoBuilder
    {
        private int _solicitacaoID;
        private int _servicoID;
        private int _pessoaID;
        private ESituacaoSolicitacao _situacaoValorID;
        private long? _protocoloID;
        private ETipoEntregaDocumento? _tipoEntregaDocumentoValorID;
        private int? _municipioID;
        private bool? _comRegistroAtestado;
        private bool? _comBaixaArt;
        private EMotivosCancelamentoART? _motivoCancelamentoArtValorID;
        private string _justificativaExcepcionalidade;
        private int? _pessoaJuridicaExcepcionalidadeID;
        private Servico _servico;
        private Pessoa _pessoa;
        private Protocolo _protocolo;
        private Municipio _municipio;
        private SolicitacaoMotivo _solicitacaoMotivo;
        private SolicitacaoPessoaJuridica _solicitacaoPessoaJuridica;
        private Processo _processo;
        private PessoaJuridica _pessoaJuridicaExcepcionalidade;
        private readonly List<SolicitacaoItem> _itens = new List<SolicitacaoItem>();
        private readonly List<SolicitacaoSituacao> _situacoes = new List<SolicitacaoSituacao>();
        private readonly List<Titulo> _titulos = new List<Titulo>();
        private readonly List<SolicitacaoItemRegistro> _registros = new List<SolicitacaoItemRegistro>();
        private readonly List<SolicitacaoItemArt> _arts = new List<SolicitacaoItemArt>();

        internal static SolicitacaoBuilder CriarUmaNovaSolicitacao()
        {
            return new SolicitacaoBuilder();
        }

        internal SolicitacaoBuilder ComSolicitacaoID(int solicitacaoID)
        {
            _solicitacaoID = solicitacaoID;
            return this;
        }

        internal SolicitacaoBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal SolicitacaoBuilder ComServico(Servico servico)
        {
            _servico = servico;
            _servicoID = servico.ServicoID;
            return this;
        }

        internal SolicitacaoBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal SolicitacaoBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            return this;
        }

        internal SolicitacaoBuilder ComSituacao(ESituacaoSolicitacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal SolicitacaoBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal SolicitacaoBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal SolicitacaoBuilder ComTipoEntregaDocumento(ETipoEntregaDocumento tipoEntregaDocumentoValorID)
        {
            _tipoEntregaDocumentoValorID = tipoEntregaDocumentoValorID;
            return this;
        }

        internal SolicitacaoBuilder ComMunicipioID(int municipioID)
        {
            _municipioID = municipioID;
            return this;
        }

        internal SolicitacaoBuilder ComMunicipio(Municipio municipio)
        {
            _municipio = municipio;
            _municipioID = municipio.MunicipioID;
            return this;
        }

        internal SolicitacaoBuilder ComRegistroAtestado()
        {
            _comRegistroAtestado = true;
            return this;
        }

        internal SolicitacaoBuilder ComBaixaArt()
        {
            _comBaixaArt = true;
            return this;
        }

        internal SolicitacaoBuilder ComMotivoCancelamentoArt(EMotivosCancelamentoART motivoCancelamentoArtValorID)
        {
            _motivoCancelamentoArtValorID = motivoCancelamentoArtValorID;
            return this;
        }

        internal SolicitacaoBuilder ComJustificativaExcepcionalidade(string justificativaExcepcionalidade)
        {
            _justificativaExcepcionalidade = justificativaExcepcionalidade;
            return this;
        }

        internal SolicitacaoBuilder ComPessoaJuridicaExcepcionalidadeID(int pessoaJuridicaExcepcionalidadeID)
        {
            _pessoaJuridicaExcepcionalidadeID = pessoaJuridicaExcepcionalidadeID;
            return this;
        }

        internal SolicitacaoBuilder ComPessoaJuridicaExcepcionalidade(PessoaJuridica pessoaJuridicaExcepcionalidade)
        {
            _pessoaJuridicaExcepcionalidade = pessoaJuridicaExcepcionalidade;
            _pessoaJuridicaExcepcionalidadeID = pessoaJuridicaExcepcionalidade.PessoaID;
            return this;
        }

        internal SolicitacaoBuilder ComSolicitacaoMotivo(SolicitacaoMotivo solicitacaoMotivo)
        {
            _solicitacaoMotivo = solicitacaoMotivo;
            return this;
        }

        internal SolicitacaoBuilder ComProcesso(Processo processo)
        {
            _processo = processo;
            return this;
        }

        internal SolicitacaoBuilder ComSolicitacaoPessoaJuridica(SolicitacaoPessoaJuridica solicitacaoPessoaJuridica)
        {
            _solicitacaoPessoaJuridica = solicitacaoPessoaJuridica;
            return this;
        }

        internal SolicitacaoBuilder AdicionarSolicitacaoItem(SolicitacaoItem solicitacaoItem)
        {
            _itens.Add(solicitacaoItem);
            return this;
        }

        internal SolicitacaoBuilder AdicionarSolicitacaoSituacao(SolicitacaoSituacao solicitacaoSituacao)
        {
            _situacoes.Add(solicitacaoSituacao);
            return this;
        }

        internal SolicitacaoBuilder AdicionarTitulo(Titulo titulo)
        {
            _titulos.Add(titulo);
            return this;
        }

        internal SolicitacaoBuilder AdicionarSolicitacaoItemRegistro(SolicitacaoItemRegistro solicitacaoItemRegistro)
        {
            _registros.Add(solicitacaoItemRegistro);
            return this;
        }

        internal SolicitacaoBuilder AdicionarSolicitacaoItemArt(SolicitacaoItemArt solicitacaoItemArt)
        {
            _arts.Add(solicitacaoItemArt);
            return this;
        }

        internal Solicitacao Criar()
        {
            return new Solicitacao
            {
                Arts = _arts,
                ComBaixaArt = _comBaixaArt,
                ComRegistroAtestado = _comRegistroAtestado,
                Itens = _itens,
                JustificativaExcepcionalidade = _justificativaExcepcionalidade,
                MotivoCancelamentoArtValorID = _motivoCancelamentoArtValorID,
                Municipio = _municipio,
                MunicipioID = _municipioID,
                Pessoa = _pessoa,
                PessoaID = _pessoaID,
                PessoaJuridicaExcepcionalidade = _pessoaJuridicaExcepcionalidade,
                PessoaJuridicaExcepcionalidadeID = _pessoaJuridicaExcepcionalidadeID,
                Processo = _processo,
                Protocolo = _protocolo,
                ProtocoloID = _protocoloID,
                Registros = _registros,
                Servico = _servico,
                ServicoID = _servicoID,
                SituacaoValorID = _situacaoValorID,
                Situacoes = _situacoes,
                SolicitacaoID = _solicitacaoID,
                SolicitacaoMotivo = _solicitacaoMotivo,
                SolicitacaoPessoaJuridica = _solicitacaoPessoaJuridica,
                TipoEntregaDocumentoValorID = _tipoEntregaDocumentoValorID,
                Titulos = _titulos
            };
        }
    }
}