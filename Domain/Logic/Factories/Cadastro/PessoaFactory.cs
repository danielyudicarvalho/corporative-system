namespace Domain.Logic.Factories.Cadastro
{
    using ConstantTypes;
    using Interfaces.Factories.Cadastro;
    using Entities.Cadastro;
    using System.Collections.Generic;
    using ConstantTypes.Cadastro;

    public class PessoaFactory : IPessoaFactory
    {
        private Pessoa _pessoa;

        public Pessoa PessoaComEnderecoDeCorrespondecia
        {
            get
            {
                MontarPessoaBasica();
                _pessoa.Enderecos = new List<Endereco>
                {
                    new Endereco
                    {
                        TipoEnderecoValorID = ETipoEndereco.CORRESPONDÊNCIA,
                        Bairro = "Bairro",
                        Cep = "99999999",
                        Logradouro = "Logradouro",
                        Numero = "S/N",
                        SituacaoValorID = ESituacaoEndereco.ATIVO,
                        MunicipioID = (int)EMunicipioMS.CAMPO_GRANDE
                    }
                };
                return _pessoa;
            }
        }

        public Pessoa PessoaSemEnderecoDeCorrespondecia
        {
            get
            {
                MontarPessoaBasica();
                return _pessoa;
            }
        }

        private void MontarPessoaBasica()
        {
            _pessoa = new Pessoa
            {
                CpfCnpj = "99999999999",
                Nome = "Pessoa",
                Email = "pessoa@gmail.com"
            };
        }
    }
}