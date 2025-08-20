namespace Domain.Logic.Entities.Financeiro
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ChavePix : BaseEntity
    {
        public ChavePix() { }

        public ChavePix(string chave, ETipoChavePix tipoValorID, int usuarioID)
        {
            Chave = chave;
            TipoValorID = tipoValorID;
            SituacaoValorID = ESituacaoChavePix.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ChavePixID { get; set; }
        public int PessoaID { get; set; }
        public string Chave { get; set; }
        public ETipoChavePix TipoValorID { get; set; }
        public ESituacaoChavePix SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public string ChaveFormatada => TipoValorID == ETipoChavePix.CPF__CNPJ ? Chave?.FormatarIeCpfCnpj() : TipoValorID == ETipoChavePix.Telefone ? $"({Chave.Substring(0, 2)}) {Chave.Substring(2)}" : Chave;

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public bool EstadoValido(ETipoPessoa tipoPessoa)
        {
            if (TipoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da chave!");

            if (string.IsNullOrWhiteSpace(Chave))
                AdicionarQuebraDeRegra("Obrigatório informar a chave!");
            else if (TipoValorID > 0)
            {
                switch (TipoValorID)
                {
                    case ETipoChavePix.CPF__CNPJ:
                        if (!Chave.ValidaCpfCnpj())
                            AdicionarQuebraDeRegra($"{TipoValorID.Descricao()} inválido!");
                        else switch (tipoPessoa)
                        {
                            case ETipoPessoa.FÍSICA when !Chave.ValidarCPF():
                                AdicionarQuebraDeRegra("A chave deve ser CPF!");
                                break;
                            case ETipoPessoa.JURÍDICA when !Chave.ValidarCnpj():
                                AdicionarQuebraDeRegra("A chave deve ser CNPJ!");
                                break;
                        }
                        break;
                    case ETipoChavePix.E___mail:
                        if (!Chave.ValidaEmail())
                            AdicionarQuebraDeRegra($"{TipoValorID.Descricao()} inválido!");
                        break;
                    case ETipoChavePix.Telefone:
                        var ddd = Chave.Substring(0, 2);
                        var numero = Chave.Substring(2);

                        var dddLista = Enum.GetValues(typeof(ECodigoDDD)).Cast<ECodigoDDD>().ToList();
                        if (dddLista.All(x => x.Descricao().RemoveEspacoVazio() != ddd))
                            AdicionarQuebraDeRegra("DDD inválido!");

                        if (numero.Length != 9)
                            AdicionarQuebraDeRegra("Número inválido!");
                        break;
                }
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoChavePix.CANCELADA)
            {
                AdicionarQuebraDeRegra($"A chave pix {Chave} já foi cancelada!");
                return;
            }

            SituacaoValorID = ESituacaoChavePix.CANCELADA;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override string ToString()
        {
            return $"{TipoValorID.Descricao()} - {ChaveFormatada}";
        }
    }
}