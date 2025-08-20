namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Art;
    using Atendimento;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ResponsavelTecnicoProcessoPessoaJuridica
    {
        public ResponsavelTecnicoProcessoPessoaJuridica()
        {
            
        }

        public ResponsavelTecnicoProcessoPessoaJuridica(SolicitacaoPessoaJuridicaItem item, int usuarioID)
        {
            ArtID = item.ArtID;
            CargaHorariaTrabalhoDiaria = item.CargaHorariaTrabalhoDiaria;
            CargoDesempenhoValorID = item.CargoDesempenhoValorID;
            ConstaComoResponsavelNaCertidao = item.ConstaComoResponsavelNaCertidao;
            FormaContratacaoValorID = item.FormaContratacaoValorID;
            NumeroArt = item.NumeroArt;
            ProfissionalSistemaID = item.ProfissionalSistemaID;
            ProlaboreRemuneracao = item.ProlaboreRemuneracao;
            RequerExcepcionalidade = item.RequerExcepcionalidade;
            SolicitacaoExcepcionalidadeID = item.SolicitacaoExcepcionalidadeID;
            SolicitacaoPessoaJuridicaItemID = item.SolicitacaoPessoaJuridicaItemID;
            TituloProfissionalID = item.TituloProfissionalID;
            VinculoEmpregaticioValorID = item.VinculoEmpregaticioValorID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
            SituacaoValorID = ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO;
        }

        public int ResponsavelTecnicoProcessoPessoaJuridicaID { get; set; }
        public int ProcessoID { get; set; }
        public int? SolicitacaoPessoaJuridicaItemID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int? CargaHorariaTrabalhoDiaria { get; set; }
        public EFormaContratacao? FormaContratacaoValorID { get; set; }
        public decimal? ProlaboreRemuneracao { get; set; }
        public ECargoDesempenho? CargoDesempenhoValorID { get; set; }
        public EVinculoEmpregaticio? VinculoEmpregaticioValorID { get; set; }
        public int? ArtID { get; set; }
        public string NumeroArt { get; set; }
        public bool ConstaComoResponsavelNaCertidao { get; set; }
        public bool RequerExcepcionalidade { get; set; }
        public int? SolicitacaoExcepcionalidadeID { get; set; }
        public int? ResponsavelTecnicoProcessoPessoaJuridicaAnteriorID { get; set; }
        public ESituacaoResponsavelTecnicoProcessoPessoaJuridica SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }

        public virtual ProcessoPessoaJuridica ProcessoPessoaJuridica { get; set; }
        public virtual ProfissionalSistema ResponsavelTecnico { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Art Art { get; set; }
        public virtual SolicitacaoPessoaJuridicaItem SolicitacaoPessoaJuridicaItem { get; set; }
        public virtual ResponsavelTecnicoProcessoPessoaJuridica ResponsavelTecnicoProcessoPessoaJuridicaAnterior { get; set; }
        public virtual Solicitacao SolicitacaoExcepcionalidade { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<RelatoPessoaJuridicaItem> Relatos { get; set; } = new List<RelatoPessoaJuridicaItem>();
        public virtual ICollection<QuadroTecnico> QuadrosTecnicos { get; set; } = new List<QuadroTecnico>();

        public IEnumerable<QuadroTecnico> QuadrosTecnicosAtivos => QuadrosTecnicos.Where(qt => qt.SituacaoValorID == ESituacao.ATIVO);

        public bool VincularSolicitacaoExcepcionalidade { get; set; }

        /// <summary>
        /// Campo utilizado na solicitação do serviço de regularização da PJ
        /// </summary>
        public bool ProfissionalParaExclusao => !CargaHorariaTrabalhoDiaria.HasValue && !FormaContratacaoValorID.HasValue && !ProlaboreRemuneracao.HasValue;
    }
}