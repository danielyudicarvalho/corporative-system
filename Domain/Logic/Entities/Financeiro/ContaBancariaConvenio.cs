namespace Domain.Logic.Entities.Financeiro
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using static System.DateTime;
    public class ContaBancariaConvenio : BaseEntity
    {
        public int ContaBancariaConvenioID { get; set; }
        public int GrupoParticionamentoID { get; set; }
        public int ContaBancariaID { get; set; }
        public int Codigo { get; set; }
        public int? NumeroCarteira { get; set; }
        public int? Digito { get; set; }
        public ESituacaoContaBancaria SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ContaBancaria ContaBancaria { get; set; }
        public virtual GrupoParticionamento GrupoParticionamento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (Codigo <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Código do convênio!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (GrupoParticionamentoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Grupo de particionamento!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }
    }
}