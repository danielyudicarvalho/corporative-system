namespace Domain.Logic.Entities.Processo.Administrativo
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using AutoInfracao;
    using Cadastro;
    using Classificacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Processo.Administrativo;
    using Diaria.Solicitacao;
    using DividaAtiva;
    using Documento;    
    using Poco.Processo.Administrativo;
    using Postagem;
    using Relacionado;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using TipoPublicacao;
    using static System.DateTime;

    public partial class ProcessoAdministrativo : BaseEntity
    {
        public ProcessoAdministrativo() { }

        public ProcessoAdministrativo(ENivelAcessoProcessoAdministrativo nivelAcessoValorID, string assunto, EArea areaAtualID, EArea areaInteressadaID, EArea areaOrigemID, ENaturezaProcessoAdministrativo naturezaProcessoAdministrativo, EServico servicoID, int usuarioRecebimentoAtualID, List<ProcessoAdmInteressado> interessados)
        {
            NivelAcessoValorID = nivelAcessoValorID;
            Assunto = assunto;
            AreaAtualID = (int)areaAtualID;
            AreaInteressadaID = (int)areaInteressadaID;
            AreaOrigemID = (int)areaOrigemID;
            NaturezaProcessoAdministrativo = naturezaProcessoAdministrativo;
            ServicoID = (int)servicoID;
            UsuarioRecebimentoAtualID = usuarioRecebimentoAtualID;
            Interessados = interessados;
        }

        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocolo { get; set; }
        public DateTime? DataGeracaoProtocolo { get; set; }
        public long? ProtocoloID { get; set; }
        public string AreaInteressadaDescricao { get; set; }
        public int AreaInteressadaID { get; set; }
        public int AreaAtualID { get; set; }
        public int AreaOrigemID { get; set; }
        public ESituacaoProcessoAdministrativo SituacaoValorID { get; set; }
        public ENivelAcessoProcessoAdministrativo NivelAcessoValorID { get; set; }
        public string Assunto { get; set; }
        public int ServicoID { get; set; }
        public int? UsuarioRecebimentoAtualID { get; set; }
        public int? UsuarioAtribuicaoID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public EAcaoProcessoAdministrativo UltimaAcaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? ProcessoAdministrativoAnexadoID { get; set; }
        public int? ClassificacaoProcessoAdmID { get; set; }
        public Guid Id { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdministrativoAnexado { get; set; }
        public virtual ClassificacaoProcessoAdm Classificacao { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual Area AreaInteressada { get; set; }
        public virtual Area AreaAtual { get; set; }
        public virtual Area AreaOrigem { get; set; }
        public virtual Servico Servico { get; set; }
        public virtual Usuario UsuarioRecebimentoAtual { get; set; }
        public virtual Usuario UsuarioAtribuicao { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ProcessoAdmHistorico> Historicos { get; set; } = new List<ProcessoAdmHistorico>();
        public virtual ICollection<ProcessoAdmHistorico> HistoricosAnexos { get; set; } = new List<ProcessoAdmHistorico>();
        public virtual ICollection<ProcessoAdmInteressado> Interessados { get; set; } = new List<ProcessoAdmInteressado>();
        public virtual ICollection<ProcessoAdmNivelAcesso> NivelAcessos { get; set; } = new List<ProcessoAdmNivelAcesso>();
        public virtual ICollection<ProcessoAdmMonitor> Monitores { get; set; } = new List<ProcessoAdmMonitor>();
        public virtual ICollection<ProcessoAdmDocumento> Documentos { get; set; } = new List<ProcessoAdmDocumento>();
        public virtual ICollection<ProcessoAdmVolume> Volumes { get; set; } = new List<ProcessoAdmVolume>();
        public virtual ICollection<ProcessoAdministrativo> ProcessosAnexos { get; set; } = new List<ProcessoAdministrativo>();
        public virtual ICollection<ProcessoAdmTipoPublicacao> TipoPublicacoes { get; set; } = new List<ProcessoAdmTipoPublicacao>();
        public virtual ICollection<ProcessoAdmRelacionado> ProcessosOrigemRelacionados { get; set; } = new List<ProcessoAdmRelacionado>();
        public virtual ICollection<ProcessoAdmRelacionado> ProcessosDestinoRelacionados { get; set; } = new List<ProcessoAdmRelacionado>();
        public virtual ICollection<ProcessoAutoInfracao> ProcessosAutoInfracao { get; set; } = new List<ProcessoAutoInfracao>();
        public virtual ICollection<ProcessoAdmPostagem> ControleDePostagens { get; set; } = new List<ProcessoAdmPostagem>();
        public virtual ICollection<DividaAtiva> DividasAtiva { get; set; } = new List<DividaAtiva>();
        public virtual ICollection<DiariaSolicitacao> Diarias { get; set; } = new List<DiariaSolicitacao>();

        public IEnumerable<ProcessoAdmTipoPublicacao> TipoPublicacoesComSituacao(ESituacaoProcessoAdmTipoPublicacao situacaoDocumento) => TipoPublicacoes.Where(x => x.SituacaoValorID == situacaoDocumento);
        public IEnumerable<ProcessoAdmMonitor> MonitoresAtivos => Monitores.Where(x => x.SituacaoValorID == ESituacao.ATIVO);
        public IEnumerable<ProcessoAdmNivelAcesso> NivelAcessosAtivos => NivelAcessos.Where(x => x.SituacaoValorID == ESituacao.ATIVO);
        public IEnumerable<ProcessoAdmInteressado> InteressadosAtivos => Interessados.Where(x => x.SituacaoValorID == ESituacao.ATIVO);
        public IEnumerable<ProcessoAdmDocumento> DocumentosComSituacao(ESituacaoProcessoAdmDocumento situacaoDocumento) => Documentos.Where(x => x.SituacaoValorID == situacaoDocumento).OrderBy(x=>x.DataCadastro);
        public IEnumerable<ProcessoAdmDocumento> DocumentosValidosParaGerarPdfPorVolume(int processoAdmVolumeID) => DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Where(x => x.ProcessoAdmVolumeID == processoAdmVolumeID && x.PodeConverterEmPdf());
        public IEnumerable<ProcessoAdmDocumento> DocumentosAtivosAnexo => DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Where(x => x.Metadados.Any());
        public IEnumerable<ProcessoAdmPostagem> ControleDePostagensAtivos => ControleDePostagens.Where(cp => cp.SituacaoValorID == ESituacaoProcessoAdmPostagem.ATIVO);
        public IEnumerable<DividaAtiva> DividasAtivaValidas => DividasAtiva.Where(cp => cp.SituacaoValorID != ESituacaoDividaAtiva.PRÉ_CADASTRO);

        public string NumeroProtocoloFormatado => Protocolo != null ? Protocolo.ProtocoloFormatado : NumeroProtocolo;
        public bool EhRestrito => NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito;
        public bool PodeSerAtribuido => SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && UsuarioRecebimentoAtualID.HasValue;
        public ENaturezaProcessoAdministrativo NaturezaProcesso => ProtocoloID.HasValue ? ENaturezaProcessoAdministrativo.Digital : ENaturezaProcessoAdministrativo.Físico;



        public bool PodeInteragirNoProcesso(UsuarioLogado usuarioLogado) =>  SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && usuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID) && UsuarioRecebimentoAtualID.HasValue;

        public bool PodeSolicitarCiencia(UsuarioLogado usuarioLogado) => SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && PodeRealizarOperacao(usuarioLogado);

        public bool PodeRealizarOperacao  (UsuarioLogado usuarioLogado) =>
                                              usuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID)
                                                && UsuarioRecebimentoAtualID.HasValue
                                                && (NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito || NivelAcessosAtivos.Any(na => na.UsuarioID == usuarioLogado.UsuarioID));


        //Coluna não mapeada, utilizada somente na tela de cadastro
        public string Descricao { get; set; }
        public ENaturezaProcessoAdministrativo NaturezaProcessoAdministrativo { get; set; }
        public bool EnviarEmail { get; set; }
        public List<ProcessoAdmEmail> Emails { get; set; }

        public string ObterAcaoUltimoHistorico()
        {
            return Historicos.Last()?.ToString();
        }

        public string ObterProtocoloEInteressado()
        {
            var interessado = NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito ? "Restrito" : InteressadosAtivos.Count() == 1 ?  $"{InteressadosAtivos.First().CpfCnpj.FormatarIeCpfCnpj()} - {InteressadosAtivos.First().Nome}" : "Múltiplos interessados";

            return $"{NumeroProtocoloFormatado} - {interessado}";
        }

        public string ObterProtocoloEAssunto()
        {
            var assunto = NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito ? "Restrito" : Assunto;

            return $"{NumeroProtocoloFormatado} - {assunto}";
        }

        public string ObterNomeInteressados()
        {
            return string.Join(", ",InteressadosAtivos.Select(x=>x.Nome));
        }


        public string ObterAssuntoEInteressadosParaNotificacao()
        {
            string retorno = $"<p> Assunto: <b>{Assunto}</b> </p> <p> Interessados:  <ul>";

            foreach (var interessado in InteressadosAtivos)
            {
                retorno += $"<li>{interessado}</li>";
            }

            retorno += "</ul> </p>";

            return retorno;
        }

        public bool PossuiDocumentosValidosParaMergePDF()
        {
            return DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Any(d => !d.EhAnexo || d.SumarioAnexo.PodeConverterEmPdf());
        }

        public List<ProcessoAdmDocumento> ObterDocumentosValidosParaMergePDF()
        {
            return DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Where(d => d.PodeConverterEmPdf()).ToList();
        }

        public void Classificar(int? classificacaoProcessoAdmID, UsuarioLogado usuarioLogado)
        {
            ValidarClassificar(classificacaoProcessoAdmID, usuarioLogado);

            if (!EhValido) return;

            ClassificacaoProcessoAdmID = classificacaoProcessoAdmID;
            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Classificar, usuarioLogado.UsuarioID);

        }

        public void Tramitar(ProcessoAdmTramitar processoTramitar, bool areaDestinoEstaAtiva, UsuarioLogado usuarioLogado)
        {
            ValidarTramitar(processoTramitar.AreaDestinoID, areaDestinoEstaAtiva, usuarioLogado);
            if (!EhValido) return;

            if (processoTramitar.DesejaAcompanharOProcesso)
            {
                AdicionarMonitorNoProcesso(processoTramitar.Usuario, usuarioLogado);
                if (!EhValido) return;
            }

            EnviarEmail = processoTramitar.EnviarEmail;
            Emails = processoTramitar.Emails;
            AreaAtualID = processoTramitar.AreaDestinoID;
            UsuarioRecebimentoAtualID = null;
            UsuarioAtribuicaoID = null;

            AtribuirUsuarioEDataAtualizacao(processoTramitar.UsuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Tramitar, processoTramitar.UsuarioID);
        }

        public void Atribuir(int usuarioAtribuicaoID, UsuarioLogado usuarioLogado)
        {
            if (!ValidarAtribuicao(usuarioAtribuicaoID, usuarioLogado)) return;

            UsuarioAtribuicaoID = usuarioAtribuicaoID;
            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Atribuir,
                usuarioLogado.UsuarioID);
        }

        public void AtualizarAndamento(string descricao, UsuarioLogado usuarioLogado)
        {
            Descricao = descricao;

            if (!ValidarAndamento(usuarioLogado)) return;

            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Atualizar_o_Andamento, usuarioLogado.UsuarioID);
        }

        public void AdicionarMonitorNoProcesso(Usuario usuario, UsuarioLogado usuarioLogado)
        {
            var monitor = new ProcessoAdmMonitor(usuario, usuarioLogado.UsuarioID);

            if (monitor.ValidarNovoMonitor(this, usuarioLogado))
                Monitores.Add(monitor);
            else
            {
                AdicionarMensagens(monitor.ObterMensagens());
                EhValido = false;
            }
        }

        public void ExcluirMonitorNoProcesso(int usuarioID, UsuarioLogado usuarioLogado)
        {
            if (MonitoresAtivos.All(a => a.UsuarioID != usuarioID))
            {
                AdicionarQuebraDeRegra(
                    $"O monitor informado não monitora o processo {NumeroProtocoloFormatado}!");
                return;
            }

            var monitorExcluir = MonitoresAtivos.Last(a => a.UsuarioID == usuarioID);
            monitorExcluir.Excluir(usuarioLogado, AreaAtualID);

            if (!monitorExcluir.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(monitorExcluir.ObterMensagens());
            }
        }

        public void AdicionarUsuarioNoNivelDeAcessoNoProcesso(int usuarioID, int usuarioCadastroID)
        {
            if (!ValidarCredencialDeAcesso(usuarioCadastroID)) return;

            var usuarioNivelAcesso = new ProcessoAdmNivelAcesso(usuarioID, usuarioCadastroID);

            if (usuarioNivelAcesso.ValidarNovoNivelAcesso(this))
                NivelAcessos.Add(usuarioNivelAcesso);
            else
            {
                AdicionarMensagens(usuarioNivelAcesso.ObterMensagens());
                EhValido = false;
            }
        }

        public void ExcluirUsuarioNoNivelDeAcessoNoProcesso(int usuarioID, UsuarioLogado usuarioLogado)
        {
            if (!ValidarCredencialDeAcesso(usuarioLogado.UsuarioID)) return;
            if (!ValidarExclusaoNivelAcesso()) return;

            var usuarioNivelAcesso = NivelAcessosAtivos.FirstOrDefault(x => x.UsuarioID == usuarioID);
            if (usuarioNivelAcesso == null)
            {
                AdicionarQuebraDeRegra("Usuário não encontrado!");
                return;
            }

            usuarioNivelAcesso.Excluir(usuarioID);
            if (!usuarioNivelAcesso.EhValido)
            {
                AdicionarMensagens(usuarioNivelAcesso.ObterMensagens());
                EhValido = false;
                return;
            }

            if (MonitoresAtivos.Any(m => m.UsuarioID == usuarioID))
                ExcluirMonitorNoProcesso(usuarioID, usuarioLogado);

            foreach (var documento in DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO))
            {
                documento.CancelarSolicitacaoDeCienciaEAssinatura(usuarioID, usuarioLogado);
                if (documento.EhValido) continue;
                AdicionarQuebrasDeRegra(documento.ObterMensagens());
            }
        }

        public void AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo acaoProcessoAdministrativo, int usuarioID)
        {
            var historico = new ProcessoAdmHistorico(acaoProcessoAdministrativo, usuarioID);
            historico.CriarHistorico(this);

            if (historico.EstadoValido())
            {
                UltimaAcaoValorID = acaoProcessoAdministrativo;
                Historicos.Add(historico);
            }
            else
            {
                AdicionarQuebrasDeRegra(historico.ObterMensagens());
            }
        }

        public override bool EstadoValido()
        {
            return EstadoValidoAlterarNovo(true);
        }

        public bool EstadoValidoAlterar()
        {
            return EstadoValidoAlterarNovo(false);
        }

        public void EstadoValidoNovo(bool existeProcessoPorNumeroDeProtocolo)
        {
            EstadoValidoNovoOuAlterar(existeProcessoPorNumeroDeProtocolo, false);
        }

        public void EstadoValidoAlterar(bool existeProcessoPorNumeroDeProtocolo)
        {
            EstadoValidoNovoOuAlterar(existeProcessoPorNumeroDeProtocolo, true);
        }

        public void ConfiguraAreaInteressada(Area areaInteressada)
        {
            if (areaInteressada == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a área interessada!");
                return;
            }

            AreaInteressadaDescricao = areaInteressada.Descricao;
        }

        public void AtribuirDataCadastroUsuarioCadastroSituacaoAtivoNosNovosInteressados(int usuarioID)
        {
            foreach (var interessado in Interessados.Where(x => x.ProcessoAdmInteressadoID == 0))
                interessado.ConfigurarCamposInsercao(usuarioID);
        }

        public void VerificaSeEstaNaArea(EArea area)
        {
            if (AreaAtualID == (int)area) return;

            AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} não está na(o) {area.Descricao()}!");
        }


        public void VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} não está {situacaoValorID.Descricao()}!");
        }

        public void VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(int usuarioID)
        {
            if (AreaAtual.UsuarioEstaLotadoNaArea(usuarioID)) return;

            AdicionarQuebraDeRegra($"O usuário não pertence à Área Atual {AreaAtual?.Descricao} do processo {NumeroProtocoloFormatado}!");
        }


        public void VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado.PertenceAhArea(AreaAtualID)) return;

            AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não pertence à Área Atual {AreaAtual?.Descricao} do processo {NumeroProtocoloFormatado}!");
        }

        public void VerificaSeEstaVinculadoAUmProcessoDeAutoInfracao()
        {
            if (ProcessosAutoInfracao.Any())
                AdicionarQuebraDeRegra($"O processo administrativo nº {NumeroProtocoloFormatado} já foi vinculado a um Processo de Auto de Infração");
        }

        public void VerificaSeJaFoiRecebido()
        {
            if (!UsuarioRecebimentoAtualID.HasValue) return;

            AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} já foi recebido!");
        }

        public void VerificaSeFoiRecebido()
        {
            if (UsuarioRecebimentoAtualID.HasValue) return;

            AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} não foi recebido!");
        }

        public void Receber(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeSerRecebido(usuarioLogado);
            if (!EhValido) return;

            UsuarioRecebimentoAtualID = usuarioLogado.UsuarioID;
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Receber,
                usuarioLogado.UsuarioID);
            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
        }

        public void Alterar(ProcessoAdministrativo processoAdministrativoTela, int usuarioID)
        {
            if (NaturezaProcesso == ENaturezaProcessoAdministrativo.Físico)
            {
                NumeroProtocolo = processoAdministrativoTela.NumeroProtocolo;
                DataGeracaoProtocolo = processoAdministrativoTela.DataGeracaoProtocolo;
            }

            Assunto = processoAdministrativoTela.Assunto;
            AreaInteressadaID = processoAdministrativoTela.AreaInteressadaID;
            ServicoID = processoAdministrativoTela.ServicoID;

            //Área interessada foi trocada
            if (processoAdministrativoTela.AreaInteressada != null)
                ConfiguraAreaInteressada(processoAdministrativoTela.AreaInteressada);

            AlterarNivelAcesso(processoAdministrativoTela, usuarioID);
            AlterarInteressados(processoAdministrativoTela, usuarioID);

            AtribuirUsuarioEDataAtualizacao(usuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Alterar, usuarioID);
        }

        public void Novo(Area areaInteressada, int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoProcessoAdministrativo.ATIVO;
            AreaAtualID = AreaOrigemID;
            UsuarioRecebimentoAtualID = usuarioID;
            Id = Guid.NewGuid();

            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
                AdicionarUsuarioNoNivelDeAcessoNoProcesso(usuarioID, usuarioID);

            ConfiguraAreaInteressada(areaInteressada);
            if (!EhValido) return;

            AtribuirDataCadastroUsuarioCadastroSituacaoAtivoNosNovosInteressados(usuarioID);
        }

        public void VerificaSeUsuarioEstaNoNivelDeAcesso(Usuario usuario)
        {
            if (NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito || NivelAcessosAtivos.Any(na => na.UsuarioID == usuario.UsuarioID)) return;

            AdicionarQuebraDeRegra($"O usuário {usuario.Nome} não tem permissão para alterar o processo n° {NumeroProtocoloFormatado}!");
        }

        public void VerificaSeUsuarioEstaNoNivelDeAcesso(UsuarioLogado usuarioLogado)
        {
            if (NivelAcessosAtivos.Any(na => na.UsuarioID == usuarioLogado.UsuarioID)) return;

            AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não tem permissão para acessar o processo n° {NumeroProtocoloFormatado}!");
        }

        public void VerificaSePodeSerAlterado(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!EhValido) return;

            VerificaSePodeInteragirNoProcesso(usuarioLogado);
        }

        public void InterromperRemoverImpedimento(UsuarioLogado usuarioLogado)
        {
            var acao = SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO ? EAcaoProcessoAdministrativo.Interromper : EAcaoProcessoAdministrativo.Remover_Impedimento;

            VerificaSePodeInterromperRemoverImpedimento(usuarioLogado);
            if (!EhValido) return;

            EstadoValidoInterromperRemoverImpedimento(acao);
            if (!EhValido) return;

            AtribuirSituacao(acao == EAcaoProcessoAdministrativo.Interromper ? ESituacaoProcessoAdministrativo.INTERROMPIDO : ESituacaoProcessoAdministrativo.ATIVO, usuarioLogado.UsuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(acao, usuarioLogado.UsuarioID);
        }

        public void Arquivar(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeArquivarDesarquivar(ESituacaoProcessoAdministrativo.ATIVO, usuarioLogado);

            if (!EhValido) return;

            EstadoValidoArquivarDesarquivar(EAcaoProcessoAdministrativo.Arquivar);
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO, usuarioLogado.UsuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Arquivar, usuarioLogado.UsuarioID);
        }

        public void Desarquivar(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeArquivarDesarquivar(ESituacaoProcessoAdministrativo.ARQUIVADO,usuarioLogado);
            if (!EhValido) return;

            EstadoValidoArquivarDesarquivar(EAcaoProcessoAdministrativo.Desarquivar);
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoProcessoAdministrativo.ATIVO, usuarioLogado.UsuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Desarquivar, usuarioLogado.UsuarioID);
        }

        public void VerificaSePodeVincularAUmProcessoDeAutoInfracao(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (!EhValido) return;

            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!EhValido) return;

            VerificaSeEstaVinculadoAUmProcessoDeAutoInfracao();
            if (!EhValido) return;

            if (NaturezaProcesso == ENaturezaProcessoAdministrativo.Digital)
            {
                AdicionarQuebraDeRegra("Não é permitido vincular-se a um Processo Administrativo cuja Natureza do Processo seja Digital!");
                return;
            }

            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
            {
                AdicionarQuebraDeRegra("Não é permitido vincular-se a um Processo Administrativo cujo nível de acesso seja restrito!");
                return;
            }

            if (InteressadosAtivos.Count() > 1)
                AdicionarQuebraDeRegra("Não é permitido vincular-se a um Processo Administrativo quando o mesmo possuir mais de um interessado!");
        }

        public void VerificaSePodeInteragirNoProcesso(UsuarioLogado usuarioLogado)
        {
            VerificaSeFoiRecebido();
            if (!EhValido) return;

            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            if (!EhValido) return;

            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito) VerificaSeUsuarioEstaNoNivelDeAcesso(usuarioLogado);
        }

        public void AtribuirSituacao(ESituacaoProcessoAdministrativo situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtribuirUsuarioEDataAtualizacao(usuarioID);
        }

        public void VerificaSeEstaComNivelAcesso(ENivelAcessoProcessoAdministrativo nivelAcessoProcessoAdministrativo)
        {
            if (NivelAcessoValorID == nivelAcessoProcessoAdministrativo) return;

            AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} não está com o nível {nivelAcessoProcessoAdministrativo.Descricao()}!");
        }

        public void VerificaSePossuiInteressadoAtivoPorCpfCnpj(string cpfCnpj)
        {
            if (InteressadosAtivos.Any(i => i.CpfCnpj == cpfCnpj.RemoveMascara())) return;

            AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} não possui interessado com o {(cpfCnpj.ValidarCPF() ? "CPF" : cpfCnpj.ValidarCnpj() ? "CNPJ" : "CPF/CNPJ")} {cpfCnpj.FormatarIeCpfCnpj()}!");
        }

        public bool PossuiVinculoControlePostagemAtivo(string cpfCnpj, int processoAIJulgamentoID)
        {
            return ControleDePostagensAtivos.Any(cp => cp.Pessoa.CpfCnpj == cpfCnpj && cp.ProcessoAIJulgamentos.Any(j => j.ProcessoAIJulgamentoID == processoAIJulgamentoID));
        }

        public bool PossuiVinculoControlePostagemAtivo(string cpfCnpj)
        {
            return ControleDePostagensAtivos.Any(cp => cp.Pessoa.CpfCnpj == cpfCnpj);
        }

        private void AtribuirUsuarioEDataAtualizacao(int usuarioAtualizacaoID)
        {
            UsuarioAtualizacaoID = usuarioAtualizacaoID;
            DataAtualizacao = Now;
        }
        private bool EstadoValidoAlterarNovo(bool validarAreaOrigem)
        {
            if (NaturezaProcessoAdministrativo == ENaturezaProcessoAdministrativo.Físico)
            {
                NumeroProtocolo = NumeroProtocolo.RemoveMascara();
                if (string.IsNullOrWhiteSpace(NumeroProtocolo))
                {
                    EhValido = false;
                    AdicionarQuebraDeRegra("Obrigatório informar o Número do Protocolo!");
                }

                if (!DataGeracaoProtocolo.HasValue)
                {
                    EhValido = false;
                    AdicionarQuebraDeRegra("Obrigatório informar a Data de Geração do Protocolo!");
                }
                else
                {
                    if (DataGeracaoProtocolo == MinValue)
                    {
                        EhValido = false;
                        AdicionarQuebraDeRegra("A Data de Geração do Protocolo esta inválida!");
                    }

                    if (DataGeracaoProtocolo > Today)
                    {
                        EhValido = false;
                        AdicionarQuebraDeRegra("A Data de Geração do Protocolo não pode ser maior que a data atual!");
                    }
                }
            }

            if (ServicoID == 0)
            {
                EhValido = false;
                AdicionarQuebraDeRegra("Obrigatório informar o Serviço!");
            }

            if (validarAreaOrigem && AreaOrigemID == 0)
            {
                EhValido = false;
                AdicionarQuebraDeRegra("Obrigatório informar a Área de Origem!");
            }

            if (NivelAcessoValorID == 0)
            {
                EhValido = false;
                AdicionarQuebraDeRegra("Obrigatório informar o Nível de Acesso!");
            }

            if (AreaInteressadaID == 0)
            {
                EhValido = false;
                AdicionarQuebraDeRegra("Obrigatório informar a Área Interessada!");
            }

            if (string.IsNullOrWhiteSpace(Assunto))
            {
                EhValido = false;
                AdicionarQuebraDeRegra("Obrigatório informar o Assunto!");
            }

            if (!Interessados.Any())
            {
                EhValido = false;
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um Interessado!");
            }

            return EhValido;
        }
        private bool ValidarAtribuicao(int usuarioAtribuicaoID, UsuarioLogado usuarioLogado)
        {
            if (usuarioAtribuicaoID == 0)
                AdicionarQuebraDeRegra("Informe um usuário!");

            if (UsuarioAtribuicaoID == usuarioAtribuicaoID)
                AdicionarQuebraDeRegra($"O processo já foi atribuído ao usuário {UsuarioAtribuicao.Nome}!");

            if (AreaAtual == null || !AreaAtual.UsuarioEstaLotadoNaArea(usuarioAtribuicaoID))
                AdicionarQuebraDeRegra($"Usuário não pertence a área {AreaAtual?.Descricao}!");

            VerificaSeFoiRecebido();
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);

            return EhValido;
        }
        private void ValidarClassificar(int? classificacaoProcessoAdmID, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);

            VerificaSePodeInteragirNoProcesso(usuarioLogado);

            if (ClassificacaoProcessoAdmID == classificacaoProcessoAdmID)
                AdicionarQuebraDeRegra($"O processo { NumeroProtocoloFormatado} já está com a classificação {Classificacao?.Descricao} informada!");
        }
        private void ValidarTramitar(int areaDestinoID, bool areaDestinoEstaAtiva, UsuarioLogado usuarioLogado)
        {
            if (!areaDestinoEstaAtiva)
                AdicionarQuebraDeRegra("Área informada não está Ativa!");

            if (UltimaAcaoValorID == EAcaoProcessoAdministrativo.Tramitar)
                AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} já foi trâmitado!");

            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);

            if (AreaAtualID == areaDestinoID)
                AdicionarQuebraDeRegra("A área deve ser diferente da qual o processo se encontra atualmente!");

            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
        }
        private bool ValidarCredencialDeAcesso(int usuarioCadastroID)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);

            if (NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito)
                AdicionarQuebraDeRegra(
                    $"O processo está com o nível de acesso {NivelAcessoValorID.Descricao()}, somente processos Restritos podem gerenciar credencial de Acesso!");

            if (NivelAcessosAtivos.Any() && NivelAcessosAtivos.All(x => x.UsuarioID != usuarioCadastroID))
                AdicionarQuebraDeRegra("O usuário não tem permissão para Gerenciar Credencial de Acesso!");

            return EhValido;
        }
        private bool ValidarExclusaoNivelAcesso()
        {
            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito && NivelAcessosAtivos.Count() <= 1)
                AdicionarQuebraDeRegra("Processo Restrito deve possuir ao menos um usuário no nível de acesso!");

            return EhValido;
        }
        private bool ValidarAndamento(UsuarioLogado usuarioLogado)
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe o texto da atualização do andamento do processo!");

            VerificaSeFoiRecebido();
            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);

            return EhValido;
        }
        private void EstadoValidoNovoOuAlterar(bool existeProcessoPorNumeroDeProtocolo, bool alterar)
        {
            if (alterar)
                EstadoValidoAlterar();
            else
                EstadoValido();

            if (!EhValido) return;

            if (NaturezaProcessoAdministrativo == ENaturezaProcessoAdministrativo.Físico && existeProcessoPorNumeroDeProtocolo)
                AdicionarQuebraDeRegra($"Já existem um processo cadastrado com o Número de Protocolo {NumeroProtocolo}!");

            var processoAdmInteressado = new ProcessoAdmInteressado();
            processoAdmInteressado.ValidarInteressadosParaInsercao(Interessados.ToList());
            if (!processoAdmInteressado.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(processoAdmInteressado.ObterMensagens());
                return;
            }

            processoAdmInteressado.VerificaSePossuiInteressadosAtivosDuplicados(Interessados.ToList());
            if (!processoAdmInteressado.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(processoAdmInteressado.ObterMensagens());
            }
        }
        private void AlterarNivelAcesso(ProcessoAdministrativo processoAdministrativoTela, int usuarioID)
        {
            var nivelAcessoOriginal = NivelAcessoValorID;
            NivelAcessoValorID = processoAdministrativoTela.NivelAcessoValorID;

            if (nivelAcessoOriginal == ENivelAcessoProcessoAdministrativo.Restrito &&
                processoAdministrativoTela.NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito)
                NivelAcessosAtivos.ToList().ForEach(x => { x.Excluir(usuarioID); });
            else if (nivelAcessoOriginal != ENivelAcessoProcessoAdministrativo.Restrito &&
                     processoAdministrativoTela.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
                AdicionarUsuarioNoNivelDeAcessoNoProcesso(usuarioID, usuarioID);
        }
        private void VerificaSePodeSerRecebido(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!EhValido) return;

            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            if (!EhValido) return;

            VerificaSeJaFoiRecebido();
            if (!EhValido) return;

            if (EAcaoProcessoAdministrativo.Tramitar != UltimaAcaoValorID)
                AdicionarQuebraDeRegra(
                    $"O processo {NumeroProtocoloFormatado} não foi tramitado!");
        }
        private void AlterarInteressados(ProcessoAdministrativo processoAdministrativoTela, int usuarioID)
        {
            foreach (var interessadoAtivo in InteressadosAtivos)
            {
                if (processoAdministrativoTela.Interessados.Any(i => i.CpfCnpj == interessadoAtivo.CpfCnpj && i.Nome == interessadoAtivo.Nome && i.Email == interessadoAtivo.Email)) continue;

                interessadoAtivo.Excluir(usuarioID);
            }

            foreach (var interessado in processoAdministrativoTela.Interessados)
            {
                if (InteressadosAtivos.Any(i => i.CpfCnpj == interessado.CpfCnpj)) continue;

                interessado.ConfigurarCamposInsercao(usuarioID);
                Interessados.Add(interessado);
            }
        }
        private void VerificaSePodeInterromperRemoverImpedimento(UsuarioLogado usuarioLogado)
        {
            if (!new[] { ESituacaoProcessoAdministrativo.INTERROMPIDO, ESituacaoProcessoAdministrativo.ATIVO }.Contains(
                SituacaoValorID))
                AdicionarQuebraDeRegra(
                    $"Só é permitido Interromper/Remover Impedimento quando o processo estiver {string.Join(",", ESituacaoProcessoAdministrativo.ATIVO.Descricao(), ESituacaoProcessoAdministrativo.INTERROMPIDO.Descricao())}");

            VerificaSePodeInteragirNoProcesso(usuarioLogado);
        }
        private void EstadoValidoInterromperRemoverImpedimento(EAcaoProcessoAdministrativo acaoProcessoAdministrativo)
        {
            if (ProcessoMotivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
            else
            {
                ProcessoMotivo.VerificaSeEstaAtivoEAcaoProcessoAdmEhValida(acaoProcessoAdministrativo);
                if (!ProcessoMotivo.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(ProcessoMotivo.ObterMensagens());
                }
            }

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
        }
        private void VerificaSePodeArquivarDesarquivar(ESituacaoProcessoAdministrativo situacao, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(situacao);
            VerificaSePodeInteragirNoProcesso(usuarioLogado);
        }
        private void EstadoValidoArquivarDesarquivar(EAcaoProcessoAdministrativo acaoProcessoAdministrativo)
        {
            if (SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && ProcessoMotivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
            else if (ProcessoMotivo != null)
            {
                ProcessoMotivo.VerificaSeEstaAtivoEAcaoProcessoAdmEhValida(acaoProcessoAdministrativo);
                if (!ProcessoMotivo.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(ProcessoMotivo.ObterMensagens());
                }
            }

            if (SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
        }
    }
}