using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro.PF.Profissional;

namespace Domain.Logic.Factories.Cadastro.ProfissionalSistema
{
    using Interfaces.Factories.Financeiro.Anuidade;
    using Financeiro.Anuidade;
    using Entities.Cadastro;
    using System.Collections.Generic;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using static System.DateTime;
    using System;
    using Interfaces.Factories.Cadastro.ProfissionalSistema;
    using Interfaces.Factories.Cadastro;
    using System.Linq;

    public class ProfissionalSistemaFactory : IProfissionalSistemaFactory
    {
        private readonly IAnuidadeProfissionalFactory _anuidadeProfissionalFactory;
        private readonly IRestricaoFactory _restricaoFactory;
        private readonly IProfissionalTituloFactory _profissionalTituloFactory;
        private readonly DateTime Hoje;

        public ProfissionalSistemaFactory(int exercicioGeracaoAnuidade)
        {
            Hoje = new DateTime(exercicioGeracaoAnuidade, Today.Month, Today.Day);
            _anuidadeProfissionalFactory = new AnuidadeProfissionalFactory(exercicioGeracaoAnuidade);
            _restricaoFactory = new RestricaoFactory();
            _profissionalTituloFactory = new ProfissionalTituloFactory();
        }

        private Entities.Cadastro.PF.Profissional.ProfissionalSistema _profissionalSistema;

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema Profissional
        {
            get
            {
                MontarProfissionalBasico();
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalInativo
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalSemEnderecoCorrespondencia
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.Enderecos = new List<Endereco>();
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalVistoSemEndercoMS
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.NumeroRegistro = "654321";
                _profissionalSistema.NumeroVisto = "123456";
                _profissionalSistema.UFRegistroID = EUF.PR;
                _profissionalSistema.DataNascimento = new DateTime(Hoje.Year, Hoje.Month, Hoje.Day);
                _profissionalSistema.Enderecos = new List<Endereco>
                {
                    new Endereco
                    {
                        Bairro = "Bairro",
                        Cep = "05045040",
                        Logradouro = "Logradouro",
                        MunicipioID = 3287,
                        SituacaoValorID = ESituacaoEndereco.ATIVO,
                        Municipio = new Municipio
                        {
                            UnidadeFederativaID = (int) EUF.PR
                        }
                    }
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComDesconto90PorCento
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.DataInicioDesconto = Hoje;
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalSemDesconto90PorCento
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.DataNascimento = new DateTime(Hoje.Year, Hoje.Month, Hoje.Day);
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComMaisDeTresExerciciosEmAberto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalEmAberto,
                    _anuidadeProfissionalFactory.AnuidadeProfissionalEmAberto,
                    _anuidadeProfissionalFactory.AnuidadeProfissionalEmAberto
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalProvisorioVencido
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.Titulos = new List<ProfissionalTitulo>
                {
                    new ProfissionalTitulo
                    {
                        DataFim = Hoje.AddYears(-1),
                        SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                        TituloProfissional = new TituloProfissional
                        {
                            NivelFormacaoID = ENivelFormacao.GRADUAÇÃO
                        }
                    }
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComPrimeiraAnuidadeEmAberto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalPrimeiraAnuidadeEmAberto
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComRenegociacaoEmAberto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalRenegociacaoEmAberto
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalSemDescontoComExercicioAnteriorEmAberto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalExercicioAnteriorEmAberto
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalSemDescontoComExercicioAnteriorEmAbertoCancelado
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalExercicioAnteriorEmAbertoCancelado
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComDescontoNoExercicioAnteriorComExercicioAnteriorEmAberto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.DataInicioDesconto = Hoje.AddYears(-1);
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalExercicioAnteriorEmAberto
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComDescontoNoExercicioAtualComExercicioAnteriorEmAberto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.DataInicioDesconto = Hoje;
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalExercicioAnteriorEmAberto
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComDescontoComExercicioAnteriorEmAberto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.DataInicioDesconto = Hoje;
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalExercicioAnteriorEmAberto
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComRestricaoDeAnuidade
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.Restricoes = new List<Restricao> { _restricaoFactory.RestricaoAtivaDeAnuidade };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalSemTitulo
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.Titulos = new List<ProfissionalTitulo>();
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalNivelTecnicoComDesconto90PorCento
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.DataInicioDesconto = Hoje;
                _profissionalSistema.Titulos.First().TituloProfissional.NivelFormacaoID = ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO;
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalSemAnuidade
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>();
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComAnuidadeRecebidaDoConfeaEmABerto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional> { _anuidadeProfissionalFactory.AnuidadeProfissionalRecebidaDoConfeaEmAberto };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComAnuidadeDoExercicioAtiva
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                     _anuidadeProfissionalFactory.AnuidadeProfissionalExercicioAnteriorQuite,
                    _anuidadeProfissionalFactory.AnuidadeProfissionalEmAberto
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComPagamentoIniciadoEComParcelamentoEmAberto
        {
            get
            {
                MontarProfissionalBasico();
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                    _anuidadeProfissionalFactory.AnuidadeProfissionalComMaisDeUmaParcelaEComAprimeiraParcelaPaga
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComAnuidadeDoExercicioPaga
        {
            get
            {
                MontarProfissionalBasico();
                var anuidade = _anuidadeProfissionalFactory.AnuidadeProfissionalExercicioAnteriorQuite;
                anuidade.Ano = Hoje.Year;
                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                     anuidade
                };
                return _profissionalSistema;
            }
        }

        public Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalComAnuidadeDoExercicioParceladaEmDia
        {
            get
            {
                MontarProfissionalBasico();

                _profissionalSistema.AnuidadesProfissional = new List<AnuidadeProfissional>
                {
                _anuidadeProfissionalFactory.AnuidadeProfissionalComParcelamentoEmDia
            };
                return _profissionalSistema;
            }
        }

        private void MontarProfissionalBasico()
        {
            _profissionalSistema = new Entities.Cadastro.PF.Profissional.ProfissionalSistema
            {
                PessoaID = 1,
                UsuarioLogado = new UsuarioLogado { UsuarioID = 1 },
                UFRegistroID = EUF.MS,
                SituacaoProfissionalValorID = ESituacaoProfissionalSistema.ATIVO,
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
                },
                Titulos = new List<ProfissionalTitulo> { _profissionalTituloFactory.ProfissionalTituloValido },
                AnuidadesProfissional = new List<AnuidadeProfissional> { _anuidadeProfissionalFactory.AnuidadeProfissionalExercicioAnteriorQuite }
            };
        }
    }
}