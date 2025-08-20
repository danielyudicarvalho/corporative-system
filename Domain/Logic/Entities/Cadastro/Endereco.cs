namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Fiscalizacao;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class Endereco : Auditor
    {
        public Endereco() { }

        public Endereco(EnderecoFiscalizacao enderecoFiscalizacao)
        {
            Cep = enderecoFiscalizacao.Cep;
            Complemento = enderecoFiscalizacao.Complemento;
            Numero = enderecoFiscalizacao.Numero;
            Bairro = enderecoFiscalizacao.Bairro;
            Logradouro = enderecoFiscalizacao.Logradouro;
            MunicipioID = enderecoFiscalizacao.MunicipioID ?? 0;
            CaixaPostal = enderecoFiscalizacao.CaixaPostal;
            TipoEnderecoValorID = ETipoEndereco.CORRESPONDÊNCIA;
        }

        public int EnderecoID { get; set; }
        public ETipoEndereco TipoEnderecoValorID { get; set; }
        public int? PessoaID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public int? PaisID { get; set; }
        public string Bairro { get; set; }
        public int MunicipioID { get; set; }
        public string Complemento { get; set; }
        public ESituacaoEndereco SituacaoValorID { get; set; }
        public string CaixaPostal { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public bool EhCaixaPostal => !string.IsNullOrEmpty(CaixaPostal);
        public virtual Municipio Municipio { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual Pais Pais { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Curriculo.Curriculo> Curriculos { get; set; }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(CaixaPostal))
                return $"{Logradouro}, {Numero} - {Bairro} - {Municipio?.Nome}/{Municipio?.UnidadeFederativa?.UF} {Cep.FormatarCep()} {Complemento}".Trim();

            return $"Caixa Postal: {CaixaPostal} {Cep.FormatarCep()} - {Municipio?.Nome}/{Municipio?.UnidadeFederativa?.UF}";
        }

        public override bool EstadoValido()
        {
            if (TipoEnderecoValorID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo do Endereço!");

            if (string.IsNullOrEmpty(Cep))
                AdicionarQuebraDeRegra("Informe o CEP!");

            else if (Cep.RemoveMascara().Length != 8)
                AdicionarQuebraDeRegra("CEP deve conter 8 dígitos!");

            if (MunicipioID == 0)
                AdicionarQuebraDeRegra("Informe o Município!");

            if (PaisID != null && PaisID == 0)
                AdicionarQuebraDeRegra("Informe o País!");

            if (EhCaixaPostal) return EhValido;

            if (string.IsNullOrEmpty(Logradouro))
                AdicionarQuebraDeRegra("Informe o Logradouro!");

            if (string.IsNullOrEmpty(Numero))
                AdicionarQuebraDeRegra("Informe o Número!");
            else if (Numero.Length > 20)
                AdicionarQuebraDeRegra("O número deve ter no máximo 20 caracteres!");

            if (string.IsNullOrEmpty(Bairro))
                AdicionarQuebraDeRegra("Informe o Bairro!");

            return EhValido;
        }

        public bool ValidarNovoEndereco()
        {
            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informada!");

            return EstadoValido();
        }

        internal void AtribuirSituacaoUsuarioDataCadastro(int usuarioID)
        {
            if (EnderecoID != 0) return;

            SituacaoValorID = ESituacaoEndereco.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        internal void Excluir(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoEndereco.EXCLUÍDO) return;

            SituacaoValorID = ESituacaoEndereco.EXCLUÍDO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}