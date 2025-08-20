namespace Test.Logic.Builders.Diaria.Reembolso
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;

    internal class DiariaReembolsoBuilder
    {
        private int _diariaReembolsoID;
        private int _diariaSolicitacaoID;
        private long _protocoloID;
        private decimal _valor;
        private int? _sumarioAnexoID;
        private string _justificativa;
        public int? _diariaMotivoIndeferimentoID;
        private ESituacaoDiariaReembolsoAnalise? _situacaoAnaliseValorID;
        private string _justificativaAnalise;
        private DateTime? _dataAnalise;
        private int? _usuarioAnaliseID;
        private string _justificativaIndeferimento;
        private DateTime? _dataAutorizacao;
        private int? _usuarioAutorizadorID;
        private int? _diariaAutorizadorID;
        private ESituacaoDiariaReembolsoAutorizacao? _situacaoAutorizacaoValorID;
        private ESituacaoDiariaReembolso _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private DiariaSolicitacao _solicitacao;
        private Protocolo _protocolo;
        private SumarioAnexo _anexo;
        private DiariaMotivo _motivo;
        private Usuario _usuarioAnalise;
        private Usuario _usuarioAutorizador;
        private DiariaAutorizador _autorizador;
        private readonly List<Anexo> _anexos = new List<Anexo>();
        private readonly List<DiariaMotivo> _motivosRejeicao = new List<DiariaMotivo>();
        private readonly List<DiariaReembolsoHistorico> _historicos = new List<DiariaReembolsoHistorico>();

        internal static DiariaReembolsoBuilder CriarUmaNovaDiariaReembolso()
        {
            return new DiariaReembolsoBuilder();
        }

        internal DiariaReembolsoBuilder ComDiariaReembolsoID(int diariaReembolsoID)
        {
            _diariaReembolsoID = diariaReembolsoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal DiariaReembolsoBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal DiariaReembolsoBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal DiariaReembolsoBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            _sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComAnexo(SumarioAnexo anexo)
        {
            _anexo = anexo;
            _sumarioAnexoID = anexo.SumarioAnexoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DiariaReembolsoBuilder ComSituacaoAnalise(ESituacaoDiariaReembolsoAnalise situacaoAnaliseValorID)
        {
            _situacaoAnaliseValorID = situacaoAnaliseValorID;
            return this;
        }

        internal DiariaReembolsoBuilder ComJustificativaAnalise(string justificativaAnalise)
        {
            _justificativaAnalise = justificativaAnalise;
            return this;
        }

        internal DiariaReembolsoBuilder ComDataAnalise(DateTime dataAnalise)
        {
            _dataAnalise = dataAnalise;
            return this;
        }

        internal DiariaReembolsoBuilder ComUsuarioAnaliseID(int usuarioAnaliseID)
        {
            _usuarioAnaliseID = usuarioAnaliseID;
            return this;
        }

        internal DiariaReembolsoBuilder ComUsuarioAnalise(Usuario usuarioAnalise)
        {
            _usuarioAnalise = usuarioAnalise;
            _usuarioAnaliseID = usuarioAnalise.UsuarioID;
            return this;
        }

        internal DiariaReembolsoBuilder ComDiariaMotivoIndeferimentoID(int diariaMotivoIndeferimentoID)
        {
            _diariaMotivoIndeferimentoID = diariaMotivoIndeferimentoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComMotivoIndeferimento(DiariaMotivo motivoIndeferimento)
        {
            _motivo = motivoIndeferimento;
            _diariaMotivoIndeferimentoID = motivoIndeferimento.DiariaMotivoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComSituacaoAutorizacao(ESituacaoDiariaReembolsoAutorizacao situacaoAutorizacaoValorID)
        {
            _situacaoAutorizacaoValorID = situacaoAutorizacaoValorID;
            return this;
        }

        internal DiariaReembolsoBuilder ComJustificativaIndeferimento(string justificativaIndeferimento)
        {
            _justificativaIndeferimento = justificativaIndeferimento;
            return this;
        }

        internal DiariaReembolsoBuilder ComDataAutorizacao(DateTime dataAutorizacao)
        {
            _dataAutorizacao = dataAutorizacao;
            return this;
        }

        internal DiariaReembolsoBuilder ComUsuarioAutorizacaoID(int usuarioAutorizacaoID)
        {
            _usuarioAutorizadorID = usuarioAutorizacaoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComUsuarioAutorizacao(Usuario usuarioAutorizacao)
        {
            _usuarioAutorizador = usuarioAutorizacao;
            _usuarioAutorizadorID = usuarioAutorizacao.UsuarioID;
            return this;
        }

        internal DiariaReembolsoBuilder ComDiariaAutorizadorID(int diariaAutorizadorID)
        {
            _diariaAutorizadorID = diariaAutorizadorID;
            return this;
        }

        internal DiariaReembolsoBuilder ComAutorizador(DiariaAutorizador autorizador)
        {
            _autorizador = autorizador;
            _diariaAutorizadorID = autorizador.DiariaAutorizadorID;
            return this;
        }

        internal DiariaReembolsoBuilder ComSituacao(ESituacaoDiariaReembolso situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaReembolsoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaReembolsoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaReembolsoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal DiariaReembolsoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal DiariaReembolsoBuilder AdicionarAnexo(Anexo anexo)
        {
            _anexos.Add(anexo);
            return this;
        }

        internal DiariaReembolsoBuilder AdicionarMotivoRejeicao(DiariaMotivo motivo)
        {
            _motivosRejeicao.Add(motivo);
            return this;
        }

        internal DiariaReembolsoBuilder AdicionarHistorico(DiariaReembolsoHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal DiariaReembolso Criar()
        {
            return new DiariaReembolso
            {
                Anexo = _anexo,
                Anexos = _anexos,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                DiariaReembolsoID = _diariaReembolsoID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                Justificativa = _justificativa,
                Protocolo = _protocolo,
                ProtocoloID = _protocoloID,
                SituacaoValorID = _situacaoValorID,
                Solicitacao = _solicitacao,
                SumarioAnexoID = _sumarioAnexoID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID,
                Valor = _valor,
                MotivosRejeicao = _motivosRejeicao,
                DiariaMotivoIndeferimentoID = _diariaMotivoIndeferimentoID,
                MotivoIndeferimento = _motivo,
                Historicos = _historicos,
                JustificativaAnalise = _justificativaAnalise,
                SituacaoAnaliseValorID = _situacaoAnaliseValorID,
                DataAnalise = _dataAnalise,
                UsuarioAnalise = _usuarioAnalise,
                UsuarioAnaliseID = _usuarioAnaliseID,
                DataAutorizacao = _dataAutorizacao,
                JustificativaIndeferimento = _justificativaIndeferimento,
                SituacaoAutorizacaoValorID = _situacaoAutorizacaoValorID,
                UsuarioAutorizador = _usuarioAutorizador,
                UsuarioAutorizadorID = _usuarioAutorizadorID,
                Autorizador = _autorizador,
                DiariaAutorizadorID = _diariaAutorizadorID
            };
        }
    }
}