namespace Core.Logic.Atendimento
{
    using Administracao;
    using Cadastro;
    using ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;
    using DepartamentoAssessoriaTecnica;
    using System;
    using Autenticacao;

    public class AreaResponsavelProcesso
    {
        public AreaResponsavelProcesso()
        {
            Historico = new List<HistoricoRelato>();
            VotacoesArea = new List<VotacaoProcesso>();
        }

        public int AreaResponsavelProcessoID { get; set; }
        public int ProcessoID { get; set; }
        public int AreaID { get; set; }
        public ESituacaoAreaResponsavelProcesso? SituacaoValorID { get; set; }
        public string Relato { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? AreaResponsavelProcessoPaiID { get; set; }

        public virtual AreaResponsavelProcesso AreaResponsavelProcessoPai { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Area Area { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<HistoricoRelato> Historico { get; set; }
        public virtual ICollection<VotacaoProcesso> VotacoesArea { get; set; }

        public bool PodeRelatar(int pessoaID) => Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
            && new[] { ESituacaoHistoricoRelato.Aguardando_Relato, ESituacaoHistoricoRelato.Relatando }.Contains(h.SituacaoValorID)
            && new[] { ESituacaoHistoricoRelato.Aguardando_Relato, ESituacaoHistoricoRelato.Relatando }.Contains(h.SituacaoValorID)
            && h.Relato.PessoaArea.PessoaID == pessoaID);
        public bool PodeResponderDiligencia(List<Area> areasUsuario, bool ehExterno) => ehExterno ?
            Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && new[] { ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência }.Contains(h.SituacaoValorID)
            && h.DiligenciaRelatoID.HasValue)
            :
            Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && new[] { ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência }.Contains(h.SituacaoValorID)
            && h.DiligenciaRelatoID.HasValue
            && areasUsuario.Any(a => a.AreaID == h.DiligenciaRelato?.AreaDiligencia?.AreaID || a.AreaID == h.DiligenciaRelato?.AreaDiligencia?.Area?.AreaPaiID));
    }
}