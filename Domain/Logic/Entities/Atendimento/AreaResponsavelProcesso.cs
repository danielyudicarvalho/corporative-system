namespace Domain.Logic.Entities.Atendimento
{
    using Architecture;
    using Administracao;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using DepartamentoAssessoriaTecnica;
    using Domain.Logic.ConstantTypes.Administracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class AreaResponsavelProcesso : BaseEntity
    {
        public int AreaResponsavelProcessoID { get; set; }
        public int ProcessoID { get; set; }
        public int AreaID { get; set; }
        public ESituacaoAreaResponsavelProcessoAtendimento? SituacaoValorID { get; set; }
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

        public virtual ICollection<HistoricoRelato> Historico { get; set; } = new List<HistoricoRelato>();
        public virtual ICollection<VotacaoProcesso> VotacoesArea { get; set; } = new List<VotacaoProcesso>();


        public void AdicionarHistorico(HistoricoRelato historico)
        {
            if (historico.EstadoValido())
                Historico.Add(historico);
            else
                AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        public bool PodeRelatar(int pessoaID) => Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue
                                                                    && new[] { ESituacaoHistoricoRelato.Aguardando_Relato, ESituacaoHistoricoRelato.Relatando }.Contains(h.SituacaoValorID)
                                                                    && h.Relato.PessoaArea.PessoaID == pessoaID);

        public bool PodeRelatar()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO }.Contains(Processo.SituacaoValorID)
                && Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && new[] { ESituacaoHistoricoRelato.Aguardando_Relato, ESituacaoHistoricoRelato.Relatando }.Contains(h.SituacaoValorID));
        }

        public bool PodeAprovarAdReferendum()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO }.Contains(Processo.SituacaoValorID)
                && Area.PessoasAreasAtivas.Any(pessoaArea => new[] { ECargo.COORDENADOR, ECargo.COORDENADOR_ADJUNTO, ECargo.COORDENADOR_POR_DELEGAÇÃO }.Contains((ECargo)(pessoaArea.CargoID ?? 0)))
                && Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_Ad_Referendum);
        }

        public bool PodeAutorizarRelato(int pessoaID)
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO }.Contains(Processo.SituacaoValorID)
                   && Historico.Any(h => h.PodeAutorizarRelato(pessoaID));
        }

        public bool PodeResponderRelatoCamara()
        {
            return new[] { ESituacaoProcessoAtendimento.DISTRIBUÍDO, ESituacaoProcessoAtendimento.GERADO }.Contains(Processo.SituacaoValorID)
                && Historico.Any()
                && Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara);
        }

        public bool PodeTramitarArea()
        {
            return !(new[] { ESituacaoProcessoAtendimento.FINALIZADO, ESituacaoProcessoAtendimento.ARQUIVADO }.Contains(Processo.SituacaoValorID)
               && SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA &&
                !Processo.VotacoesProcesso.Any(vp => vp.ExecutouRotina.HasValue && vp.ExecutouRotina.Value && vp.AreaResponsavelProcessoID == AreaResponsavelProcessoID));
        }

        public bool PodeResponderDiligencia(List<Area> areasUsuario, bool ehExterno) => ehExterno ?
            Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && new[] { ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência }.Contains(h.SituacaoValorID) && h.DiligenciaRelatoID.HasValue) :
            Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && new[] { ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência }.Contains(h.SituacaoValorID) && h.DiligenciaRelatoID.HasValue && areasUsuario.Any(a => a.AreaID == h.DiligenciaRelato?.AreaDiligencia?.AreaID || a.AreaID == h.DiligenciaRelato?.AreaDiligencia?.Area?.AreaPaiID));

        public DateTime? ObterUltimaDataAprovacao()
        {
            return Historico.LastOrDefault(h => ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada == h.SituacaoValorID)?.DataCadastro ?? Historico.LastOrDefault(h => ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada == h.SituacaoValorID)?.DataCadastro;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}