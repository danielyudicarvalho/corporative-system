namespace Test.Logic.Builders.Processo.Administrativo
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Domain.Logic.Entities.Processo.Administrativo.Relacionado;
    using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;

    internal class ProcessoAdministrativoBuilder
    {
        private int _processoAdministrativoID;
        private int processoAdministrativoAnexadoID;
        private string _numeroProtocolo;
        private DateTime? _dataGeracaoProtocolo;
        private DateTime _dataCadastro;
        private long? _protocoloID;
        private string _assunto;
        private string _areaInteressadaDescricao;
        private int _areaInteressadaID;
        private int _areaOrigemID;
        private int _areaAtualID;
        private ESituacaoProcessoAdministrativo _situacaoValorID;
        private ENivelAcessoProcessoAdministrativo _nivelAcessoValorID;
        private int _servicoID;
        private int? _usuarioRecebimentoAtualID;
        private int? _usuarioAtualizacaoID;
        private int? _atribuidoAoUsuarioID;
        private int? _processoMotivoID;
        private string _descricao;
        private ENaturezaProcessoAdministrativo _naturezaProcessoAdministrativo;
        private EAcaoProcessoAdministrativo _ultimaAcaoValorID;
        private Protocolo _protocolo;
        private Area _areaInteressada;
        private Area _areaOrigem;
        private Area _areaAtual;
        private Servico _servico;
        private Usuario _usuarioRecebimentoAtual;
        private Usuario _atribuidoAoUsuario;
        private Usuario _usuarioAtualizacao;
        private ProcessoMotivo _processoMotivo;
        private ProcessoAdministrativo processoAnexado;

        private readonly List<ProcessoAdmHistorico> _historicos = new List<ProcessoAdmHistorico>();
        private readonly List<ProcessoAdmInteressado> _interessados = new List<ProcessoAdmInteressado>();
        private readonly List<ProcessoAdmMonitor> _monitores = new List<ProcessoAdmMonitor>();
        private readonly List<ProcessoAdmNivelAcesso> _nivelAcessos = new List<ProcessoAdmNivelAcesso>();
        private readonly List<ProcessoAdmDocumento> _documentos = new List<ProcessoAdmDocumento>();
        private readonly List<ProcessoAdmRelacionado> _processosRelacionados = new List<ProcessoAdmRelacionado>();
        private readonly List<ProcessoAdmTipoPublicacao> _tipoPublicacoes = new List<ProcessoAdmTipoPublicacao>();
        private readonly List<ProcessoAutoInfracao> _processosAutoInfracao = new List<ProcessoAutoInfracao>();
        private readonly List<ProcessoAdmPostagem> _controleDePostagens = new List<ProcessoAdmPostagem>();
        private readonly IList<ProcessoAdministrativo> processosAnexos = new List<ProcessoAdministrativo>();
        private readonly IList<ProcessoAdmVolume> volumes = new List<ProcessoAdmVolume>();

        internal static ProcessoAdministrativoBuilder CriarUmNovoProcessoAdministrativo()
        {
            return new ProcessoAdministrativoBuilder();
        }

        internal ProcessoAdministrativoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComProcessoAdministrativoAnexadoID(int processoAdministrativoAnexadoID)
        {
            this.processoAdministrativoAnexadoID = processoAdministrativoAnexadoID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComProcessoAdministrativoAnexado(ProcessoAdministrativo processoAdministrativoAnexado)
        {
            processoAnexado = processoAdministrativoAnexado;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComNumeroProtocolo(string numeroProtocolo)
        {
            _numeroProtocolo = numeroProtocolo;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComDataGeracaoProtocolo(DateTime dataGeracaoProtocolo)
        {
            _dataGeracaoProtocolo = dataGeracaoProtocolo;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAreaInteressadaID(int areaInteressadaID)
        {
            _areaInteressadaID = areaInteressadaID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAreaInteressada(Area areaInteressada)
        {
            _areaInteressada = areaInteressada;
            _areaInteressadaID = areaInteressada.AreaID;
            _areaInteressadaDescricao = areaInteressada.Descricao;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAreaOrigemID(int areaOrigemID)
        {
            _areaOrigemID = areaOrigemID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAreaOrigem(Area areaOrigem)
        {
            _areaOrigem = areaOrigem;
            _areaOrigemID = areaOrigem.AreaID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAreaAtualID(EArea areaAtualID)
        {
            _areaAtualID = (int)areaAtualID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAreaAtualID(int areaAtualID)
        {
            _areaAtualID = areaAtualID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAreaAtual(Area areaAtual)
        {
            _areaAtual = areaAtual;
            _areaAtualID = areaAtual.AreaID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComSituacao(ESituacaoProcessoAdministrativo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComNivelAcesso(ENivelAcessoProcessoAdministrativo nivelAcessoValorID)
        {
            _nivelAcessoValorID = nivelAcessoValorID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComServico(Servico servico)
        {
            _servico = servico;
            _servicoID = servico.ServicoID;
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarProcessoAutoInfracao(ProcessoAutoInfracao processo)
        {
            _processosAutoInfracao.Add(processo);
            return this;
        }


        internal ProcessoAdministrativoBuilder ComUsuarioRecebimentoAtual(Usuario usuarioRecebimentoAtual)
        {
            _usuarioRecebimentoAtual = usuarioRecebimentoAtual;
            _usuarioRecebimentoAtualID = usuarioRecebimentoAtual.UsuarioID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComUsuarioRecebimentoAtualID(int usuarioRecebimentoAtualID)
        {
            _usuarioRecebimentoAtualID = usuarioRecebimentoAtualID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComUsuarioAtualizacao(Usuario usuarioAtualizacao)
        {
            _usuarioAtualizacao = usuarioAtualizacao;
            _usuarioAtualizacaoID = _usuarioAtualizacao.UsuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAtribuidoAoUsuario(Usuario atribuidoAoUsuario)
        {
            _atribuidoAoUsuario = atribuidoAoUsuario;
            _atribuidoAoUsuarioID = atribuidoAoUsuario.UsuarioID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComProcessoMotivo(ProcessoMotivo processoMotivo)
        {
            _processoMotivo = processoMotivo;
            _processoMotivoID = processoMotivo.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarHistorico(ProcessoAdmHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarInteressado(ProcessoAdmInteressado interessado)
        {
            _interessados.Add(interessado);
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarProcessoRelacionado(ProcessoAdmRelacionado relacionado)
        {
            _processosRelacionados.Add(relacionado);
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarMonitor(ProcessoAdmMonitor monitor)
        {
            _monitores.Add(monitor);
            return this;
        }

        internal ProcessoAdministrativoBuilder ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo naturezaProcessoAdministrativo)
        {
            _naturezaProcessoAdministrativo = naturezaProcessoAdministrativo;
            return this;
        }

        internal ProcessoAdministrativoBuilder ComUltimaAcao(EAcaoProcessoAdministrativo ultimaAcaoValorID)
        {
            _ultimaAcaoValorID = ultimaAcaoValorID;
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarNivelAcesso(ProcessoAdmNivelAcesso nivelAcesso)
        {
            _nivelAcessos.Add(nivelAcesso);
            return this;
        }

        internal ProcessoAdministrativoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarDocumento(ProcessoAdmDocumento documento)
        {
            _documentos.Add(documento);
            return this;
        }

        internal ProcessoAdministrativoBuilder ComAssunto(string assunto)
        {
            _assunto = assunto;
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarTipoPublicacao(ProcessoAdmTipoPublicacao tipoPublicacao)
        {
            _tipoPublicacoes.Add(tipoPublicacao);
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarProcessoAdmPostagem(ProcessoAdmPostagem processoAdmPostagem)
        {
            _controleDePostagens.Add(processoAdmPostagem);
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarProcessoAnexo(ProcessoAdministrativo processoAdm)
        {
            processosAnexos.Add(processoAdm);
            return this;
        }

        internal ProcessoAdministrativoBuilder AdicionarVolume(ProcessoAdmVolume volume)
        {
            volumes.Add(volume);
            return this;
        }

        internal ProcessoAdministrativo Criar()
        {
            return new ProcessoAdministrativo
            {
                Servico = _servico,
                ProcessoMotivo = _processoMotivo,
                Protocolo = _protocolo,
                AreaInteressada = _areaInteressada,
                AreaAtualID = _areaAtualID,
                AreaAtual = _areaAtual,
                ServicoID = _servicoID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                NivelAcessoValorID = _nivelAcessoValorID,
                AreaInteressadaID = _areaInteressadaID,
                ProtocoloID = _protocoloID,
                ProcessoMotivoID = _processoMotivoID,
                SituacaoValorID = _situacaoValorID,
                AreaInteressadaDescricao = _areaInteressadaDescricao,
                UsuarioAtribuicao = _atribuidoAoUsuario,
                UsuarioAtribuicaoID = _atribuidoAoUsuarioID,
                NumeroProtocolo = _numeroProtocolo,
                UsuarioRecebimentoAtual = _usuarioRecebimentoAtual,
                UsuarioRecebimentoAtualID = _usuarioRecebimentoAtualID,
                AreaOrigem = _areaOrigem,
                AreaOrigemID = _areaOrigemID,
                DataGeracaoProtocolo = _dataGeracaoProtocolo,
                NaturezaProcessoAdministrativo = _naturezaProcessoAdministrativo,
                UltimaAcaoValorID = _ultimaAcaoValorID,
                Historicos = _historicos,
                Interessados = _interessados,
                Monitores = _monitores,
                NivelAcessos = _nivelAcessos,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioAtualizacao = _usuarioAtualizacao,
                Descricao = _descricao,
                Documentos = _documentos,
                DataCadastro = _dataCadastro,
                Assunto = _assunto,
                ProcessosOrigemRelacionados = _processosRelacionados,
                TipoPublicacoes = _tipoPublicacoes,
                ProcessosAutoInfracao = _processosAutoInfracao,
                ControleDePostagens = _controleDePostagens,
                ProcessosAnexos = processosAnexos,
                ProcessoAdministrativoAnexadoID = processoAdministrativoAnexadoID,
                ProcessoAdministrativoAnexado = processoAnexado,
                Volumes = volumes
            };
        }
    }
}