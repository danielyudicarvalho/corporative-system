using Core.Logic.ConstantTypes.Administracao;
using Core.Logic.ConstantTypes.Atendimento;
using Core.Logic.ConstantTypes.Cadastro;
using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Atendimento
{
    using Autenticacao;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DepartamentoAssessoriaTecnica;

    public class Processo
    {
        public Processo()
        {
            Anexos = new List<AnexoProcesso>();
            AreasResponsaveis = new List<AreaResponsavelProcesso>();
            Historico = new List<HistoricoProcesso>();
            VotacoesProcesso = new List<VotacaoProcesso>();
        }

        public int ProcessoID { get; set; }
        public ESituacao? SituacaoVotoValorID { get; set; }
        public ESituacaoProcesso SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroRegistro { get; set; }
        public EUFForaMS? UFRegistroID { get; set; }

        public virtual Solicitacao Solicitacao { get; set; }
        public virtual CarteiraProfissionalSistema CarteiraProfissionalSistema { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public virtual ICollection<AnexoProcesso> Anexos { get; set; }
        public virtual ICollection<AreaResponsavelProcesso> AreasResponsaveis { get; set; }
        public virtual ICollection<HistoricoProcesso> Historico { get; set; }
        public virtual ICollection<VotacaoProcesso> VotacoesProcesso { get; set; }

        public IEnumerable<AreaResponsavelProcesso> AreasResponsaveisAtivas => AreasResponsaveis.Where(ar => !ar.SituacaoValorID.HasValue || !new[]
        {
            ESituacaoAreaResponsavelProcesso.SUBSTITUÍDO,
            ESituacaoAreaResponsavelProcesso.TRAMITADO,
            ESituacaoAreaResponsavelProcesso.EXCLUÍDO
        }.Contains(ar.SituacaoValorID.Value));

        public IEnumerable<VotacaoProcesso> VotacoesProcessoValidas => VotacoesProcesso.Where(vp => !new[]
        {
            ESituacaoAreaResponsavelProcesso.SUBSTITUÍDO,
            ESituacaoAreaResponsavelProcesso.TRAMITADO,
            ESituacaoAreaResponsavelProcesso.EXCLUÍDO
        }.Contains(vp.AreaResponsavelProcesso.SituacaoValorID.Value));

        // não mapeado
        public ESituacaoHistoricoRelato SituacaoHistoricoRelatoValorID { get; set; }

        public bool PodeRelatar(int pessoaID) => new[]
        {
            ESituacaoProcesso.DISTRIBUÍDO, ESituacaoProcesso.GERADO
        }.Contains(SituacaoValorID)
        && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any()
        && ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
        && new[] { ESituacaoHistoricoRelato.Aguardando_Relato, ESituacaoHistoricoRelato.Relatando }.Contains(h.SituacaoValorID)
        && h.Relato.PessoaArea.PessoaID == pessoaID));

        public bool PodeAprovarAdReferendum(int pessoaID, int areaResponsavelProcessoID) => new[]
        {
            ESituacaoProcesso.DISTRIBUÍDO,
            ESituacaoProcesso.GERADO
        }.Contains(SituacaoValorID)
        && AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Area.PessoasAreas.Any(pa => pa.PessoaID == pessoaID
        && new[] { ECargo.COORDENADOR, ECargo.COORDENADOR_ADJUNTO, ECargo.COORDENADOR_POR_DELEGAÇÃO }.Contains((ECargo)pa.CargoID))
        && AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Any()
        && AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
        && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_Ad_Referendum);

        public bool PodeDistribuir => new[]
        {
            ESituacaoProcesso.DISTRIBUÍDO,
            ESituacaoProcesso.GERADO
        }.Contains(SituacaoValorID)
        && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any() && ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
        && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Distribuição));

        public bool PodeTransferir => new[]
        {
            ESituacaoProcesso.DISTRIBUÍDO,
            ESituacaoProcesso.GERADO
        }.Contains(SituacaoValorID)
        && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any() && ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
        && new[]
        {
            ESituacaoHistoricoRelato.Aguardando_Relato,
            ESituacaoHistoricoRelato.Relatando
        }.Contains(h.SituacaoValorID)
        && (h.HistoricoRelatoAnterior.RespostaRelatoCamara == null || h.HistoricoRelatoAnterior.RespostaRelatoCamara.SituacaoValorID != ESituacaoRelatoCamara.PEDIR_VISTAS)));

        public bool PodeResponderRelatoCamara(int pessoaID, int areaResponsavelProcessoID) => new[]
        {
            ESituacaoProcesso.DISTRIBUÍDO,
            ESituacaoProcesso.GERADO
        }.Contains(SituacaoValorID)
        && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any()
        && ar.Historico.Any(h => h.AreaResponsavelProcessoID == areaResponsavelProcessoID
        && !h.HistoricoRelatoProximoID.HasValue
        && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara));

        public bool PodeResponderRelatoPlenario => new[]
        {
            ESituacaoProcesso.DISTRIBUÍDO,
            ESituacaoProcesso.GERADO
        }.Contains(SituacaoValorID)
        && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any() && ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
        && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_do_Plenário));

        public bool PodeInserirArea => !(new[]
        {
            ESituacaoProcesso.FINALIZADO,
            ESituacaoProcesso.ARQUIVADO
        }.Contains(SituacaoValorID) || VotacoesProcesso.Any(vp => vp.ExecutouRotina.HasValue && vp.ExecutouRotina.Value));

        public bool PodeTramitarArea(int areaResponsavelProcessoID) => !(new[]
        {
            ESituacaoProcesso.FINALIZADO,
            ESituacaoProcesso.ARQUIVADO
        }.Contains(SituacaoValorID)
        || AreasResponsaveis.FirstOrDefault(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID)?.SituacaoValorID == ESituacaoAreaResponsavelProcesso.TRAMITADO
        || AreasResponsaveis.FirstOrDefault(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID)?.SituacaoValorID != ESituacaoAreaResponsavelProcesso.AGUARDANDO_PARECER_DA_INSTÂNCIA
        || VotacoesProcesso.Any(vp => vp.ExecutouRotina.HasValue && vp.ExecutouRotina.Value && vp.AreaResponsavelProcessoID == areaResponsavelProcessoID));

        public bool PodeGerarAnuidade => new[]
        {
            ESituacaoProcesso.DISTRIBUÍDO, ESituacaoProcesso.GERADO, ESituacaoProcesso.FINALIZADO
        }.Contains(SituacaoValorID)
        && AreasResponsaveisAtivas.Any(x => x.Historico.Any(t => ((t.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada
        && t.AprovacaoAdReferendumID.HasValue
        && t.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR)
        || x.Historico.Any(j => j.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada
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
            (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial
        }.Contains(Solicitacao.ServicoID)
        && !Solicitacao.Titulos.Any(w => w.SituacaoValorID == ESituacaoTitulo.ATIVO
        && new[]
        {
            ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico,
            ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior,
            ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro
        }.Contains(w.TipoCriterioCobrancaID)));

        public bool PodeArquivar => new[] { ESituacaoProcesso.DISTRIBUÍDO, ESituacaoProcesso.GERADO }.Contains(SituacaoValorID);
        public bool PodeDesarquivar => SituacaoValorID == ESituacaoProcesso.ARQUIVADO;
    }
}