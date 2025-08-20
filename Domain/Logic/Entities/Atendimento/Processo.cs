namespace Domain.Logic.Entities.Atendimento
{
    using Architecture;
    using Certidao.PF;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using DepartamentoAssessoriaTecnica;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    using Commons.Util;    
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;

    public class Processo : BaseEntity
    {
        private readonly ESituacaoProcessoAtendimento[] situacoesPermitemGerarProcessoAdm = { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.FINALIZADO, ESituacaoProcessoAtendimento.GERADO };

        public Processo() { }

        protected Processo(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoProcessoAtendimento.PRÉ_CADASTRO;
        }

        public int ProcessoID { get; set; }
        public ESituacao? SituacaoVotoValorID { get; set; }
        public ESituacaoProcessoAtendimento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroRegistro { get; set; }
        public EUFForaMS? UFRegistroID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }


        public virtual Solicitacao Solicitacao { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual CarteiraProfissionalSistema CarteiraProfissionalSistema { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public virtual ICollection<AnexoProcesso> Anexos { get; set; } = new List<AnexoProcesso>();
        public virtual ICollection<AreaResponsavelProcesso> AreasResponsaveis { get; set; } = new List<AreaResponsavelProcesso>();
        public virtual ICollection<HistoricoProcesso> Historico { get; set; } = new List<HistoricoProcesso>();
        public virtual ICollection<VotacaoProcesso> VotacoesProcesso { get; set; } = new List<VotacaoProcesso>();
        public virtual ICollection<CertidaoPessoaFisica> CertidoesPF { get; set; } = new List<CertidaoPessoaFisica>();
        public virtual ICollection<CertidaoPessoaJuridica> CertidoesPJ { get; set; } = new List<CertidaoPessoaJuridica>();

        public virtual ICollection<ReuniaoItem> ItensReuniao { get; set; } = new List<ReuniaoItem>();

        public string ObterNumeroProtocoloFormatado()
        {
            return Solicitacao?.NumeroProtocoloFormatado;
        }

        public string ObterNomeSolicitante()
        {
            return Solicitacao?.Pessoa?.Nome;
        }

        public string ObterCpfCnpjNomeSolicitante()
        {
            return $"{Solicitacao?.Pessoa?.CpfCnpj.FormatarIeCpfCnpj()} - {ObterNomeSolicitante()}";
        }

        internal void VerificaSeEstaComSituacao(ESituacaoProcessoAtendimento situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O processo não está com a situação {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoProcessoAtendimento[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"O processo não está com uma das seguintes situações: {string.Join(", ", situacoes.Select(x => x.Descricao()))}!");
        }

        internal AreaResponsavelProcesso ObtemUltimaAreaResponsavelaAguarandoDecisaoPorAreaID(int areaID)
        {
            var situacaoHistorico = ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara;

            var situacoesPermitidas = new[]
            {
                ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA,
                ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO,
                ESituacaoAreaResponsavelProcessoAtendimento.INDEFERIDO
            };

            return AreasResponsaveisAtivas.LastOrDefault(a => a.AreaID == areaID
                                                              && a.SituacaoValorID.HasValue && situacoesPermitidas.Contains(a.SituacaoValorID.Value)
                                                                && a.Historico.Any(h => h.SituacaoValorID == situacaoHistorico
                                                                                        && h.HistoricoRelatoProximoID == null));
        }

        internal void VerificaSePodeAutorizarRelato(int pessoaID)
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO });

            if (!AreasResponsaveis.Any(x => x.PodeAutorizarRelato(pessoaID)))
                AdicionarQuebraDeRegra("O relato não está aguardando validação!");

        }

        internal void VerificaSePodeSerAdicionadoNaPauataDeReuniao(int areaID)
        {
            if (ObtemUltimaAreaResponsavelaAguarandoDecisaoPorAreaID(areaID) != null) return;

            AdicionarQuebraDeRegra($"O processo nº {ObterNumeroProtocoloFormatado()} não está aguardando decisão da área!");
        }

        internal string ObterVotoRelatoPautaReuniao(int ariaID)
        {

            var relato = ObtemUltimaAreaResponsavelaAguarandoDecisaoPorAreaID(ariaID)?.Historico
                .OrderByDescending(x => x.DataCadastro)
                .FirstOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatado)?.Relato;

            if (relato == null) return null;

            //var str = ObtemUltimaAreaResponsavelaAguarandoDecisaoPorAreaID(ariaID)?.Historico
            //    .OrderByDescending(x => x.DataCadastro)
            //    .FirstOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatado)?.Relato?.Voto;

            //if (!string.IsNullOrEmpty(Voto)) return $"{Fundamentacao} </br> {Voto}";

            var str = $"{relato.DescricaoRelato} </br> {relato.Voto}";

            if (string.IsNullOrEmpty(str)) return str;

            if (str.Contains("<h2>"))
                str = str.Replace("<h2>", "<p>");

            if (str.Contains("</h2>"))
                str = str.Replace("</h2>", "</p>");

            return str;
        }

        public bool PossuiAprovacaoAdReferendum()
        {
            return AreasResponsaveisAtivas.Any(a => a.Historico.Any(h => h.HistoricoRelatoProximo == null
                                                                        && h.HistoricoRelatoAnterior.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada));
        }

        public bool PossuiAprovacaoAdReferendumComSituacao(int areaID, ESituacaoAprovacaoAdReferendum SituacaoValorID)
        {
            return AreasResponsaveisAtivas.Any(a => a.AreaID == areaID && a.Historico.Any(h => h.HistoricoRelatoProximo == null
                                                                            && h.HistoricoRelatoAnterior?.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada
                                                                            && h.HistoricoRelatoAnterior?.AprovacaoAdReferendum?.SituacaoValorID == SituacaoValorID));
        }

        public IEnumerable<AreaResponsavelProcesso> AreasResponsaveisAtivas => AreasResponsaveis.Where(ar => !ar.SituacaoValorID.HasValue || !new[]
        {
            ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO,
            ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO,
            ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO
        }.Contains(ar.SituacaoValorID.Value));

        public IEnumerable<VotacaoProcesso> VotacoesProcessoValidas => VotacoesProcesso.Where(vp => !new[]
        {
            ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO,
            ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO,
            ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO
        }.Contains(vp.AreaResponsavelProcesso.SituacaoValorID.Value));

        // não mapeado
        public ESituacaoHistoricoRelato SituacaoHistoricoRelatoValorID { get; set; }

        public bool PodeDistribuir()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO }.Contains(SituacaoValorID)
                && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any() && ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Distribuição));
        }

        public bool PodeTransferir()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO }.Contains(SituacaoValorID)
                && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any() && ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
                && new[] { ESituacaoHistoricoRelato.Aguardando_Relato, ESituacaoHistoricoRelato.Relatando }.Contains(h.SituacaoValorID)
                && (h.HistoricoRelatoAnterior.RespostaRelatoCamara == null || h.HistoricoRelatoAnterior.RespostaRelatoCamara.SituacaoValorID != ESituacaoRelatoCamara.PEDIDO_VISTAS)));
        }

        public bool PodeResponderRelatoPlenario()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO }.Contains(SituacaoValorID)
                && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any() && ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_do_Plenário));
        }

        public bool PodeInserirArea()
        {
            return !(new[] { ESituacaoProcessoAtendimento.FINALIZADO, ESituacaoProcessoAtendimento.ARQUIVADO }.Contains(SituacaoValorID) || VotacoesProcesso.Any(vp => vp.ExecutouRotina.HasValue && vp.ExecutouRotina.Value));
        }

        public bool PodeGerarProcessoAdm()
        {
            return !ProcessoAdministrativoID.HasValue && situacoesPermitemGerarProcessoAdm.Contains(SituacaoValorID);
        }

        public bool PodeCancelar()
        {
            return SituacaoValorID == ESituacaoProcessoAtendimento.PRÉ_CADASTRO;
        }

        public bool PodeGerarAnuidade()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO, ESituacaoProcessoAtendimento.FINALIZADO }.Contains(SituacaoValorID)
                && AreasResponsaveisAtivas.Any(x => x.Historico.Any(t => ((t.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada
                && t.AprovacaoAdReferendumID.HasValue
                && t.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR) || x.Historico.Any(j => j.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada
                && j.RespostaRelatoCamaraID.HasValue
                && j.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO))
                && !x.Historico.Any(j => j.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada
                && j.RespostaRelatoCamaraID.HasValue
                && j.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.INDEFERIDO))
                && new[]
                {
                    (int)EServicoPF.Registro,
                    (int)EServicoPF.Inclusão_de_Novo_Título,
                    (int)EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
                    (int)EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________,
                    (int)EServicoPF.Interrupção_de_Registro,
                    (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                    (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                    (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                    (int)EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                }.Contains(Solicitacao.ServicoID)
                &&

                !Solicitacao.Titulos.Any(w => w.SituacaoValorID == ESituacaoTitulo.ATIVO
                && new[]
                {
                    ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico,
                    ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior,
                    ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro,
                }.Contains(w.EnumTipoCriterioCobrancaID))
                && (Solicitacao.Pessoa is ProfissionalSistema || Solicitacao.Pessoa is EmpresaSistema));
        }

        public bool PodeGerarCAT()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO, ESituacaoProcessoAtendimento.FINALIZADO }.Contains(SituacaoValorID)
                && (new[] { (int)EServicoPF.Registro_de_Atestado, (int)EServicoPF.Baixa_de_ART_com_Registro_de_Atestado }.Contains(Solicitacao.ServicoID) || Solicitacao.ComRegistroAtestado == true)
                && !CertidoesPF.Any(c => new[] { ESituacaoCertidaoPessoaFisica.ATIVA, ESituacaoCertidaoPessoaFisica.PENDENTE }.Contains(c.SituacaoValorID))
                && AreasResponsaveisAtivas.Any(x => x.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
                    && h.HistoricoRelatoAnteriorID.HasValue
                    && ((h.HistoricoRelatoAnterior.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada && h.HistoricoRelatoAnterior.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR)
                    || (h.HistoricoRelatoAnterior.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.HistoricoRelatoAnterior.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO)
                    || (h.HistoricoRelatoAnterior.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada && h.HistoricoRelatoAnterior.RespostaRelatoPlenario.SituacaoValorID == ESituacaoRelatoPlenario.DEFERIDO))));
        }

        public bool PodeArquivar()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO }.Contains(SituacaoValorID);
        }

        public bool PodeDesarquivar()
        {
            return SituacaoValorID == ESituacaoProcessoAtendimento.ARQUIVADO;
        }

        public bool PodeFazerAlteracoesDeferimento()
        {
            var servicos = new[] { (int)EServicoPF.Baixa_de_ART, (int)EServicoPF.Registro_de_ART_a_Posteriori };

            return SituacaoValorID == ESituacaoProcessoAtendimento.DISTRIBUÍDO
                && (new[] { (int)EServicoPF.Baixa_de_ART_com_Registro_de_Atestado,
                            (int)EServicoPF.Registro_de_Atestado }.Contains(Solicitacao.ServicoID) || (servicos.Contains(Solicitacao.ServicoID) && Solicitacao.ComRegistroAtestado == true))
                && AreasResponsaveisAtivas.Any(x => x.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
                        && h.HistoricoRelatoAnteriorID.HasValue
                        && ((h.HistoricoRelatoAnterior.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada
                        && h.HistoricoRelatoAnterior.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR))))
                && !CertidoesPF.Any()
                && !Solicitacao.Titulos.Any();
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public List<HistoricoRelato> ObterDiligenciasParaMergePdf()
        {
            var diligencias = new List<HistoricoRelato>();
            foreach (var areaResponsavelProcesso in AreasResponsaveis.Where(areaResp => areaResp.SituacaoValorID != ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO && areaResp.Historico.Any(x => x.DiligenciaRelatoID.HasValue && x.DiligenciaRelato.Resposta != null)))
            {
                diligencias.AddRange(areaResponsavelProcesso.Historico.Where(x => x.DiligenciaRelatoID.HasValue && x.DiligenciaRelato.Resposta != null).ToList());
            }

            return diligencias;
        }

        public List<HistoricoRelato> ObterRelatosParaMergePdf()
        {
            var relatos = new List<HistoricoRelato>();
            foreach (var areaResponsavelProcesso in AreasResponsaveis.Where(areaResp => areaResp.SituacaoValorID != ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO && areaResp.Historico.Any(x => x.RelatoID.HasValue && new[]
            {
                ESituacaoHistoricoRelato.Relatado, ESituacaoHistoricoRelato.Relato_Finalizado

            }.Contains(x.SituacaoValorID) && x.HistoricoRelatoProximo?.HistoricoRelatoProximo?.SituacaoValorID != ESituacaoHistoricoRelato.Rejeitado)))
            {

                relatos.AddRange(areaResponsavelProcesso.Historico.Where(x => x.RelatoID.HasValue && new[] { ESituacaoHistoricoRelato.Relatado, ESituacaoHistoricoRelato.Relato_Finalizado }.Contains(x.SituacaoValorID)
                                                                                                  && x.HistoricoRelatoProximo?.HistoricoRelatoProximo?.SituacaoValorID != ESituacaoHistoricoRelato.Rejeitado && !(x.HistoricoRelatoProximo?.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_Ad_Referendum && x.HistoricoRelatoProximo?.HistoricoRelatoProximo == null)).ToList());
            }

            return relatos;
        }


        internal void VerificaSePodeGerarProcessoAdm()
        {
            VerificaSeEstaComSituacao(situacoesPermitemGerarProcessoAdm);

            if (!EhValido) return;

            if (ProcessoAdministrativoID.HasValue)
                AdicionarQuebraDeRegra("O processo administrativo já foi gerado!");
        }

        public bool VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiro()
        {
            // validação começa pelo ponto com prioridade de decisao maior //  plenario => camara

            // ponto plenario
            if (VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiroPontoPlenario())
                return true;

            // ponto camaras            
            if (VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiroPontoCamaras())
                return true;

            return false;
        }

        public string ObterUltimoHistoricoParaEnviarEmailOuNotificacao()
        {
            return Historico.LastOrDefault()?.ObterParaEnviarEmailOuNotificacao();
        }

        public void AdicionarHistorico(HistoricoProcesso historicoProcesso, int usuarioID)
        {
            Historico.Add(historicoProcesso);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public void AdicionarVotacao(VotacaoProcesso votacaoProcesso, int usuarioID)
        {
            VotacoesProcesso.Add(votacaoProcesso);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public void AutorizarRelato(int pessoaAutorizadorID, int usuarioID)
        {
            VerificaSePodeAutorizarRelato(pessoaAutorizadorID);

            if (!EhValido) return;

            var areaResponsavel = AreasResponsaveisAtivas.LastOrDefault(x => x.PodeAutorizarRelato(pessoaAutorizadorID));
            var historico = areaResponsavel?.Historico.LastOrDefault(h => h.PodeAutorizarRelato(pessoaAutorizadorID));
            if (historico == null)
            {
                AdicionarQuebraDeRegra("Histórico não encontrado!");
                return;
            }

            historico.InformarProximoHistorico(new HistoricoRelato(areaResponsavel.AreaResponsavelProcessoID, ESituacaoHistoricoRelato.Aguardando_Aprovação_Ad_Referendum, usuarioID));
            if (historico.EhValido)
                AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            else
                AdicionarQuebrasDeRegra(historico.ObterMensagens());

        }

        public void RejeitarRelato(int pessoaAutorizadorID, string motivo, int usuarioID)
        {
            VerificaSePodeAutorizarRelato(pessoaAutorizadorID);

            if (!EhValido) return;

            var areaResponsavel = AreasResponsaveisAtivas.LastOrDefault(x => x.PodeAutorizarRelato(pessoaAutorizadorID));
            var historico = areaResponsavel?.Historico.LastOrDefault(h => h.PodeAutorizarRelato(pessoaAutorizadorID));
            if (historico == null)
            {
                AdicionarQuebraDeRegra("Histórico não encontrado!");
                return;
            }

            var historicoRejeitado = new HistoricoRelato(areaResponsavel.AreaResponsavelProcessoID, ESituacaoHistoricoRelato.Rejeitado, motivo, usuarioID);

            historicoRejeitado.HistoricoRelatoAnteriorID = historico.HistoricoRelatoID;

            areaResponsavel.AdicionarHistorico(historicoRejeitado);

            if (areaResponsavel.EhValido)
                areaResponsavel.AdicionarHistorico(new HistoricoRelato(areaResponsavel.AreaResponsavelProcessoID, ESituacaoHistoricoRelato.Aguardando_Relato, usuarioID) { RelatoID = historico.HistoricoRelatoAnterior.RelatoID });

            if (areaResponsavel.EhValido)
                AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            else
                AdicionarQuebrasDeRegra(areaResponsavel.ObterMensagens());
        }

        public void Cancelar(int usuarioID) 
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAtendimento.PRÉ_CADASTRO);

            if (!EhValido) return;

            AtribuirSituacaoComHistorioco(ESituacaoProcessoAtendimento.CANCELADO, usuarioID);        
        }

        private void AtribuirSituacaoComHistorioco(ESituacaoProcessoAtendimento situacao, int usurioID)
        {
            var historico = new HistoricoProcesso(situacao, usurioID);
            if (!historico.EstadoValido())
            {
                AdicionarQuebrasDeRegra(historico.ObterMensagens());
                return;
            }

            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usurioID);
        }


        public void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private bool VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiroPontoPlenario()
        {
            var areasPlenario = AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada));

            // se teve resposta do plenario
            if (areasPlenario != null && areasPlenario.Any())
            {
                // se teve alguma aprovação do plenario para algum titulo, já pode executar
                return areasPlenario.Any(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada
                                                                     && h.RespostaRelatoPlenarioID.HasValue && h.RespostaRelatoPlenario.SituacaoValorID == ESituacaoRelatoPlenario.DEFERIDO));
            }

            return false;
        }
        private bool VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiroPontoCamaras()
        {
            var areas = AreasResponsaveisAtivas.Where(ar => ar.Historico.All(h => h.SituacaoValorID != ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada)).ToList();
            var titulos = areas.Select(ar => (int)ar.TituloProfissionalID).Distinct().ToList(); // solicitacao registro => TituloProfissionalID nunca vai estar null

            foreach (var t in titulos)
            {
                var todasCamarasMesmoTitulo = AreasResponsaveisAtivas.Where(ar => ar.TituloProfissionalID == t);
                // se todas ja indeferiram para esse titulo, nao tem possibilidade desse titulo liberar para ativar
                var todasIndeferiram = todasCamarasMesmoTitulo.All(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada
                                                                                               && h.RespostaRelatoCamaraID.HasValue && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.INDEFERIDO));

                if (!todasIndeferiram)
                    return true;
            }

            return false;
        }
    }
}