namespace Domain.Logic.Entities.Eleicao
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Cadastro.PF.Profissional;
    using Autenticacao;
    using Cadastro;
    public class OpcaoLocalVotacao : BaseEntity
    {
        public OpcaoLocalVotacao() { }

        public OpcaoLocalVotacao(int localVotacaoID, int profissionalID, int usuarioID)
        {
            LocalVotacaoID = localVotacaoID;
            ProfissionalSistemaID = profissionalID;
            SituacaoValorID = ESituacaoOpcaoLocalVotacao.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
            Protocolo = new Protocolo(ETipoProtocolo.Pessoa_Física);
        }
        public int OpcaoLocalVotacaoID { get; set; }
        public long? ProtocoloID { get; set; }
        public int LocalVotacaoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public string SituacaoAnuidade { get; set; }
        public ESituacaoOpcaoLocalVotacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual LocalVotacao LocalVotacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoOpcaoLocalVotacao.CANCELADO) return;

            SituacaoValorID = ESituacaoOpcaoLocalVotacao.CANCELADO;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        public override bool EstadoValido()
        {
            if (LocalVotacaoID <= 0)
                AdicionarQuebraDeRegra("Informe o Local de Votação!");

            if (ProfissionalSistemaID <= 0)
                AdicionarQuebraDeRegra("Informe o Profissional do Sistema!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a Sitaução!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            if (Protocolo == null)
                AdicionarQuebraDeRegra("Protocolo não configurado!");

            return EhValido;
        }
    }
}
