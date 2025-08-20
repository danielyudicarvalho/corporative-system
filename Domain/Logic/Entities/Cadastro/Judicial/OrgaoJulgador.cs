namespace Domain.Logic.Entities.Cadastro.Judicial
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    public class OrgaoJulgador : BaseEntity
    {
        public OrgaoJulgador() {}

        public OrgaoJulgador(string descricao, int usuarioID)
        {
            Descricao = descricao;
            SituacaoValorID = ESituacaoOrgaoJulgador.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
        }

        public int OrgaoJulgadorID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoOrgaoJulgador SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }


        public bool VerificaSePodeCancelar()
        {
            if (SituacaoValorID == ESituacaoOrgaoJulgador.CANCELADO)
                AdicionarQuebraDeRegra("O foro já foi cancelado!");

            return EhValido;
        }


        public void Cancelar(int usuarioID)
        {
            if(!VerificaSePodeCancelar()) return;

            SituacaoValorID = ESituacaoOrgaoJulgador.CANCELADO;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override bool EstadoValido()
        {
            if(string.IsNullOrEmpty(Descricao))
               AdicionarQuebraDeRegra("Informe a descrição!");

            if(SituacaoValorID <= 0)
               AdicionarQuebraDeRegra("Informe a situação!");

            if(UsuarioCadastroID <=0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }
    }
}