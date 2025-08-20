namespace Test.Logic.Builders.Diaria.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using Domain.Logic.Entities.Diaria.Cotacao;
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using System;
    using System.Collections.Generic;

    internal class DiariaSolicitacaoBuilder
    {
        private Guid id;
        private int _diariaSolicitacaoID;
        private int? _diariaSolicitacaoPaiID;
        private int? _diariaSolicitacaoOrigemCopiaID;
        private int? _processoAdministrativoID;
        private long? _protocoloID;
        private int _pessoaFisicaID;
        private string _nome;
        private ETipoBeneficiario _tipoBeneficiarioValorID;
        private ETipoParticipacao _tipoParticipacaoValorID;
        private DateTime? _dataInicioEvento;
        private DateTime? _dataFimEvento;
        private bool _valorEventoPagoCrea;
        private decimal? _valorEvento;
        private int? _agendaReuniaoID;
        private string _objetivo;
        private string _justificativa;
        private int? _diariaAlcadaAprovacaoID;
        private int? _ordemAprovadorAtual;
        private int? _diariaAutorizadorID;
        private int? _usuarioAutorizadorID;
        private DateTime? _dataAutorizacao;
        private int? _diariaMotivoID;
        private string _justificativaRejeicaoCorrecao;
        private int? _diariaSolicitacaoDisponibilidadeOrcamentariaValidaID;
        private EAcaoDiariaSolicitacao _ultimaAcaoValorID;
        private int? _diariaPrestacaoContaValidaID;
        private int? _diariaDevolucaoValorValidaID;
        private DateTime? _dataPagamento;
        private ESituacaoDiariaSolicitacao _situacaoValorID;
        private DateTime? _dataConclusao;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DiariaSolicitacao _solicitacaoPai;
        private DiariaSolicitacao _solicitacaoOrigemCopia;
        private Protocolo _protocolo;
        private ProcessoAdministrativo _processoAdministrativo;
        private PessoaFisica _pessoaFisica;
        private AgendaReuniao _agendaReuniao;
        private DiariaAlcadaAprovacao _alcadaAprovacao;
        private DiariaAutorizador _autorizador;
        private DiariaMotivo _motivo;
        private DiariaSolicitacaoDisponibilidadeOrcamentaria _disponibilidadeOrcamentariaValida;
        private DiariaPrestacaoConta _prestacaoContaValida;
        private DiariaDevolucaoValor _devolucaoValorValida;
        private DiariaCotacao diariaCotacaoValida;
        private Usuario _usuarioCadastro;
        private readonly List<DiariaSolicitacaoHistorico> _historicos = new List<DiariaSolicitacaoHistorico>();
        private readonly List<DiariaSolicitacaoRoteiro> _roteiros = new List<DiariaSolicitacaoRoteiro>();
        private readonly List<DiariaSolicitacaoAnexo> _anexos = new List<DiariaSolicitacaoAnexo>();
        private readonly List<DiariaPrestacaoConta> _prestacoesDeConta = new List<DiariaPrestacaoConta>();
        private readonly List<DiariaDevolucaoValor> _devolucaoDeValores = new List<DiariaDevolucaoValor>();
        private readonly List<DiariaSolicitacaoBloqueio> _bloqueios = new List<DiariaSolicitacaoBloqueio>();
        private readonly List<DiariaCotacao> _cotacoes = new List<DiariaCotacao>();
        private readonly List<DiariaReembolso> _reembolsos = new List<DiariaReembolso>();

        internal static DiariaSolicitacaoBuilder CriarUmaNovaDiariaSolicitacao()
        {
            return new DiariaSolicitacaoBuilder();
        }

        internal DiariaSolicitacaoBuilder ComId(Guid id)
        {
            this.id = id;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaSolicitacaoPaiID(int diariaSolicitacaoPaiID)
        {
            _diariaSolicitacaoPaiID = diariaSolicitacaoPaiID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComSolicitacaoPai(DiariaSolicitacao solicitacaoPai)
        {
            _solicitacaoPai = solicitacaoPai;
            _diariaSolicitacaoPaiID = solicitacaoPai.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaSolicitacaoOrigemCopiaID(int diariaSolicitacaoOrigemCopiaID)
        {
            _diariaSolicitacaoOrigemCopiaID = diariaSolicitacaoOrigemCopiaID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComSolicitacaoOrigemCopia(DiariaSolicitacao solicitacaoOrigemCopia)
        {
            _solicitacaoOrigemCopia = solicitacaoOrigemCopia;
            _diariaSolicitacaoOrigemCopiaID = solicitacaoOrigemCopia.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComPessoaFisicaID(int pessoaFisicaID)
        {
            _pessoaFisicaID = pessoaFisicaID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComPessoaFisica(PessoaFisica pessoaFisica)
        {
            _pessoaFisica = pessoaFisica;
            _pessoaFisicaID = pessoaFisica.PessoaID;
            _nome = pessoaFisica.Nome;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComTipoBeneficiario(ETipoBeneficiario tipoBeneficiarioValorID)
        {
            _tipoBeneficiarioValorID = tipoBeneficiarioValorID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComTipoParticipacao(ETipoParticipacao tipoParticipacaoValorID)
        {
            _tipoParticipacaoValorID = tipoParticipacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDataInicioEvento(DateTime dataInicioEvento)
        {
            _dataInicioEvento = dataInicioEvento;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDataFimEvento(DateTime dataFimEvento)
        {
            _dataFimEvento = dataFimEvento;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComValorEventoPagoCrea(bool valorEventoPagoCrea)
        {
            _valorEventoPagoCrea = valorEventoPagoCrea;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComValorEvento(decimal valorEvento)
        {
            _valorEvento = valorEvento;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComAgendaReuniaoID(int agendaReuniaoID)
        {
            _agendaReuniaoID = agendaReuniaoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComAgendaReuniao(AgendaReuniao agendaReuniao)
        {
            _agendaReuniao = agendaReuniao;
            _agendaReuniaoID = agendaReuniao.AgendaReuniaoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComObjetivo(string objetivo)
        {
            _objetivo = objetivo;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComOrdemAprovadorAtual(int ordemAprovadorAtual)
        {
            _ordemAprovadorAtual = ordemAprovadorAtual;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaAlcadaAprovacaoID(int diariaAlcadaAprovacaoID)
        {
            _diariaAlcadaAprovacaoID = diariaAlcadaAprovacaoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComAlcadaAprovacao(DiariaAlcadaAprovacao alcadaAprovacao)
        {
            _alcadaAprovacao = alcadaAprovacao;
            _diariaAlcadaAprovacaoID = alcadaAprovacao.DiariaAlcadaAprovacaoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComUsuarioAutorizadorID(int usuarioAutorizadorID)
        {
            _usuarioAutorizadorID = usuarioAutorizadorID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDataAutorizacao(DateTime dataAutorizacao)
        {
            _dataAutorizacao = dataAutorizacao;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaAutorizadorID(int diariaAutorizadorID)
        {
            _diariaAutorizadorID = diariaAutorizadorID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComAutorizador(DiariaAutorizador autorizador)
        {
            _autorizador = autorizador;
            _diariaAutorizadorID = autorizador.DiariaAutorizadorID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaMotivoID(int diariaMotivoID)
        {
            _diariaMotivoID = diariaMotivoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComMotivo(DiariaMotivo motivo)
        {
            _motivo = motivo;
            _diariaMotivoID = motivo.DiariaMotivoID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComJustificativaRejeicaoCorrecao(string justificativaRejeicaoCorrecao)
        {
            _justificativaRejeicaoCorrecao = justificativaRejeicaoCorrecao;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaSolicitacaoDisponibilidadeOrcamentariaValidaID(int diariaSolicitacaoDisponibilidadeOrcamentariaValidaID)
        {
            _diariaSolicitacaoDisponibilidadeOrcamentariaValidaID = diariaSolicitacaoDisponibilidadeOrcamentariaValidaID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDisponibilidadeOrcamentariaValida(DiariaSolicitacaoDisponibilidadeOrcamentaria disponibilidadeOrcamentariaValida)
        {
            _disponibilidadeOrcamentariaValida = disponibilidadeOrcamentariaValida;
            _diariaSolicitacaoDisponibilidadeOrcamentariaValidaID = disponibilidadeOrcamentariaValida.DiariaSolicitacaoDisponibilidadeOrcamentariaID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComUltimaAcao(EAcaoDiariaSolicitacao ultimaAcaoValorID)
        {
            _ultimaAcaoValorID = ultimaAcaoValorID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaPrestacaoContaValidaID(int diariaPrestacaoContaValidaID)
        {
            _diariaPrestacaoContaValidaID = diariaPrestacaoContaValidaID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComPrestacaoContaValida(DiariaPrestacaoConta prestacaoContaValida)
        {
            _prestacaoContaValida = prestacaoContaValida;
            _diariaPrestacaoContaValidaID = prestacaoContaValida.DiariaPrestacaoContaID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDiariaDevolucaoValorValidaID(int diariaDevolucaoValorValidaID)
        {
            _diariaDevolucaoValorValidaID = diariaDevolucaoValorValidaID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDevolucaoValorValida(DiariaDevolucaoValor devolucaoValorValida)
        {
            _devolucaoValorValida = devolucaoValorValida;
            _diariaDevolucaoValorValidaID = devolucaoValorValida.DiariaDevolucaoValorID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDataPagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComSituacao(ESituacaoDiariaSolicitacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoBuilder AdicionarHistorico(DiariaSolicitacaoHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDataConclusao(DateTime dataConclusao)
        {
            this._dataConclusao = dataConclusao;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaSolicitacaoBuilder ComUsuarioCadastro(Usuario usuarioCadastro)
        {
            _usuarioCadastro = usuarioCadastro;
            _usuarioCadastroID = usuarioCadastro.UsuarioID;
            return this;
        }

        internal DiariaSolicitacaoBuilder AdicionarRoteiro(DiariaSolicitacaoRoteiro roteiro)
        {
            _roteiros.Add(roteiro);
            return this;
        }

        internal DiariaSolicitacaoBuilder AdicionarAnexo(DiariaSolicitacaoAnexo anexo)
        {
            _anexos.Add(anexo);
            return this;
        }

        internal DiariaSolicitacaoBuilder AdicionarPrestacaoConta(DiariaPrestacaoConta prestacaoConta)
        {
            _prestacoesDeConta.Add(prestacaoConta);
            return this;
        }

        internal DiariaSolicitacaoBuilder AdicionarDevolucaoValor(DiariaDevolucaoValor devolucaoValor)
        {
            _devolucaoDeValores.Add(devolucaoValor);
            return this;
        }

        internal DiariaSolicitacaoBuilder AdicionarBloqueio(DiariaSolicitacaoBloqueio bloqueio)
        {
            _bloqueios.Add(bloqueio);
            return this;
        }

        internal DiariaSolicitacaoBuilder AdicionarCotacao(DiariaCotacao cotacao)
        {
            _cotacoes.Add(cotacao);
            return this;
        }

        internal DiariaSolicitacaoBuilder ComCotacaoValida(DiariaCotacao cotacao)
        {
            diariaCotacaoValida = cotacao;
            _cotacoes.Add(cotacao);
            return this;
        }

        internal DiariaSolicitacaoBuilder AdicionarReembolso(DiariaReembolso reembolso)
        {
            _reembolsos.Add(reembolso);
            return this;
        }

        internal DiariaSolicitacao Criar()
        {
            return new DiariaSolicitacao
            {
                DataAutorizacao = _dataAutorizacao,
                UsuarioAutorizadorID = _usuarioAutorizadorID,
                Anexos = _anexos,
                AgendaReuniao = _agendaReuniao,
                AgendaReuniaoID = _agendaReuniaoID,
                AlcadaAprovacao = _alcadaAprovacao,
                Autorizador = _autorizador,
                DataFimEvento = _dataFimEvento,
                DataInicioEvento = _dataInicioEvento,
                DiariaAlcadaAprovacaoID = _diariaAlcadaAprovacaoID,
                DiariaSolicitacaoDisponibilidadeOrcamentariaValidaID = _diariaSolicitacaoDisponibilidadeOrcamentariaValidaID,
                DisponibilidadeOrcamentariaValida = _disponibilidadeOrcamentariaValida,
                DiariaAutorizadorID = _diariaAutorizadorID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                DiariaSolicitacaoPaiID = _diariaSolicitacaoPaiID,
                Historicos = _historicos,
                Justificativa = _justificativa,
                JustificativaRejeicaoCorrecao = _justificativaRejeicaoCorrecao,
                Motivo = _motivo,
                DiariaMotivoID = _diariaMotivoID,
                Nome = _nome,
                Objetivo = _objetivo,
                OrdemAprovadorAtual = _ordemAprovadorAtual,
                PessoaFisica = _pessoaFisica,
                PessoaFisicaID = _pessoaFisicaID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                ProcessoAdministrativo = _processoAdministrativo,
                Protocolo = _protocolo,
                ProtocoloID = _protocoloID,
                SituacaoValorID = _situacaoValorID,
                SolicitacaoPai = _solicitacaoPai,
                TipoBeneficiarioValorID = _tipoBeneficiarioValorID,
                TipoParticipacaoValorID = _tipoParticipacaoValorID,
                UltimaAcaoValorID = _ultimaAcaoValorID,
                ValorEvento = _valorEvento,
                ValorEventoPagoCrea = _valorEventoPagoCrea,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                Roteiros = _roteiros,
                UsuarioCadastro = _usuarioCadastro,
                DataConclusao = _dataConclusao,
                Id = id == Guid.Empty ?  Guid.NewGuid() : id,
                PrestacoesDeConta = _prestacoesDeConta,
                PrestacaoContaValida = _prestacaoContaValida,
                DiariaPrestacaoContaValidaID = _diariaPrestacaoContaValidaID,
                DiariaSolicitacaoOrigemCopiaID = _diariaSolicitacaoOrigemCopiaID,
                SolicitacaoOrigemCopia = _solicitacaoOrigemCopia,
                DevolucaoDeValores = _devolucaoDeValores,
                DevolucaoValorValida = _devolucaoValorValida,
                DiariaDevolucaoValorValidaID = _diariaDevolucaoValorValidaID,
                DiariaCotacaoValida = diariaCotacaoValida,
                Cotacoes = _cotacoes,
                Bloqueios = _bloqueios,
                Reembolsos = _reembolsos,
                DataPagamento = _dataPagamento
            };
        }
    }
}