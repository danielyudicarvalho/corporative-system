namespace Domain.Logic.Entities.Cadastro
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;

    public class Cartorio : BaseEntity
    {
        public Cartorio() {}

        public Cartorio(string nome, int usuarioID)
        {
            Nome = nome;
            SituacaoValorID = ESituacaoCartorio.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
        }

        public int CartorioID { get; set; }

        public string Nome { get; set; }

        public ESituacaoCartorio SituacaoValorID { get; set; }

        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public bool VerificaSePodeCancelar()
        {
            if (SituacaoValorID == ESituacaoCartorio.CANCELADO)
                AdicionarQuebraDeRegra("O cartório já foi cancelado!");

            return EhValido;
        }

        public void Cancelar(int usuarioID)
        {
            if (!VerificaSePodeCancelar()) return;

            SituacaoValorID = ESituacaoCartorio.CANCELADO;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Informe o Nome!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        public override string ToString()
        {
            return Nome;
        }
    }
}
