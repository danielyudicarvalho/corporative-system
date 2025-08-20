using System.Collections.Generic;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Cadastro.PJ;
using Domain.Logic.Entities.Cadastro.PJ.Empresa;
using Domain.Logic.Factories.Financeiro.Anuidade;
using Domain.Logic.Interfaces.Factories.Cadastro;
using Domain.Logic.Interfaces.Factories.Cadastro.Empresa;
using Domain.Logic.Interfaces.Factories.Financeiro.Anuidade;
using static System.DateTime;

namespace Domain.Logic.Factories.Cadastro.Empresa
{
    public class EmpresaSistemaFactory : IEmpresaSistemaFactory
    {
        private readonly IAnuidadeEmpresaFactory _anuidadeEmpresaFactory;
        private readonly IRestricaoFactory _restricaoFactory;

        private EmpresaSistema _empresaSistema;


        public EmpresaSistemaFactory()
        {
            _anuidadeEmpresaFactory = new AnuidadeEmpresaFactory();
            _restricaoFactory = new RestricaoFactory();
        }

        public EmpresaSistema EmpresaVistoObraServico
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.NumeroVisto = "465454654";
                _empresaSistema.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO;
                _empresaSistema.DataEmissaoVisto = Today;
                _empresaSistema.DataValidadeVisto = Today.AddMonths(6);

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaTipoBanco
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.TipoEmpresaValorID = ETipoEmpresa.Banco;

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaMatrizSemCapitalSocial
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.CapitalSocial = null;

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaFilialSemMatriz
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.CpfCnpj = "11848803000206";
                _empresaSistema.EhMatriz =false;
                _empresaSistema.CapitalSocialInformadoNaMatriz = true;

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaFilialMatrizSemCapitalSocial
        {
            get
            {
                _empresaSistema = EmpresaFilialSemMatriz;
                _empresaSistema.Matriz = new PessoaJuridica {CpfCnpj = "11848803000117"};

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaFilialSemCapitalSocial
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.EhMatriz = false;
                _empresaSistema.CpfCnpj = "11848803000206";
                _empresaSistema.CapitalSocialInformadoNaMatriz = false;
                _empresaSistema.CapitalSocial = null;
                _empresaSistema.Matriz = new PessoaJuridica { CpfCnpj = "11848803000117" };

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaInativa
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaComRestricaoDeAnuidade
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.Restricoes.Add(_restricaoFactory.RestricaoAtivaDeAnuidade);

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaComAnuidadeDoExercicioPaga
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.AnuidadeEmpresaDoExercicioPaga);

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaSemEndereco
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.Enderecos = new List<Endereco>();

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaSemEnderecoCorrespondencia
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.Enderecos = new List<Endereco>
                {
                    new Endereco
                    {
                        Bairro = "Bairro",
                        Cep = "05045040",
                        Logradouro = "Logradouro",
                        MunicipioID = (int) EMunicipioMS.CAMPO_GRANDE,
                        TipoEnderecoValorID = ETipoEndereco.COMERCIAL,
                        Municipio = new Municipio
                        {
                            UnidadeFederativaID = (int) EUF.MS
                        }
                    }
                };

                return _empresaSistema;
            }
        }


        public EmpresaSistema EmpresaComPrimeiraAnuidadeEmAberto
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.AnuidadeEmpresaPrimeiraAnuidadeEmAberto);

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaComMaisTresAnuidadeEmAberto
        {
            get
            {
                MontarEmpresaBasico();

                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.GeraAnuidadeEmAberto(Today.Year -1));
                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.GeraAnuidadeEmAberto(Today.Year - 2));
                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.GeraAnuidadeEmAberto(Today.Year - 3));
                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.GeraAnuidadeEmAberto(Today.Year - 4));

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaComRenegociacaoEmAberto
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.AnuidadeEmpresaRenegociacaoEmAberto);

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaComParcelamentoIniciadoEComParcelasEmAberto
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.AnuidadeEmpresaComParcelamentoEmAberto);

                return _empresaSistema;
            }
        }

        public EmpresaSistema EmpresaComParcelamentoEmDia
        {
            get
            {
                MontarEmpresaBasico();
                _empresaSistema.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.AnuidadeEmpresaComParcelamentoEmDia);

                return _empresaSistema;
            }
        }


        private void MontarEmpresaBasico()
        {
            _empresaSistema = new EmpresaSistema
            {
                PessoaID = 222,
                CpfCnpj = "11848803000117",
                EhMatriz = true,
                NumeroRegistro = "123456",
                SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA,
                TipoEmpresaSistemaValorID =  ETipoEmpresaSistema.REGISTRO_NORMAL,
                TipoEmpresaValorID = ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA,
                CapitalSocial = 100,

                Enderecos = new List<Endereco>
                {
                   new Endereco
                   {
                       Bairro = "Bairro",
                       Cep = "05045040",
                       Logradouro = "Logradouro",
                       MunicipioID = (int)EMunicipioMS.CAMPO_GRANDE,
                       TipoEnderecoValorID =  ETipoEndereco.CORRESPONDÊNCIA,
                       SituacaoValorID = ESituacaoEndereco.ATIVO,
                       Municipio =  new Municipio
                       {
                           UnidadeFederativaID = (int)EUF.MS
                       }
                   }
                }
            };
        }

        public EmpresaSistema GeraEmpresaComCapitalSocial(decimal capitalSocial)
        {
           MontarEmpresaBasico();
           _empresaSistema.CapitalSocial = capitalSocial;


            return _empresaSistema;
        }

        public EmpresaSistema GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(decimal capitalSocial, int exercio)
        {

            var empresa = GeraEmpresaComCapitalSocial(capitalSocial);
            empresa.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.GeraAnuidadeEmAberto(exercio -1));

            return empresa;
        }

        public EmpresaSistema GeraEmpresaComCapitalSocialEAsDuasAnuidadesAnteriroresEmAberto(decimal capitalSocial, int exercio)
        {
            var empresa = GeraEmpresaComCapitalSocial(capitalSocial);
            empresa.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.GeraAnuidadeEmAberto(exercio - 2));
            empresa.AnuidadesEmpresa.Add(_anuidadeEmpresaFactory.GeraAnuidadeEmAberto(exercio - 1));

            return empresa;
        }

        public EmpresaSistema GeraEmpresaFilialSemCapitalSocial(decimal capitalSocialMariz)
        {
            var matriz = GeraEmpresaComCapitalSocial(capitalSocialMariz);

            var filial = EmpresaFilialSemMatriz;

            filial.Matriz = matriz;
            filial.CapitalSocial = null;

            return filial;
        }
    }
}
