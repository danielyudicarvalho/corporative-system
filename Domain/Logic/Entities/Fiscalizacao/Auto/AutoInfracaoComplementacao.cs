namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using Commons.Util;
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.Collections.Generic;
    public class AutoInfracaoComplementacao : BaseEntity
    {
        public AutoInfracaoComplementacao() { }
        public int AutoInfracaoComplementacaoID { get; set; }
        public int AutoInfracaoID { get; set; }
        public int? ProfissionalPessoaID { get; set; }
        public int? EmpresaPessoaID { get; set; }
        public int? ArtID { get; set; }
        public string Observacao { get; set; }
        public ESituacaoAIComplementacaoDefesaInstrucao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }


        public virtual AutoInfracao Auto { get; set; }
        public virtual ICollection<DefesaAutoInfracao> Defesas { get; set; } = new List<DefesaAutoInfracao>();
        public virtual ICollection<AutoInfracaoInstrucao> Instrucoes { get; set; } = new List<AutoInfracaoInstrucao>();
        public virtual Art.Art Art { get; set; }
        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual EmpresaSistema Empresa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }


        public void VerificaSeEstaComSituacao(ESituacaoAIComplementacaoDefesaInstrucao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação não é {situacao.Descricao()}");
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoAIComplementacaoDefesaInstrucao.ATIVO);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoAIComplementacaoDefesaInstrucao.CANCELADO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }


        public override bool EstadoValido()
        {
            if (!ProfissionalPessoaID.HasValue && !EmpresaPessoaID.HasValue)
                AdicionarQuebraDeRegra("Informe o profissional ou empresa rsponsável do AI!");

            if (ProfissionalPessoaID.HasValue && EmpresaPessoaID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido informar profissional e empresa do AI para o mesmo complemento!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }

        internal void InformarUsuarioDataSituacaoCadastro(int usuarioID)
        {
            if (AutoInfracaoComplementacaoID > 0) return;

            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoAIComplementacaoDefesaInstrucao.ATIVO;
            DataCadastro = DateTime.Now;
        }
    }
}
