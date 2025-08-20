namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Architecture;
    using Administracao;
    using Atendimento;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using Cadastro.PF.Profissional;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class HistoricoRelato : BaseEntity
    {
        public HistoricoRelato() { }
        public HistoricoRelato(int areaResponsavelProcessoID, ESituacaoHistoricoRelato situacao, int usuarioID)
        {
            CriarHistorico(areaResponsavelProcessoID, situacao, usuarioID);
        }

        public HistoricoRelato(int areaResponsavelProcessoID, ESituacaoHistoricoRelato situacao, string motivo, int usuarioID)
        {
            Motivo = motivo;
            CriarHistorico(areaResponsavelProcessoID, situacao, usuarioID);
        }

        public int HistoricoRelatoID { get; set; }
        public int AreaResponsavelProcessoID { get; set; }
        public int? RelatoID { get; set; }
        public int? DiligenciaRelatoID { get; set; }
        public int? AprovacaoAdReferendumID { get; set; }
        public int? RespostaRelatoCamaraID { get; set; }
        public int? RespostaRelatoPlenarioID { get; set; }
        public string Motivo { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoHistoricoRelato SituacaoValorID { get; set; }
        public int? ProfissionalSistemaConselheiroRelatorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int? HistoricoRelatoAnteriorID { get; set; }
        public int? HistoricoRelatoProximoID { get; set; }

        public virtual AreaResponsavelProcesso AreaResponsavelProcesso { get; set; }
        public virtual Relato Relato { get; set; }
        public virtual DiligenciaRelato DiligenciaRelato { get; set; }
        public virtual AprovacaoAdReferendum AprovacaoAdReferendum { get; set; }
        public virtual RespostaRelatoCamara RespostaRelatoCamara { get; set; }
        public virtual RespostaRelatoPlenario RespostaRelatoPlenario { get; set; }
        public virtual ProfissionalSistemaConselheiro ConselheiroRelator { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual HistoricoRelato HistoricoRelatoAnterior { get; set; }
        public virtual HistoricoRelato HistoricoRelatoProximo { get; set; }

        public string DescricaoArea()
        {
            return AreaResponsavelProcesso?.Area != null ? $"{AreaResponsavelProcesso.Area.Descricao}{(new[] { ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO, ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO }.Contains(AreaResponsavelProcesso.SituacaoValorID ?? 0) ? $" ({AreaResponsavelProcesso.SituacaoValorID.Descricao()})" : string.Empty)}" : string.Empty;
        }

        public bool PodeAutorizarRelato(int pessoaID)
        {
            return !HistoricoRelatoProximoID.HasValue && SituacaoValorID ==
                                                      ESituacaoHistoricoRelato.Aguardando_Validação
                                                      && ConselheiroRelator?.ProfissionalSistemaID == pessoaID;
        }

        public bool PodeRelatar(int pessoaID)
        {
            return !HistoricoRelatoProximoID.HasValue
            && new[]
            {
                ESituacaoHistoricoRelato.Aguardando_Relato,
                ESituacaoHistoricoRelato.Relatando
            }.Contains(SituacaoValorID)
            && Relato?.PessoaArea != null
            && Relato.PessoaArea.PessoaID == pessoaID;
        }

        public bool PodeResponderDiligencia(List<Area> areasUsuario, bool ehExterno)
        {
            // já seguiu
            if (HistoricoRelatoProximoID.HasValue)
                return false;

            if (SituacaoValorID != ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência)
                return false;

            if (!DiligenciaRelatoID.HasValue)
                return false;

            //Área ja foi deferida/indeferida ou não é a área atual.
            if (AreaResponsavelProcesso.SituacaoValorID != ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA)
                return false;

            if (ehExterno)
            {
                if (HistoricoRelatoAnterior.Relato.SituacaoRelatoValorID != ESituacaoRelato.DILIGÊNCIA_EXTERNA)
                    return false;
            }
            else
            {
                HistoricoRelato historiDomainlatado = ObterHistoricoRelatoDiligencia(AreaResponsavelProcesso);

                if (historiDomainlatado.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_EXTERNA)
                {
                    if (!areasUsuario.Any(a => a.AreaID == (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO || a.AreaID == (int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO))
                        return false;
                }
                else
                {
                    if (!DiligenciaRelato.AreaDiligenciaID.HasValue)
                        return false;

                    if (!areasUsuario.Any(a => a.AreaID == DiligenciaRelato.AreaDiligencia.AreaID
                        || (DiligenciaRelato.AreaDiligencia.Area.AreaPaiID.HasValue && a.AreaID == DiligenciaRelato.AreaDiligencia.Area.AreaPaiID)))
                        return false;
                }
            }

            return true;
        }

        public bool PodeVisualizarRelato(bool ehFuncionarioCrea)
        {
            // funcionario pode ver qualquer um. relatado e relatando
            if (ehFuncionarioCrea)
                return true;

            // profissional do sistema só pode ver o último relato relatado válido            
            if (SituacaoValorID != ESituacaoHistoricoRelato.Relatado)
                return false;

            // profissional do sistema não pode ver diligencia interna
            if (Relato.SituacaoRelatoValorID.HasValue &&
                Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_INTERNA)
                return false;

            var h = this;
            while (h.HistoricoRelatoProximoID.HasValue)
            {
                h = h.HistoricoRelatoProximo;
                // se existir algum vestigio de que foi/será relatado novamente, o primeiro não pode ser visualizado pelo profissional do sistema
                if (new[] {
                    ESituacaoHistoricoRelato.Aguardando_Relato ,
                    ESituacaoHistoricoRelato.Relato_Transferido ,
                    ESituacaoHistoricoRelato.Relatando ,
                    ESituacaoHistoricoRelato.Relatado
                }.Contains(h.SituacaoValorID))
                    return false;
            }

            return true;
        }

        public string SituacaoHistorico(UsuarioLogado usuarioLogado)
        {
            string situacao = SituacaoValorID.Descricao();
            HistoricoRelato hrAnterior;
            if (usuarioLogado.EhFuncionarioDoCrea)
            {
                switch (SituacaoValorID)
                {
                    case ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada:
                        situacao =
                            $@"{situacao} - <b>{AprovacaoAdReferendum.SituacaoValorID.Descricao()}</b> - {(UsuarioAtualizacao == null ?
                            UsuarioCadastro.PessoaFisica.Nome : UsuarioAtualizacao.PessoaFisica.Nome)}";
                        break;
                    case ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada:
                        situacao =
                            $@"{situacao} - <b>{RespostaRelatoCamara.SituacaoValorID.Descricao()}</b> - {(UsuarioAtualizacao == null ?
                            UsuarioCadastro.PessoaFisica.Nome : UsuarioAtualizacao.PessoaFisica.Nome)}";
                        break;
                    case ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada:
                        situacao = $"{situacao} - <b>{RespostaRelatoPlenario.SituacaoValorID.Descricao()}</b>";
                        break;
                    case ESituacaoHistoricoRelato.Aguardando_Relato:
                    case ESituacaoHistoricoRelato.Relatando:
                        situacao = $"{situacao} - {Relato?.PessoaArea?.Pessoa?.Nome}";
                        break;
                    case ESituacaoHistoricoRelato.Aguardando_Validação:
                        situacao = $"{situacao} - {ConselheiroRelator?.Profissional?.Nome}";
                        break;
                    case ESituacaoHistoricoRelato.Relatado:
                        situacao = $"{situacao} - <b>{Relato.SituacaoRelatoValorID.Descricao()}</b> - {Relato.PessoaArea.Pessoa.Nome}";
                        break;
                    case ESituacaoHistoricoRelato.Rejeitado:
                        situacao = $"{situacao} - <b>Motivo</b> - {Motivo}";
                        break;
                    case ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência:
                        if (HistoricoRelatoAnterior?.Relato != null)
                        {
                            situacao = $@"{situacao} - {(HistoricoRelatoAnterior.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_EXTERNA ?
                                AreaResponsavelProcesso.Processo.Solicitacao.Pessoa.Nome : DiligenciaRelato.AreaDiligencia.Area.Descricao)}";
                        }
                        else if (AreaResponsavelProcesso.AreaResponsavelProcessoPaiID.HasValue)
                        {
                            hrAnterior = ObterHistoricoRelatoDiligencia(AreaResponsavelProcesso);
                            situacao = hrAnterior.HistoricoRelatoAnterior.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_EXTERNA ?
                                $"{situacao} - {AreaResponsavelProcesso.Processo.Solicitacao.Pessoa.Nome}" : $"{situacao} - {DiligenciaRelato.AreaDiligencia.Area.Descricao}";
                        }
                        break;
                    case ESituacaoHistoricoRelato.Diligência_Respondida:
                        if (HistoricoRelatoAnterior.HistoricoRelatoAnterior?.Relato != null)
                        {
                            if (HistoricoRelatoAnterior.HistoricoRelatoAnterior.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_EXTERNA)
                            {
                                situacao = $"{situacao} - {UsuarioCadastro.PessoaFisica.Nome}";
                                if (UsuarioCadastro.PessoaID != HistoricoRelatoAnterior.AreaResponsavelProcesso.Processo.Solicitacao.PessoaID)
                                {
                                    situacao += " (CREA-MS)";
                                }
                            }
                            else
                            {
                                situacao = $"{situacao} - {HistoricoRelatoAnterior.DiligenciaRelato.AreaDiligencia.Area.Descricao} - {UsuarioCadastro.PessoaFisica.Nome}";
                            }
                        }
                        else
                        {
                            hrAnterior = ObterHistoricoRelatoDiligencia(AreaResponsavelProcesso);
                            if (hrAnterior.HistoricoRelatoAnterior.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_EXTERNA)
                            {
                                situacao = $"{situacao} - {UsuarioCadastro.PessoaFisica.Nome}";

                                // funcionario do crea
                                if (UsuarioCadastro.PessoaID != HistoricoRelatoAnterior.AreaResponsavelProcesso.Processo.Solicitacao.PessoaID)
                                    situacao += " (CREA-MS)";
                            }
                            else
                                situacao = $"{situacao} - {HistoricoRelatoAnterior.DiligenciaRelato.AreaDiligencia.Area.Descricao} - {UsuarioCadastro.PessoaFisica.Nome}";
                        }
                        break;
                }
            }
            else // NÃO É FUNCIONÁRIO DO CREA // NÃO VE QUEM RELATOU
            {
                switch (SituacaoValorID)
                {
                    case ESituacaoHistoricoRelato.Aguardando_Relato:
                    case ESituacaoHistoricoRelato.Relatando:
                        situacao = $"{situacao}";
                        break;
                    case ESituacaoHistoricoRelato.Relatado:
                        situacao = $"{situacao} - <b>{Relato.SituacaoRelatoValorID.Descricao()}</b>";
                        break;
                    case ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência:
                        if (HistoricoRelatoAnterior?.HistoricoRelatoAnterior?.Relato != null)
                        {
                            situacao = HistoricoRelatoAnterior.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_EXTERNA ?
                                $"{situacao} - <b>{ESituacaoRelato.DILIGÊNCIA_EXTERNA.Descricao()}</b>" : $"{situacao} - <b>{ESituacaoRelato.DILIGÊNCIA_INTERNA.Descricao()}</b>";
                        }
                        else
                        {
                            hrAnterior = ObterHistoricoRelatoDiligencia(AreaResponsavelProcesso);
                            situacao = hrAnterior.HistoricoRelatoAnterior.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_EXTERNA ?
                                $"{situacao} - <b>{ESituacaoRelato.DILIGÊNCIA_EXTERNA.Descricao()}</b>" : $"{situacao} - <b>{ESituacaoRelato.DILIGÊNCIA_INTERNA.Descricao()}</b>";
                        }
                        break;
                    case ESituacaoHistoricoRelato.Diligência_Respondida:
                        situacao = $"{situacao} - {UsuarioCadastro.PessoaFisica.Nome}";
                        if (UsuarioCadastro.PessoaID != HistoricoRelatoAnterior.AreaResponsavelProcesso.Processo.Solicitacao.PessoaID)
                            // funcionario do crea
                            situacao += " (CREA-MS)";
                        break;
                    case ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada:
                        situacao = $"{situacao} - <b>{RespostaRelatoCamara.SituacaoValorID.Descricao()}</b>";
                        break;
                    case ESituacaoHistoricoRelato.Aguardando_Aprovação_Ad_Referendum:
                        break;
                    case ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada:
                        situacao = $"{situacao} - <b>{AprovacaoAdReferendum.SituacaoValorID.Descricao()}</b>";
                        break;
                    case ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada:
                        situacao = $"{situacao} - <b>{RespostaRelatoPlenario.SituacaoValorID.Descricao()}</b>";
                        break;
                }
            }

            return situacao;
        }

        public HistoricoRelato ObterHistoricoRelatoDiligencia(AreaResponsavelProcesso arp)
        {
            HistoricoRelato historiDomainlatado;
            if (HistoricoRelatoAnterior?.Relato != null)
                historiDomainlatado = HistoricoRelatoAnterior;
            else
            {
                historiDomainlatado = arp.AreaResponsavelProcessoPai.Historico.LastOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência)?.HistoricoRelatoAnterior;

                if (historiDomainlatado == null)
                    historiDomainlatado = ObterHistoricoRelatoDiligencia(arp.AreaResponsavelProcessoPai);
            }

            return historiDomainlatado;
        }

        public void InformarProximoHistorico(HistoricoRelato historico)
        {
            if (historico.EstadoValido())
            {
                if (HistoricoRelatoID > 0)
                    historico.HistoricoRelatoAnteriorID = HistoricoRelatoID;
                HistoricoRelatoProximo = historico;
            }
            else
                AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (AreaResponsavelProcessoID <= 0)
                AdicionarQuebraDeRegra("Informe a área responsável!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            switch (SituacaoValorID)
            {
                case ESituacaoHistoricoRelato.Rejeitado when string.IsNullOrEmpty(Motivo):
                    AdicionarQuebraDeRegra("Informe o motivo!");
                    break;
                case ESituacaoHistoricoRelato.Aguardando_Validação when !ProfissionalSistemaConselheiroRelatorID.HasValue:
                    AdicionarQuebraDeRegra("Informe o conselheiro relator!");
                    break;
            }

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (HistoricoRelatoProximo != null && !HistoricoRelatoProximo.EstadoValido())
                AdicionarQuebrasDeRegra(HistoricoRelatoProximo.ObterMensagens());

            return EhValido;
        }

        private void CriarHistorico(int areaResponsavelProcessoID, ESituacaoHistoricoRelato situacao, int usuarioID)
        {
            AreaResponsavelProcessoID = areaResponsavelProcessoID;
            SituacaoValorID = situacao;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
        }
    }
}