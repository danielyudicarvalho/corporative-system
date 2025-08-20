namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System;
    using System.Collections.Generic;

    internal class ProcessoAIJulgamentoBuilder
    {
        private int _processoAIJulgamentoID;
        private int _processoAutoInfracaoID;
        private int _processoAIInstanciaJulgadoraID;
        private ENivelInstanciaProcesso _nivelInstanciaValorID;
        private DateTime _dataEnvioInstancia;
        private int? _processoAIJulgamentoRelatorID;
        private int? _processoAIJulgamentoInstrucaoTecnicaID;
        private int? _relatorProcessoID;
        private DateTime? _dataRecebimentoRelator;
        private DateTime? _dataConclusaoRelator;
        private int? _exercicioSessao;
        private int? _numeroSessao;
        private ETipoSessao? _tipoSessaoValorID;
        private int? _processoAdmDocumentoID;
        private DateTime? _dataDecisaoInstancia;
        private ESituacaoPenalidade? _situacaoPenalidadeValorID;
        private int? _processoMotivoID;
        private bool _geradoOficioManual;
        private int? _processoAIJulgamentoAnteriorID;
        private int? _tituloID;
        private ESituacaoProcessoAIJulgamento _situacaoValorID;
        private int? _processoAdmPostagemID;
        private DateTime? dataPrevisaoTermoInicial;
        private ProcessoAutoInfracao _processoAutoInfracao;
        private ProcessoAIInstanciaJulgadora _processoAIInstanciaJulgadora;
        private ProcessoAIJulgamentoRelator _processoAIJulgamentoRelator;
        private ProcessoAIJulgamentoInstrucaoTecnica _instrucaoTecnica;
        private ProfissionalSistema _relatorProcesso;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private ProcessoAIJulgamento _processoAIJulgamentoAnterior;
        private ProcessoMotivo _processoMotivo;
        private Titulo _titulo;
        private ProcessoAdmPostagem _postagem;
        private Anexo _anexo;
        private readonly List<ProcessoAIJulgamentoInstrucaoTecnica> _historicoInstrucaoTecnicas = new List<ProcessoAIJulgamentoInstrucaoTecnica>();
        private readonly List<ProcessoAIJulgamentoRelator> _historicoRelatores = new List<ProcessoAIJulgamentoRelator>();
        private readonly List<ProcessoAIJulgamentoOficio> _oficios = new List<ProcessoAIJulgamentoOficio>();
        private readonly List<ProcessoAIJulgamentoHistoricoPenalidade> _historicoPenalidades = new List<ProcessoAIJulgamentoHistoricoPenalidade>();

        internal static ProcessoAIJulgamentoBuilder CriarUmNovoProcessoAIJulgamento()
        {
            return new ProcessoAIJulgamentoBuilder();
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAIJulgamentoID(int processoAIJulgamentoID)
        {
            _processoAIJulgamentoID = processoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoMotivo(ProcessoMotivo processoMotivo)
        {
            _processoMotivo = processoMotivo;
            _processoMotivoID = processoMotivo.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAutoInfracaoID(int processoAutoInfracaoID)
        {
            _processoAutoInfracaoID = processoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAutoInfracao(ProcessoAutoInfracao processoAutoInfracao)
        {
            _processoAutoInfracao = processoAutoInfracao;
            _processoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAIInstanciaJulgadoraID(int processoAIInstanciaJulgadoraID)
        {
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadora processoAIInstanciaJulgadora)
        {
            _processoAIInstanciaJulgadora = processoAIInstanciaJulgadora;
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadora.ProcessoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora tipoInstanciaJulgadora)
        {
            _processoAIInstanciaJulgadora = _processoAIInstanciaJulgadora ?? new ProcessoAIInstanciaJulgadora();
            _processoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID = tipoInstanciaJulgadora;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComNivelInstancia(ENivelInstanciaProcesso nivelInstanciaValorID)
        {
            _nivelInstanciaValorID = nivelInstanciaValorID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComDataEnvioInstancia(DateTime dataEnvioInstancia)
        {
            _dataEnvioInstancia = dataEnvioInstancia;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComRelatorProcessoID(int relatorProcessoID)
        {
            _relatorProcessoID = relatorProcessoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComRelatorProcesso(ProfissionalSistema relatorProcesso)
        {
            _relatorProcesso = relatorProcesso;
            _relatorProcessoID = relatorProcesso.PessoaID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComDataRecebimentoRelator(DateTime dataRecebimentoRelator)
        {
            _dataRecebimentoRelator = dataRecebimentoRelator;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComDataConclusaoRelator(DateTime dataConclusaoRelator)
        {
            _dataConclusaoRelator = dataConclusaoRelator;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComDataPrevisaoTermoInicial(DateTime dataPrevisaoTermoInicial)
        {
            this.dataPrevisaoTermoInicial = dataPrevisaoTermoInicial;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComExercicioSessao(int exercicioSessao)
        {
            _exercicioSessao = exercicioSessao;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComNumeroSessao(int numeroSessao)
        {
            _numeroSessao = numeroSessao;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComTipoSessao(ETipoSessao tipoSessaoValorID)
        {
            _tipoSessaoValorID = tipoSessaoValorID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComDataDecisaoInstancia(DateTime dataDecisaoInstancia)
        {
            _dataDecisaoInstancia = dataDecisaoInstancia;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComSituacaoPenalidade(ESituacaoPenalidade situacaoPenalidadeValorID)
        {
            _situacaoPenalidadeValorID = situacaoPenalidadeValorID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComSituacao(ESituacaoProcessoAIJulgamento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAIJulgamentoAnteriorID(int processoAIJulgamentoAnteriorID)
        {
            _processoAIJulgamentoAnteriorID = processoAIJulgamentoAnteriorID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAIJulgamentoAnterior(ProcessoAIJulgamento processoAIJulgamentoAnterior)
        {
            _processoAIJulgamentoAnterior = processoAIJulgamentoAnterior;
            _processoAIJulgamentoAnteriorID = processoAIJulgamentoAnterior.ProcessoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAIJulgamentoRelatorID(int processoAIJulgamentoRelatorID)
        {
            _processoAIJulgamentoRelatorID = processoAIJulgamentoRelatorID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAIJulgamentoRelator(ProcessoAIJulgamentoRelator processoAIJulgamentoRelator)
        {
            _processoAIJulgamentoRelator = processoAIJulgamentoRelator;
            _processoAIJulgamentoRelatorID = processoAIJulgamentoRelator.ProcessoAIJulgamentoRelatorID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComTitulo(Titulo titulo)
        {
            _titulo = titulo;
            _tituloID = titulo.TituloID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAdmPostagemID(int processoAdmPostagemID)
        {
            _processoAdmPostagemID = processoAdmPostagemID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAdmPostagem(ProcessoAdmPostagem processoAdmPostagem)
        {
            _postagem = processoAdmPostagem;
            _processoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComOficioGeradoManual()
        {
            _geradoOficioManual = true;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder AdicionarOficio(ProcessoAIJulgamentoOficio processoAIJulgamentoOficio)
        {
            _oficios.Add(processoAIJulgamentoOficio);
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComProcessoAIJulgamentoInstrucaoTecnicaID(int processoAIJulgamentoInstrucaoTecnicaID)
        {
            _processoAIJulgamentoInstrucaoTecnicaID = processoAIJulgamentoInstrucaoTecnicaID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder ComInstrucaoTecnica(ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnica)
        {
            _instrucaoTecnica = instrucaoTecnica;
            _processoAIJulgamentoInstrucaoTecnicaID = instrucaoTecnica.ProcessoAIJulgamentoInstrucaoTecnicaID;
            return this;
        }

        internal ProcessoAIJulgamentoBuilder AdicionarInstrucaoTecnica(ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnica)
        {
            _historicoInstrucaoTecnicas.Add(instrucaoTecnica);
            return this;
        }

        internal ProcessoAIJulgamentoBuilder AdicionarHistoricoRelator(ProcessoAIJulgamentoRelator relator)
        {
            _historicoRelatores.Add(relator);
            return this;
        }

        internal ProcessoAIJulgamentoBuilder AdicionarHistoricoPenalidade(ProcessoAIJulgamentoHistoricoPenalidade historicoPenalidade)
        {
            _historicoPenalidades.Add(historicoPenalidade);
            return this;
        }

        internal ProcessoAIJulgamento Criar()
        {
            return new ProcessoAIJulgamento
            {
                ProcessoAIInstanciaJulgadoraID = _processoAIInstanciaJulgadoraID,
                DataConclusaoRelator = _dataConclusaoRelator,
                DataDecisaoInstancia = _dataDecisaoInstancia,
                DataEnvioInstancia = _dataEnvioInstancia,
                DataRecebimentoRelator = _dataRecebimentoRelator,
                ProcessoAdmDocumento = _processoAdmDocumento,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                ExercicioSessao = _exercicioSessao,
                GeradoOficioManual = _geradoOficioManual,
                NivelInstanciaValorID = _nivelInstanciaValorID,
                NumeroSessao = _numeroSessao,
                ProcessoAIJulgamentoID = _processoAIJulgamentoID,
                ProcessoAutoInfracao = _processoAutoInfracao,
                ProcessoAutoInfracaoID = _processoAutoInfracaoID,
                ProcessoAIInstanciaJulgadora = _processoAIInstanciaJulgadora,
                RelatorProcesso = _relatorProcesso,
                RelatorProcessoID = _relatorProcessoID,
                SituacaoPenalidadeValorID = _situacaoPenalidadeValorID,
                TipoSessaoValorID = _tipoSessaoValorID,
                SituacaoValorID = _situacaoValorID,
                ProcessoAIJulgamentoAnterior = _processoAIJulgamentoAnterior,
                ProcessoAIJulgamentoAnteriorID = _processoAIJulgamentoAnteriorID,
                Anexo = _anexo,
                ProcessoAIJulgamentoRelator = _processoAIJulgamentoRelator,
                ProcessoAIJulgamentoRelatorID = _processoAIJulgamentoRelatorID,
                Titulo = _titulo,
                TituloID = _tituloID,
                Oficios = _oficios,
                Postagem = _postagem,
                ProcessoAdmPostagemID = _processoAdmPostagemID,
                ProcessoMotivo = _processoMotivo,
                ProcessoMotivoID = _processoMotivoID,
                HistoricoInstrucaoTecnicas = _historicoInstrucaoTecnicas,
                HistoricoPenalidades = _historicoPenalidades,
                HistoricoRelatores = _historicoRelatores,
                InstrucaoTecnica = _instrucaoTecnica,
                ProcessoAIJulgamentoInstrucaoTecnicaID = _processoAIJulgamentoInstrucaoTecnicaID,
                DataPrevisaoTermoInicial = dataPrevisaoTermoInicial
            };
        }
    }
}