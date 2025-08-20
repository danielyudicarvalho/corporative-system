namespace Test.Logic.Builders.Processo.Administrativo
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo;

    internal class ProcessoAdmHistoricoBuilder
    {
        private int _processoAdmHistoricoID;
        private int _processoAdministrativoID;
        private EAcaoProcessoAdministrativo _acaoValorID;
        private int _usuarioAcaoID;
        private DateTime _dataAcao;
        private string _areaInteressadaDescricao;
        private int? _areaInteressadaID;
        private string _assunto;
        private string _numeroProtocolo;
        private DateTime? _dataGeracaoProtocolo;
        private int? _areaAtualID;
        private int? _areaOrigemID;
        private ESituacaoProcessoAdministrativo? _situacaoValorID;
        private int? _servicoID;
        private int? _usuarioRecebimentoAtualID;
        private int? _usuarioAtribuicaoID;
        private ENivelAcessoProcessoAdministrativo? _nivelAcessoValorID;
        private string _descricao;
        private int? _processoMotivoID;
        private ProcessoAdministrativo _processoAdministrativo;
        private Usuario _usuarioAcao;
        private Usuario _usuarioRecebimentoAtual;
        private Usuario _usuarioAtribuicao;
        private Area _areaInteressada;
        private Area _areaAtual;
        private Area _areaOrigem;
        private Servico _servico;
        private ProcessoMotivo _processoMotivo;

        internal static ProcessoAdmHistoricoBuilder CriarUmNovoProcessoAdmHistorico()
        {
            return new ProcessoAdmHistoricoBuilder();
        }

        internal ProcessoAdmHistoricoBuilder ComProcessoAdmHistoricoID(int processoAdmHistoricoID)
        {
            _processoAdmHistoricoID = processoAdmHistoricoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAcao(EAcaoProcessoAdministrativo acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComUsuarioAcaoID(int usuarioAcaoID)
        {
            _usuarioAcaoID = usuarioAcaoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComDataAcao(DateTime dataAcao)
        {
            _dataAcao = dataAcao;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAreaInteressadaDescricao(string areaInteressadaDescricao)
        {
            _areaInteressadaDescricao = areaInteressadaDescricao;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAreaInteressadaID(int areaInteressadaID)
        {
            _areaInteressadaID = areaInteressadaID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComNumeroProtocolo(string numeroProtocolo)
        {
            _numeroProtocolo = numeroProtocolo;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComDataGeracaoProtocolo(DateTime dataGeracaoProtocolo)
        {
            _dataGeracaoProtocolo = dataGeracaoProtocolo;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAreaAtualID(int areaAtualID)
        {
            _areaAtualID = areaAtualID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAreaOrigemID(int areaOrigemID)
        {
            _areaOrigemID = areaOrigemID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComSituacao(ESituacaoProcessoAdministrativo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComUsuarioRecebimentoAtualID(int usuarioRecebimentoAtualID)
        {
            _usuarioRecebimentoAtualID = usuarioRecebimentoAtualID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComUsuarioAtribuicaoID(int usuarioAtribuicaoID)
        {
            _usuarioAtribuicaoID = usuarioAtribuicaoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComNivelAcesso(ENivelAcessoProcessoAdministrativo nivelAcessoValorID)
        {
            _nivelAcessoValorID = nivelAcessoValorID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComUsuarioAcao(Usuario usuarioAcao)
        {
            _usuarioAcao = usuarioAcao;
            _usuarioAcaoID = usuarioAcao.UsuarioID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComUsuarioRecebimentoAtual(Usuario usuarioRecebimentoAtual)
        {
            _usuarioRecebimentoAtual = usuarioRecebimentoAtual;
            _usuarioRecebimentoAtualID = usuarioRecebimentoAtual.UsuarioID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComUsuarioAtribuicao(Usuario usuarioAtribuicao)
        {
            _usuarioAtribuicao = usuarioAtribuicao;
            _usuarioAtribuicaoID = usuarioAtribuicao.UsuarioID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAreaInteressada(Area areaInteressada)
        {
            _areaInteressada = areaInteressada;
            _areaInteressadaID = areaInteressada.AreaID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAreaAtual(Area areaAtual)
        {
            _areaAtual = areaAtual;
            _areaAtualID = areaAtual.AreaID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAreaOrigem(Area areaOrigem)
        {
            _areaOrigem = areaOrigem;
            _areaOrigemID = areaOrigem.AreaID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComServico(Servico servico)
        {
            _servico = servico;
            _servicoID = servico.ServicoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComProcessoMotivo(ProcessoMotivo processoMotivo)
        {
            _processoMotivo = processoMotivo;
            _processoMotivoID = processoMotivo.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAdmHistoricoBuilder ComAssunto(string assunto)
        {
            _assunto = assunto;
            return this;
        }

        internal ProcessoAdmHistorico Criar()
        {
            return new ProcessoAdmHistorico
            {
                AcaoValorID = _acaoValorID,
                AreaAtual = _areaAtual,
                AreaAtualID = _areaAtualID,
                AreaInteressada = _areaInteressada,
                AreaInteressadaDescricao = _areaInteressadaDescricao,
                AreaInteressadaID = _areaInteressadaID,
                AreaOrigem = _areaOrigem,
                AreaOrigemID = _areaOrigemID,
                DataAcao = _dataAcao,
                DataGeracaoProtocolo = _dataGeracaoProtocolo,
                Descricao = _descricao,
                NivelAcessoValorID = _nivelAcessoValorID,
                NumeroProtocolo = _numeroProtocolo,
                ProcessoAdmHistoricoID = _processoAdmHistoricoID,
                ProcessoMotivo = _processoMotivo,
                ProcessoMotivoID = _processoMotivoID,
                ProcessoAdministrativo = _processoAdministrativo,
                ProcessoAdministrativoID = _processoAdministrativoID,
                Servico = _servico,
                ServicoID = _servicoID,
                SituacaoValorID = _situacaoValorID,
                UsuarioAcao = _usuarioAcao,
                UsuarioAcaoID = _usuarioAcaoID,
                UsuarioAtribuicao = _usuarioAtribuicao,
                UsuarioAtribuicaoID = _usuarioAtribuicaoID,
                UsuarioRecebimentoAtual = _usuarioRecebimentoAtual,
                UsuarioRecebimentoAtualID = _usuarioRecebimentoAtualID,
                Assunto = _assunto
            };
        }
    }
}