namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class UsuarioWbsUrl : BaseEntity
    {

        public UsuarioWbsUrl()
        {

        }
        public UsuarioWbsUrl(string url, int usuarioID)
        {
            Url = url;
            SituacaoValorID = ESituacao.ATIVO;
            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
        }

        public int UsuarioWbsUrlID { get; set; }
        public int UsuarioWbsID { get; set; }
        public string Url { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual UsuarioWbs UsuarioWbs { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Url))
                AdicionarQuebraDeRegra("URL não informada!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Data de Cadastro não informada!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de Cadastro não informado!");

            return EhValido;
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacao.CANCELADO) return;

            SituacaoValorID = ESituacao.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}
