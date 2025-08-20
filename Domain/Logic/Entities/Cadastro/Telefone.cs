namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using static System.DateTime;
    public class Telefone : BaseEntity
    {
        public int TelefoneID { get; set; }
        public int? PessoaID { get; set; }
        public ETipoTelefone TipoTelefoneValorID { get; set; }
        public string DDD { get; set; }
        public string Numero { get; set; }
        public EOperadora? OperadoraValorID { get; set; }
        public string Contato { get; set; }
        public ESituacaoTelefone SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public Telefone Clone()
        {
            return new Telefone
            {
                PessoaID = PessoaID,
                TipoTelefoneValorID = TipoTelefoneValorID,
                DDD = DDD,
                Numero = Numero,
                OperadoraValorID = OperadoraValorID,
                Contato = Contato
            };
        }

        public override bool EstadoValido()
        {
            if (TipoTelefoneValorID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo de Telefone!");

            if (string.IsNullOrEmpty(DDD))
                AdicionarQuebraDeRegra("Informe o DDD!");
            else if (DDD.Length != 2)
                AdicionarQuebraDeRegra("Informe um DDD válido!");

            if (string.IsNullOrEmpty(Numero))
                AdicionarQuebraDeRegra("Informe o número de telefone!");
            else if (Numero.SoNumeros().Length < 8)
                AdicionarQuebraDeRegra("Informe um número de telefone válido!");

            //if (SituacaoValorID <= 0)
            //    AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            //if (UsuarioCadastroID <= 0)
            //    AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            //if (DataCadastro == MinValue)
            //    AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        public bool ValidarNovoTelefone()
        {
            if (SituacaoValorID != ESituacaoTelefone.ATIVO)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informada!");

            return EstadoValido();
        }

        public void AtribuirSituacaoUsuarioDataCadastro(int usuarioID)
        {
            if (TelefoneID != 0) return;

            SituacaoValorID = ESituacaoTelefone.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public void Excluir(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoTelefone.EXCLUÍDO) return;

            SituacaoValorID = ESituacaoTelefone.EXCLUÍDO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public override string ToString()
        {
            return $"({DDD}) - {Numero.FormatarNumeroTelefone()}";
        }
    }
}