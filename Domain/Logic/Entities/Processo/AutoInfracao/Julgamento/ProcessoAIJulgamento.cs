namespace Domain.Logic.Entities.Processo.AutoInfracao.Julgamento
{
    using Administrativo.Documento;
    using Administrativo.Postagem;
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.AutoInfracao;
    using Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using static System.DateTime;

    public class ProcessoAIJulgamento : BaseEntity
    {
        public ProcessoAIJulgamento() { }

        public ProcessoAIJulgamento(ProcessoAutoInfracao processoAutoInfracao, ENivelInstanciaProcesso nivelInstanciaValorID, ProcessoAIInstanciaJulgadora instanciaJulgadora, int usuarioID)
        {
            ProcessoAutoInfracao = processoAutoInfracao;
            ProcessoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID;
            NivelInstanciaValorID = nivelInstanciaValorID;
            ProcessoAIInstanciaJulgadora = instanciaJulgadora;
            ProcessoAIInstanciaJulgadoraID = instanciaJulgadora.ProcessoAIInstanciaJulgadoraID;
            ConfigurarCamposParaInsercao(usuarioID);
        }

        public int ProcessoAIJulgamentoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public ENivelInstanciaProcesso NivelInstanciaValorID { get; set; }
        public DateTime DataEnvioInstancia { get; set; }
        public int? ProcessoAIJulgamentoRelatorID { get; set; }
        public int? ProcessoAIJulgamentoInstrucaoTecnicaID { get; set; }
        public int? RelatorProcessoID { get; set; }
        public DateTime? DataRecebimentoRelator { get; set; }
        public DateTime? DataConclusaoRelator { get; set; }
        public int? ExercicioSessao { get; set; }
        public int? NumeroSessao { get; set; }
        public ETipoSessao? TipoSessaoValorID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public DateTime? DataDecisaoInstancia { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public bool GeradoOficioManual { get; set; }
        public int? ProcessoAIJulgamentoAnteriorID { get; set; }
        public int? TituloID { get; set; }
        public ESituacaoProcessoAIJulgamento SituacaoValorID { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataPrevisaoTermoInicial { get; set; }

        public virtual ProcessoAutoInfracao ProcessoAutoInfracao { get; set; }
        public virtual ProcessoAIInstanciaJulgadora ProcessoAIInstanciaJulgadora { get; set; }
        public virtual ProcessoAIJulgamentoRelator ProcessoAIJulgamentoRelator { get; set; }
        public virtual ProcessoAIJulgamentoInstrucaoTecnica InstrucaoTecnica { get; set; }
        public virtual ProfissionalSistema RelatorProcesso { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual ProcessoAIJulgamento ProcessoAIJulgamentoAnterior { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual Titulo Titulo { get; set; }
        public virtual ProcessoAdmPostagem Postagem { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ProcessoAIJulgamentoInstrucaoTecnica> HistoricoInstrucaoTecnicas { get; set; } = new List<ProcessoAIJulgamentoInstrucaoTecnica>();
        public virtual ICollection<ProcessoAIJulgamentoRelator> HistoricoRelatores { get; set; } = new List<ProcessoAIJulgamentoRelator>();
        public virtual ICollection<ProcessoAIJulgamentoOficio> Oficios { get; set; } = new List<ProcessoAIJulgamentoOficio>();
        public virtual ICollection<ReuniaoPautaItem> ItensDePauta { get; set; } = new List<ReuniaoPautaItem>();
        public virtual ICollection<ProcessoAIJulgamentoHistoricoPenalidade> HistoricoPenalidades { get; set; } = new List<ProcessoAIJulgamentoHistoricoPenalidade>();

        public Anexo Anexo { get; set; }
        public bool PossuiInstrucaoTecnica()
        {
            return InstrucaoTecnica?.ProcessoAdmDocumentoID != null;
        }

        public bool EhOJulgamentoValido()
        {
            return ProcessoAutoInfracao?.ProcessoAIJulgamentoValidoID == ProcessoAIJulgamentoID;
        }

        internal void VerificaSePodeCriarVinculoDePostagem()
        {
            if (ProcessoAdmPostagemID.HasValue)
                AdicionarQuebraDeRegra("Julgamento já possui vínculo de postagem!");

            if (SituacaoValorID != ESituacaoProcessoAIJulgamento.ATIVO)
                AdicionarQuebraDeRegra("Julgamento não está ativo!");

            if (!DataDecisaoInstancia.HasValue)
                AdicionarQuebraDeRegra("Data da decisão não foi informada!");

            if (!ProcessoAdmDocumentoID.HasValue)
                AdicionarQuebraDeRegra("O anexo da decisão não foi informado!");

            if (!GeradoOficioManual && Oficios.Any() && Oficios.All(x => !x.FoiAssinado()))
                AdicionarQuebraDeRegra("O ofício não foi assinado!");
        }

        internal void CriarVinculoDePostagem(int usuarioID)
        {
            VerificaSePodeCriarVinculoDePostagem();
            if (!EhValido) return;

            var postagem = new ProcessoAdmPostagem(ProcessoAutoInfracao.ProcessoAdministrativo, ProcessoAutoInfracao.ObterAutuado().Pessoa, DataDecisaoInstancia ?? MinValue, ProcessoAdmDocumentoID ?? 0, usuarioID);
            if (postagem.EstadoValido())
            {
                Postagem = postagem;
                return;
            }

            AdicionarQuebrasDeRegra(postagem.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (ProcessoAutoInfracaoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Processo de Auto de Infração!");

            if (ProcessoAIInstanciaJulgadoraID <= 0 || ProcessoAIInstanciaJulgadora == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Instância Julgadora!");

            if (NivelInstanciaValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Instância!");

            if (DataEnvioInstancia == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Envio à Instância!");

            if (DataEnvioInstancia > Today)
                AdicionarQuebraDeRegra("A Data de Envio à Instância não pode ser maior que a data atual!");

            if (ProcessoAutoInfracao.DataRecebimentoProcesso.HasValue && DataEnvioInstancia < ProcessoAutoInfracao.DataRecebimentoProcesso.Value.Date)
                AdicionarQuebraDeRegra("A Data de Envio à Instância não pode ser menor que a Data de Recebimento do Processo!");

            if ((!RelatorProcessoID.HasValue || RelatorProcessoID <= 0) && ProcessoAIInstanciaJulgadora?.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                AdicionarQuebraDeRegra("Obrigatório informar o Relator do Processo!");

            if (DataConclusaoRelator.HasValue)
            {
                if (DataConclusaoRelator == MinValue)
                    AdicionarQuebraDeRegra("A Data de Conclusão do Relato esta inválida!");

                if (DataConclusaoRelator > Today)
                    AdicionarQuebraDeRegra("A Data de Conclusão do Relato não pode ser maior que a data atual!");

                if (DataConclusaoRelator < DataRecebimentoRelator)
                    AdicionarQuebraDeRegra("A Data de Conclusão do Relato não pode ser menor que a Data de Recebimento do Relato!");
            }

            if (DataRecebimentoRelator.HasValue)
            {
                if (DataRecebimentoRelator == MinValue)
                    AdicionarQuebraDeRegra("A Data de Recebimento do Relato esta inválida!");

                if (DataRecebimentoRelator > Today)
                    AdicionarQuebraDeRegra("A Data de Recebimento do Relato não pode ser maior que a data atual!");

                if (DataRecebimentoRelator < DataEnvioInstancia)
                    AdicionarQuebraDeRegra("A Data de Recebimento do Relato não pode ser menor que a Data de Envio à Instância!");
            }

            ValidarExercicioSessao();

            if (NumeroSessao <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Número da Sessão!");

            if (TipoSessaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Sessão!");

            if (DataDecisaoInstancia == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data da Decisão da Instância!");

            if (DataDecisaoInstancia > Today)
                AdicionarQuebraDeRegra("A Data da Decisão da Instância não pode ser maior que a data atual!");

            if (DataDecisaoInstancia < DataConclusaoRelator)
                AdicionarQuebraDeRegra("A Data da Decisão da Instância não pode ser menor que a Data de Conclusão do Relato!");

            EstadoValidoSituacaoPenalidade();

            if (ProcessoAdmDocumentoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Anexo da Decisão!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        internal void ValidarParaInformarJulgamento()
        {
            EstadoValido();
            if (!EhValido) return;

            ValidarParaInformarJulgamentoOuEnviarParaJulgamento();
        }

        internal void ValidarParaEnviarParaJulgamento()
        {
            if (ProcessoAutoInfracaoID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Processo de Auto de Infração!");
                return;
            }

            if (ProcessoAIInstanciaJulgadoraID <= 0 || ProcessoAIInstanciaJulgadora == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a Instância Julgadora!");
                return;
            }

            if (NivelInstanciaValorID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a Instância!");
                return;
            }

            ValidarParaInformarJulgamentoOuEnviarParaJulgamento();
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoProcessoAIJulgamento.CANCELADO) return;

            SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void AtribuirRelator(int relatorPessoaID, int usuarioID)
        {
            VerificaSeProcessoAdmEstaNaAreaDaInstancia();
            if (!EhValido) return;

            ProcessoAIJulgamentoRelator = new ProcessoAIJulgamentoRelator(relatorPessoaID, usuarioID) { ProcessoAIJulgamentoID = ProcessoAIJulgamentoID };
            DataRecebimentoRelator = Today;
            DataConclusaoRelator = null;
            RelatorProcessoID = relatorPessoaID;

            ValidarAtribuirRelator();
        }

        internal void AtribuirAnalistaTecnico(int analistaTecnicoPessoaID, int usuarioID)
        {
            VerificaSeProcessoAdmEstaNaAreaDaInstancia();
            if (!EhValido) return;

            InstrucaoTecnica = new ProcessoAIJulgamentoInstrucaoTecnica(analistaTecnicoPessoaID, ProcessoAIJulgamentoID, usuarioID);
            if (InstrucaoTecnica.EstadoValido()) return;

            AdicionarQuebrasDeRegra(InstrucaoTecnica.ObterMensagens());
        }

        internal void InformarDecisao(ProcessoAIJulgamento decisaoJulgamento, int usuarioID)
        {
            NumeroSessao = decisaoJulgamento.NumeroSessao;
            TipoSessaoValorID = decisaoJulgamento.TipoSessaoValorID;
            ProcessoAdmDocumentoID = decisaoJulgamento.ProcessoAdmDocumentoID;
            SituacaoPenalidadeValorID = decisaoJulgamento.SituacaoPenalidadeValorID;
            ProcessoMotivo = decisaoJulgamento.ProcessoMotivo;
            ProcessoMotivoID = decisaoJulgamento.ProcessoMotivoID;
            DataDecisaoInstancia = decisaoJulgamento.DataDecisaoInstancia;
            ExercicioSessao = decisaoJulgamento.ExercicioSessao;

            ValidarDecisaoInstancia();
            if (!EhValido) return;

            AdicionarHistoricoPenalidade(new ProcessoAIJulgamentoHistoricoPenalidade(SituacaoPenalidadeValorID ?? 0, ProcessoMotivo, usuarioID));
        }

        internal void ConfigurarCamposParaInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoProcessoAIJulgamento.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public ProcessoAIJulgamentoOficio ObterUltimoOficioPorUsuarioCadastro(int usuarioID)
        {
            return Oficios.LastOrDefault(x => x.UsuarioCadastroID == usuarioID && !x.OficioEmitido);
        }

        public ProcessoAIJulgamentoOficio ObterUltimoOficioEmitidoPorUsuarioCadastro(int usuarioID)
        {
            return Oficios.LastOrDefault(x => x.UsuarioCadastroID == usuarioID && x.OficioEmitido);
        }

        internal void VerificaSePodeGerarTituloFinanceiro()
        {
            var penalidadesPermitidas = new[] { ESituacaoPenalidade.Grau_máximo, ESituacaoPenalidade.Manter_em_grau_mínimo };
            if (!SituacaoPenalidadeValorID.HasValue || !penalidadesPermitidas.Contains(SituacaoPenalidadeValorID.Value))
            {
                AdicionarQuebraDeRegra($"O julgamento não está com a penalidade {string.Join(" ou ", penalidadesPermitidas.Select(x => x.Descricao()))}!");
                return;
            }

            if (TituloID.HasValue)
                AdicionarQuebraDeRegra("O boleto para o último julgamento já foi gerado!");
        }

        internal void AtualizarAR()
        {
            if (Postagem?.UltimoControlePostagem == null) return;

            //if (NumeroAR != Postagem.UltimoControlePostagem.NumeroAR)
            //    NumeroAR = Postagem.UltimoControlePostagem.NumeroAR;

            //if (DataEnvioAR != Postagem.UltimoControlePostagem.DataPostagem)
            //    DataEnvioAR = Postagem.UltimoControlePostagem.DataPostagem;

            //if (DataRecebimentoAR != Postagem.UltimoControlePostagem.DataRecebimento)
            //    DataRecebimentoAR = Postagem.UltimoControlePostagem.DataRecebimento;
        }

        internal void AtribuirTituloFinanceiro(Titulo titulo, int usuarioID)
        {
            Titulo = titulo;
            TituloID = titulo.TituloID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void VerificaSePodeGerar2ViaBoleto()
        {
            const int numeroParcela = 1;

            if (!TituloID.HasValue || !Titulo.ObterGuiasAtivasPorParcela(numeroParcela).Select(g => g.BoletoID).FirstOrDefault().HasValue)
            {
                AdicionarQuebraDeRegra("O último julgamento não possui boleto gerado!");
                return;
            }

            var boleto = Titulo.ObterGuiasAtivasPorParcela(numeroParcela).Select(g => g.Boleto).First();
            boleto.VerificaSePodeGerarSegundaVia();
            if (boleto.EhValido) return;

            AdicionarQuebrasDeRegra(boleto.ObterMensagens());
        }

        public DateTime ObterDataRecebimentoAROuDataPublicacaoDiarioOficial()
        {
            return Postagem.DataPublicacao ?? Postagem.UltimoControlePostagem?.DataRecebimento ?? MinValue;
        }

        internal void VerificaSePossuiDataRecebimentoAROuDataPublicacaoDiarioOficial()
        {
            if (Postagem?.UltimoControlePostagem?.DataRecebimento != null && Postagem.UltimoControlePostagem.DataDevolucao == null || Postagem?.DataPublicacao != null) return;

            AdicionarQuebraDeRegra("O Processo de Auto de Infração não possui Data de Recebimento do AR ou Data da Publicação em Diário Oficial para o último julgamento ativo!");
        }

        internal void VerificaSeDecisaoFoiAssinada()
        {
            if (ProcessoAdmDocumento == null)
            {
                AdicionarQuebraDeRegra("A decisão não foi informada!");
                return;
            }

            ProcessoAdmDocumento.VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            ProcessoAdmDocumento.VerificaSeDocumentoFoiAssinado();

            if (ProcessoAdmDocumento.EhValido) return;
            AdicionarQuebrasDeRegra(ProcessoAdmDocumento.ObterMensagens());
        }

        internal void VerificaSeInstrucaoTecnicaFoiAssinada()
        {
            if (InstrucaoTecnica == null)
            {
                AdicionarQuebraDeRegra("A instrução técnica não foi informada!");
                return;
            }

            InstrucaoTecnica.VerificaSeInstrucaoTecnicaFoiAssinada();

            if (InstrucaoTecnica.EhValido) return;
            AdicionarQuebrasDeRegra(InstrucaoTecnica.ObterMensagens());
        }

        internal void AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamento julgamentoTela, int usuarioID)
        {
            var situacaoPenalidadeAnterior = SituacaoPenalidadeValorID;
            var motivoAnterior = ProcessoMotivo;

            SituacaoPenalidadeValorID = julgamentoTela.SituacaoPenalidadeValorID;
            if (new[] { ESituacaoPenalidade.Nulidade, ESituacaoPenalidade.Arquivamento }.Contains(SituacaoPenalidadeValorID ?? 0))
            {
                ProcessoMotivo = julgamentoTela.ProcessoMotivo;
                ProcessoMotivoID = julgamentoTela.ProcessoMotivoID;
            }

            EstadoValidoSituacaoPenalidade();
            if (!EhValido) return;

            if (SituacaoPenalidadeValorID != ESituacaoPenalidade.Nulidade && SituacaoPenalidadeValorID == situacaoPenalidadeAnterior)
            {
                AdicionarQuebraDeRegra("A situação da penalidade deve ser diferente da informada anteriormente!");
                return;
            }

            if ((SituacaoPenalidadeValorID == ESituacaoPenalidade.Nulidade && situacaoPenalidadeAnterior == SituacaoPenalidadeValorID && ProcessoMotivoID == motivoAnterior?.ProcessoMotivoID)
                || (SituacaoPenalidadeValorID == ESituacaoPenalidade.Arquivamento && situacaoPenalidadeAnterior == SituacaoPenalidadeValorID && ProcessoMotivoID == motivoAnterior?.ProcessoMotivoID))
            {
                AdicionarQuebraDeRegra("O motivo da situação da penalidade deve ser diferente do informado anteriormente!");
                return;
            }

            AdicionarHistoricoPenalidade(new ProcessoAIJulgamentoHistoricoPenalidade(SituacaoPenalidadeValorID ?? 0, ProcessoMotivo, usuarioID));
            if (!EhValido) return;

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void Relatar(ProcessoAIJulgamentoRelator relatoTela, bool enviandoParaJulgamento, int usuarioID)
        {
            ProcessoAIJulgamentoRelator.Relatar(relatoTela, enviandoParaJulgamento, usuarioID);
            if (!ProcessoAIJulgamentoRelator.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAIJulgamentoRelator.ObterMensagens());
                return;
            }

            if (!enviandoParaJulgamento) return;

            RelatorProcessoID = ProcessoAIJulgamentoRelator.RelatorPessoaID;
            DataConclusaoRelator = ProcessoAIJulgamentoRelator.DataConclusao;
        }

        internal void AlterarSituacaoRelato(ProcessoAIJulgamentoRelator relatoTela, int usuarioID)
        {
            if (ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA)
            {
                AdicionarQuebraDeRegra("Não é permitido alterar a situação do relato quando a instância julgadora for o plenário do CONFEA!");
                return;
            }

            ProcessoAIJulgamentoRelator.AlterarSituacaoRelato(relatoTela, usuarioID);
            if (ProcessoAIJulgamentoRelator.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoRelator.ObterMensagens());
        }

        internal void VerificaSePodeInformarDataPrevisaoTermoInicial()
        {
            if (ObterDataRecebimentoAROuDataPublicacaoDiarioOficial() == MinValue)
                AdicionarQuebraDeRegra("Para informar a data de previsão do termo inicial o julgamento deve possuir Data de recebimento do AR ou publicação em diario oficial!");
        }

        internal void InformarDataPrevisaoTermoInicial(DateTime data, int usuarioID)
        {
            VerificaSePodeInformarDataPrevisaoTermoInicial();

            if (!EhValido) return;

            DataPrevisaoTermoInicial = data;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void LimparDataPrevisaoTermoInicial(int usuarioID)
        {
            if (!EhOJulgamentoValido()) return;

            DataPrevisaoTermoInicial = null;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void AdicionarHistoricoPenalidade(ProcessoAIJulgamentoHistoricoPenalidade historico)
        {
            if (historico.EstadoValido())
            {
                HistoricoPenalidades.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }
        private void ValidarParaInformarJulgamentoOuEnviarParaJulgamento()
        {
            ProcessoAIInstanciaJulgadora.VerificaSeEstaComSituacao(ESituacao.ATIVO);
            if (!ProcessoAIInstanciaJulgadora.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAIInstanciaJulgadora.ObterMensagens());
                return;
            }

            var ultimoJulgamento = ProcessoAutoInfracao.Julgamentos.OrderBy(j => j.DataCadastro).LastOrDefault();
            if (ultimoJulgamento != null && ultimoJulgamento.SituacaoValorID == ESituacaoProcessoAIJulgamento.CANCELADO)
            {
                ProcessoAIJulgamentoAnteriorID = ultimoJulgamento.ProcessoAIJulgamentoID;
                ultimoJulgamento = ProcessoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).LastOrDefault();
            }

            switch (ultimoJulgamento?.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID)
            {
                case ETipoInstanciaJulgadora.Plenário_do_CREA___MS:
                    ValidarTipoInstanciaJulgadoraPlenario(ultimoJulgamento.NivelInstanciaValorID);
                    break;
                case ETipoInstanciaJulgadora.Câmara:
                    ValidarTipoInstanciaJulgadoraCamara();
                    break;
                default:
                    ValidarTipoInstanciaJulgadora();
                    break;
            }
        }
        private void ValidarTipoInstanciaJulgadoraPlenario(ENivelInstanciaProcesso nivelInstanciaValorID)
        {
            if (nivelInstanciaValorID == ENivelInstanciaProcesso.Primeira_Instância && NivelInstanciaValorID != ENivelInstanciaProcesso.Segunda_Instância)
            {
                AdicionarQuebraDeRegra($"Uma vez que foi informado o {ETipoInstanciaJulgadora.Plenário_do_CREA___MS.Descricao()} na {ENivelInstanciaProcesso.Primeira_Instância.Descricao()}, a próxima deve ser {ENivelInstanciaProcesso.Segunda_Instância.Descricao()}!");
                return;
            }

            if (nivelInstanciaValorID == ENivelInstanciaProcesso.Primeira_Instância && ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CONFEA)
            {
                AdicionarQuebraDeRegra($"Uma vez que foi informado o {ETipoInstanciaJulgadora.Plenário_do_CREA___MS.Descricao()} na {ENivelInstanciaProcesso.Primeira_Instância.Descricao()} a próxima deve ser o {ETipoInstanciaJulgadora.Plenário_do_CONFEA.Descricao()}!");
                return;
            }

            if (nivelInstanciaValorID == ENivelInstanciaProcesso.Segunda_Instância && NivelInstanciaValorID != ENivelInstanciaProcesso.Terceira_Instância)
            {
                AdicionarQuebraDeRegra($"Uma vez que foi informado o {ETipoInstanciaJulgadora.Plenário_do_CREA___MS.Descricao()} na {ENivelInstanciaProcesso.Segunda_Instância.Descricao()}, a próxima deve ser {ENivelInstanciaProcesso.Terceira_Instância.Descricao()}!");
                return;
            }

            if (nivelInstanciaValorID == ENivelInstanciaProcesso.Segunda_Instância && ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                AdicionarQuebraDeRegra($"Uma vez que foi informado o {ETipoInstanciaJulgadora.Plenário_do_CREA___MS.Descricao()} na {ENivelInstanciaProcesso.Segunda_Instância.Descricao()} a próxima deve ser o {ETipoInstanciaJulgadora.Plenário_do_CONFEA.Descricao()}!");
        }
        private void ValidarTipoInstanciaJulgadoraCamara()
        {
            if (NivelInstanciaValorID != ENivelInstanciaProcesso.Segunda_Instância)
            {
                AdicionarQuebraDeRegra($"Uma vez que foi informada uma {ETipoInstanciaJulgadora.Câmara.Descricao()} na {ENivelInstanciaProcesso.Primeira_Instância.Descricao()}, a próxima deve ser {ENivelInstanciaProcesso.Segunda_Instância.Descricao()}!");
                return;
            }

            if (ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                AdicionarQuebraDeRegra($"Uma vez que foi informada uma {ETipoInstanciaJulgadora.Câmara.Descricao()} na {ENivelInstanciaProcesso.Primeira_Instância.Descricao()} a próxima deve ser o {ETipoInstanciaJulgadora.Plenário_do_CREA___MS.Descricao()}!");
        }
        private void ValidarTipoInstanciaJulgadora()
        {
            if (NivelInstanciaValorID != ENivelInstanciaProcesso.Primeira_Instância)
            {
                AdicionarQuebraDeRegra($"O processo não possui julgamento em {ENivelInstanciaProcesso.Primeira_Instância.Descricao()} informado!");
                return;
            }

            if (ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                AdicionarQuebraDeRegra($"Para {ENivelInstanciaProcesso.Primeira_Instância.Descricao()} não é permitido informar o {ETipoInstanciaJulgadora.Plenário_do_CONFEA.Descricao()}!");
        }
        private void ValidarAtribuirRelator()
        {
            ProcessoAIJulgamentoRelator.EstadoValido();
            if (!ProcessoAIJulgamentoRelator.EhValido) AdicionarQuebrasDeRegra(ProcessoAIJulgamentoRelator.ObterMensagens());

            ProcessoAIInstanciaJulgadora.VerificaSeEhAInstancia(ETipoInstanciaJulgadora.Plenário_do_CONFEA);
            if (ProcessoAIInstanciaJulgadora.EhValido)
                AdicionarQuebraDeRegra("Não é permitido distribuir processo cuja a instância julgadora for o Confea!");
        }
        private void ValidarExercicioSessao()
        {
            if (!ExercicioSessao.HasValue || ExercicioSessao <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Exercício da Sessão!");
                return;
            }

            if (!(ExercicioSessao > Today.Year)) return;

            AdicionarQuebraDeRegra("O Exercício da Sessão não pode ser posterior ao ano vigente!");
        }
        private void ValidarDecisaoInstancia()
        {
            if (!NumeroSessao.HasValue || NumeroSessao <= 0)
                AdicionarQuebraDeRegra("Informe o número da sessão!");

            ValidarExercicioSessao();

            if (!TipoSessaoValorID.HasValue || TipoSessaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe o tipo da sessão!");

            if (!ProcessoAdmDocumentoID.HasValue || ProcessoAdmDocumentoID <= 0)
                AdicionarQuebraDeRegra("Informe a decisão!");

            if (!DataDecisaoInstancia.HasValue || DataDecisaoInstancia == MinValue)
                AdicionarQuebraDeRegra("Informe a data da decisão!");

            if (DataDecisaoInstancia.HasValue && DataDecisaoInstancia.Value > Today)
                AdicionarQuebraDeRegra($"A data da decisão não pode ser maior que {Today.ToShortDateString()}!");

            if (DataDecisaoInstancia.HasValue && DataDecisaoInstancia < DataConclusaoRelator)
                AdicionarQuebraDeRegra("A Data da Decisão da Instância não pode ser menor que a Data de Conclusão do Relato!");

            EstadoValidoSituacaoPenalidade();
        }
        private void EstadoValidoSituacaoPenalidade()
        {
            if (!SituacaoPenalidadeValorID.HasValue || SituacaoPenalidadeValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação da penalidade!");
            else if (new[] { ESituacaoPenalidade.Nulidade, ESituacaoPenalidade.Arquivamento }.Contains(SituacaoPenalidadeValorID ?? 0))
            {
                if (ProcessoMotivo == null)
                    AdicionarQuebraDeRegra("Obrigatório informar o Motivo!");
                else
                {
                    ProcessoMotivo.VerificaSeEstaAtivoESituacaoRelatoJulgamentoEhValida((ESituacaoPenalidadeComSituacaoRelato)SituacaoPenalidadeValorID);
                    if (ProcessoMotivo.EhValido) return;

                    AdicionarQuebrasDeRegra(ProcessoMotivo.ObterMensagens());
                }
            }
        }
        private void VerificaSeProcessoAdmEstaNaAreaDaInstancia()
        {
            if (ProcessoAutoInfracao.ProcessoAdministrativo.AreaAtualID == ProcessoAIInstanciaJulgadora.AreaID) return;

            AdicionarQuebraDeRegra($"O processo administrativo não está na Área {ProcessoAIInstanciaJulgadora.Area?.DescricaoComSigla} da Instância Julgadora!");
        }
    }
}