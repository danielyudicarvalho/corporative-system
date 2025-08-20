namespace Domain.Logic.Entities.GestaoDocumento
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class GeDocPalavraChave : BaseEntity
    {
        public GeDocPalavraChave() { }

        public GeDocPalavraChave(string descricao, int usuarioID)
        {
            Descricao = descricao;
            SituacaoValorID = ESituacaoGeDocPalavraChave.ATIVA;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int GeDocPalavraChaveID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoGeDocPalavraChave SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<GeDocPalavra> Palavras { get; set; } = new List<GeDocPalavra>();

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        public override string ToString()
        {
            return Descricao;
        }

        public void VerificaSeEstaComSituacao(ESituacaoGeDocPalavraChave situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A palavra chave não está {situacao.Descricao()}!");
        }
    }
}