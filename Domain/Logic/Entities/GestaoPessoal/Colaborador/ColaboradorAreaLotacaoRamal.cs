namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;
    using Administracao;
    public class ColaboradorAreaLotacaoRamal : BaseEntity
    {
        public int ColaboradorAreaLotacaoRamalID { get; set; }
        public int? PessoaAreaID { get; set; }
        public int Ramal { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ESituacaoColaboradorAreaLotacaoRamal SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual PessoaArea PessoaArea { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (Ramal <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Ramal!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoColaboradorAreaLotacaoRamal.ATIVO;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoColaboradorAreaLotacaoRamal.ATIVO)
            {
                AdicionarQuebraDeRegra($"Não é possível cancelar o ramal {Ramal} da lotação {PessoaArea?.Area.Descricao} porque ele está {SituacaoValorID.Descricao()}!");
                return;
            }

            SituacaoValorID = ESituacaoColaboradorAreaLotacaoRamal.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}