using Domain.Logic.Entities.Cadastro.PJ.Empresa;

namespace Domain.Logic.Entities.Atendimento
{
    using Architecture;
    using Art;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class SolicitacaoPFExclusaoResponsabilidade : BaseEntity
    {
        public SolicitacaoPFExclusaoResponsabilidade()
        {          
        }
        public SolicitacaoPFExclusaoResponsabilidade(int empresaSistemaID,int tituloProfissionalID,string numeroArt, int? artID, int usuarioID)
        {
            EmpresaSistemaID = empresaSistemaID;
            TituloProfissionalID = tituloProfissionalID;
            UsuarioCadastroID = usuarioID;
            NumeroArt = numeroArt;
            ArtID = artID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoSolicitacaoPFExclusaoResponsabilidade.ATIVO;
            
        }

        public int SolicitacaoPFExclusaoResponsabilidadeID { get; set; }
        public int SolicitacaoID { get; set; }
        public int EmpresaSistemaID { get; set; }
        public string NumeroArt { get; set; }
        public int? ArtID { get; set; }
        public int TituloProfissionalID { get; set; }
        public ESituacaoSolicitacaoPFExclusaoResponsabilidade SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Solicitacao Solicitacao { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual Art Art { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual List<SolicitacaoItem> Anexos { get; set; } = new List<SolicitacaoItem>();

        public override bool EstadoValido()
        {
            if (EmpresaSistemaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Empresa do Sistema!");

            if (SituacaoValorID != ESituacaoSolicitacaoPFExclusaoResponsabilidade.ATIVO)
                AdicionarQuebraDeRegra("A situação deve ser ATIVO!");

            if (TituloProfissionalID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Título!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoSolicitacaoPFExclusaoResponsabilidade.CANCELADO) return;

            SituacaoValorID = ESituacaoSolicitacaoPFExclusaoResponsabilidade.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}