using Domain.Architecture;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro;

namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro
{
    public class RegistroBoletoBBPagador : BaseEntity
    {
        public RegistroBoletoBBPagador(Pessoa pessoa)
        {
            tipoInscricao = pessoa.ObterTipoPessoa() == ETipoPessoa.FÍSICA ? 1 : 2;
            numeroInscricao = long.Parse(pessoa.CpfCnpj);
            nome = pessoa.Nome;
            endereco = pessoa.ObterEnderecoCorrespondencia().Logradouro;
            cep = pessoa.ObterEnderecoCorrespondencia().Cep;
            bairro = pessoa.ObterEnderecoCorrespondencia().Bairro;
            uf = pessoa.ObterEnderecoCorrespondencia().Municipio?.UnidadeFederativa?.UF;
            cidade = pessoa.ObterEnderecoCorrespondencia().Municipio?.Nome;
        }

        /// <summary>
        /// Tipo do registro do pagador, sendo 1 = Pessoa Física e 2 = Pessoa Jurídica.
        /// </summary>
        public int tipoInscricao { get; set; }

        /// <summary>
        /// Número de registro do pagador. Para o tipo = 1, informar CPF. Para o tipo = 2, informar CNPJ.
        /// </summary>
        public long numeroInscricao { get; set; }

        /// <summary>
        /// Nome do pagador.
        /// </summary>
        public string nome { get; set; }
        /// <summary>
        /// Endereço do pagador.
        /// </summary>
        public string endereco { get; set; }
        /// <summary>
        /// Código postal do pagador.
        /// </summary>
        public string cep { get; set; }
        /// <summary>
        /// Cidade do pagador.
        /// </summary>
        public string cidade { get; set; }
        /// <summary>
        /// Bairro do pagador.
        /// </summary>
        public string bairro { get; set; }

        /// <summary>
        /// Sigla do unidade federativa em que o pagador vive.
        /// </summary>
        public string uf { get; set; }

        /// <summary>
        /// Número de telefone do pagador.
        /// </summary>
        public string telefone { get; set; }


        public override bool EstadoValido()
        {
            if (tipoInscricao <= 0)
                AdicionarQuebraDeRegra("Pagador - Tipo do registro não informado!");

            if (numeroInscricao <= 0)
                AdicionarQuebraDeRegra("Pagador - Número deo registro não informado, CPF ou CNPJ!");

            if (string.IsNullOrEmpty(nome))
                AdicionarQuebraDeRegra("Pagador - Nome não informado");

            if (string.IsNullOrEmpty(endereco))
                AdicionarQuebraDeRegra("Pagador - Endereço não informado");

            if (string.IsNullOrEmpty(cep))
                AdicionarQuebraDeRegra("Pagador - CEP não informado");

            if (string.IsNullOrEmpty(cidade))
                AdicionarQuebraDeRegra("Pagador - Cidade não informado");

            if (string.IsNullOrEmpty(bairro))
                AdicionarQuebraDeRegra("Pagador - Bairro não informado");

            if (string.IsNullOrEmpty(uf))
                AdicionarQuebraDeRegra("Pagador - UF não informado");

            return EhValido;
        }
    }
}
