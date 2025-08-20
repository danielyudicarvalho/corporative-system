using Domain.Logic.Entities.Cadastro.PJ.Empresa;

namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Architecture;
    using Art;
    using Atendimento;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ProcessoPFExclusaoResponsabilidade : BaseEntity
    {
        public ProcessoPFExclusaoResponsabilidade()
        {
            
        }

        public ProcessoPFExclusaoResponsabilidade(SolicitacaoPFExclusaoResponsabilidade item, int usuarioID)
        {
            NumeroArt = item.NumeroArt;
            ArtID = item.ArtID;
            Art = item.Art;
            EmpresaSistema = item.EmpresaSistema;
            EmpresaSistemaID = item.EmpresaSistemaID;
            SolicitacaoPFExclusaoResponsabilidadeID = item.SolicitacaoPFExclusaoResponsabilidadeID;
            TituloProfissionalID = item.TituloProfissionalID;
            TituloProfissional = item.TituloProfissional;
            SituacaoValorID = ESituacaoProcessoPFExclusaoResponsabilidade.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SolicitacaoPFExclusaoResponsabilidade = item;
        }

        public int ProcessoPFExclusaoResponsabilidadeID { get; set; }
        public int SolicitacaoPFExclusaoResponsabilidadeID { get; set; }
        public int ProcessoPessoaFisicaID { get; set; }
        public int EmpresaSistemaID { get; set; }
        public string NumeroArt { get; set; }
        public int? ArtID { get; set; }
        public int TituloProfissionalID { get; set; }
        public int? ProcessoPFExclusaoResponsabilidadeAnteriorID { get; set; }
        public ESituacaoProcessoPFExclusaoResponsabilidade SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual SolicitacaoPFExclusaoResponsabilidade SolicitacaoPFExclusaoResponsabilidade { get; set; }
        public virtual ProcessoPessoaFisica ProcessoPessoaFisica { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual Art Art { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual ProcessoPFExclusaoResponsabilidade ProcessoPFExclusaoResponsabilidadeAnterior { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public bool ArtPodeSerImpressa => Art != null && new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA, ESituacaoART.CONCLUÍDA }.Contains(Art.SituacaoValorID);

        public override bool EstadoValido()
        {
            if (EmpresaSistemaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Empresa do Sistema!");

            if (SituacaoValorID != ESituacaoProcessoPFExclusaoResponsabilidade.ATIVO)
                AdicionarQuebraDeRegra("A situação deve ser ATIVO!");

            if (SolicitacaoPFExclusaoResponsabilidadeID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Solicitação Item!");

            if (TituloProfissionalID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Título!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        public void Substituir(int usuarioID)
        {
            if(SituacaoValorID == ESituacaoProcessoPFExclusaoResponsabilidade.SUBSTITUÍDA) return;

            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
            SituacaoValorID = ESituacaoProcessoPFExclusaoResponsabilidade.SUBSTITUÍDA;
        }
    }
}