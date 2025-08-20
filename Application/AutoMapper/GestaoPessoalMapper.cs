namespace Application.AutoMapper
{
    using Domain.Logic.Entities.Cadastro.PF;
    using Application.ViewModel.Cadastro.Pessoa.Fisica.Visualizar;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.GestaoPessoal;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.GestaoPessoal.VetorRH;
    using Domain.Logic.Entities.Poco.GestaoPessoal;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Administracao;
    using ViewModel.Cadastro.Valor;
    using ViewModel.DividaAtiva.Executiva.Peticionamento;
    using ViewModel.GestaoPessoal.Colaborador;
    using ViewModel.GestaoPessoal.Colaborador.Manutencao;
    using ViewModel.GestaoPessoal.Folha;
    using ViewModel.GestaoPessoal.Holerite;
    using ViewModel.GestaoPessoal.Ramal.Manutencao;
    using ViewModel.GestaoPessoal.VetorRH;
    using ViewModel.GestaoPessoal.Colaborador.Visualizar;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;

    public class GestaoPessoalMapper : Profile
    {
        public GestaoPessoalMapper()
        {
            CreateMap<FolhaPagamento, FolhaPagamentoViewModel>()
                .ForMember(p => p.NomeUsuarioCadastro, o =>
                {
                    o.PreCondition(x => x.UsuarioCadastro != null);
                    o.MapFrom(x => x.UsuarioCadastro.PessoaFisica.Nome.ToUpper());
                })
                .ForMember(p => p.NomeUsuarioAtivacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtivacao != null);
                    o.MapFrom(x => x.UsuarioAtivacao.PessoaFisica.Nome.ToUpper());
                })
                .ForMember(p => p.NomeUsuarioAtualizacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtualizacao != null);
                    o.MapFrom(x => x.UsuarioAtualizacao.PessoaFisica.Nome.ToUpper());
                });
            CreateMap<FolhaPagamentoViewModel, FolhaPagamento>();
            CreateMap<CodigoCalculo, CodigoCalculoViewModel>();
            CreateMap<HoleriteViewModel, Holerite>();
            CreateMap<PessoaArea, ResultadoConsultaColaboradorAreaLotacaoViewModel>()
                .ForMember(x => x.DescricaoArea, y => y.MapFrom(z => z.Area.ToString()));
            CreateMap<Colaborador, ResultadoConsultaColaboradorViewModel>()
                .ForMember(x => x.Cpf, y => y.MapFrom(z => z.PessoaFisica != null ? z.PessoaFisica.Cpf : string.Empty))
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.PessoaFisica != null ? z.PessoaFisica.Nome : string.Empty))
                .ForMember(x => x.NomeCargo, y =>
                {
                    y.PreCondition(x => x.EnquadramentoFuncionalEstaAtivo());
                    y.MapFrom(z => z.EnquadramentoFuncional.Cargo);
                })
                .ForMember(x => x.Lotacoes, y => y.MapFrom(z => z.PessoaFisica.PessoasAreasValidas))
                .ForMember(x => x.PodeEditar, y => y.MapFrom(z => z.PodeEditar()))
                .ForMember(x => x.PodeAtivar, y => y.MapFrom(z => z.PodeAtivar()))
                .ForMember(x => x.PodeInativar, y => y.MapFrom(z => z.PodeInativar()));

            CreateMap<InserirColaboradorAreaLotacaoViewModel, PessoaArea>()
                .ForMember(x => x.DataInicio, y => y.MapFrom(z => z.DataInicioLotacao))
                .ForMember(x => x.CargoID, y => y.MapFrom(z => z.CargoLotacaoID))
                .ForMember(x => x.Ramais, y => y.MapFrom(z => z.Ramais.Select(r => new ColaboradorAreaLotacaoRamal { Ramal = r })));

            CreateMap<PessoaArea, InserirColaboradorAreaLotacaoViewModel>()
                .ForMember(x => x.DescricaoArea, y => y.MapFrom(z => z.Area != null ? z.Area.DescricaoComSigla : string.Empty))
                .ForMember(x => x.DataInicioLotacao, y => y.MapFrom(z => z.DataInicio))
                .ForMember(x => x.Ramais, y => y.MapFrom(z => z.RamaisAtivos.Select(r => r.Ramal)))
                .ForMember(x => x.CargoLotacao, y => y.MapFrom(z => z.Cargo))
                .ForMember(x => x.CargoLotacaoID, y => y.MapFrom(z => z.CargoID));


            CreateMap<VisualizarPessoaAreaViewModel, InserirColaboradorAreaLotacaoViewModel>()
                .ForMember(x => x.DescricaoArea, y => y.MapFrom(z => z.Area))
                .ForMember(x => x.CargoLotacao, y => y.MapFrom(z => z.Cargo))
                .ForMember(x => x.CargoLotacaoID, y => y.MapFrom(z => z.CargoID))
                .ForMember(x => x.DataInicioLotacao, y => y.MapFrom(z => z.DataInicio));

            CreateMap<EditarOuInserirColaboradorViewModel, ColaboradorEnquadramentoFuncional>()
                .ForMember(x => x.DataInicio, y => y.MapFrom(z => z.DataInicioEnquadramento));
            CreateMap<EditarOuInserirColaboradorViewModel, Colaborador>()
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(x => x.Lotacoes.Any());
                    y.MapFrom(z => new PessoaFisica { PessoasAreas = Mapper.Map<List<PessoaArea>>(z.Lotacoes) });
                })
                .ForMember(x => x.Enquadramentos, y => y.MapFrom(z => new List<ColaboradorEnquadramentoFuncional> { Mapper.Map<ColaboradorEnquadramentoFuncional>(z) }));
            CreateMap<Colaborador, EditarOuInserirColaboradorViewModel>()
                .ForMember(x => x.Cpf, y => y.MapFrom(u => u.PessoaFisica.Cpf))
                .ForMember(x => x.Nome, y => y.MapFrom(u => u.PessoaFisica.Nome))
                .ForMember(x => x.DataValidade, y => y.MapFrom(z => !z.Efetivo ? z.DataValidade : null))
                .ForMember(x => x.DataInicioEnquadramento, y => y.MapFrom(z => z.EnquadramentoFuncionalEstaAtivo() ? z.EnquadramentoFuncional.DataInicio : (DateTime?)null))
                .ForMember(x => x.EnquadramentoFuncionalExigeInfoConselho, y => y.MapFrom(z => z.EnquadramentoFuncionalEstaAtivo() && z.EnquadramentoFuncional.Cargo.EnquadramentoFuncionalExigeInfoConselho()))
                .ForMember(x => x.TipoConselhoValorID, y => y.MapFrom(z => z.EnquadramentoFuncionalEstaAtivo() && z.EnquadramentoFuncional.Cargo.EnquadramentoFuncionalExigeInfoConselho() ? z.TipoConselhoValorID : null))
                .ForMember(x => x.TiposConselho, y => y.MapFrom(z => z.EnquadramentoFuncionalEstaAtivo() && z.EnquadramentoFuncional.Cargo.EnquadramentoFuncionalExigeInfoConselho() ? Mapper.Map<List<ValorViewModel>>(z.EnquadramentoFuncional.Cargo.TiposConselho) : Enumerable.Empty<ValorViewModel>()))
                .ForMember(x => x.NumeroConselho, y => y.MapFrom(z => z.EnquadramentoFuncionalEstaAtivo() && z.EnquadramentoFuncional.Cargo.EnquadramentoFuncionalExigeInfoConselho() ? z.NumeroConselho : null))
                .ForMember(x => x.CargoID, y => y.MapFrom(z => z.EnquadramentoFuncionalEstaAtivo() ? z.EnquadramentoFuncional.CargoID : (int?)null))
                .ForMember(x => x.ColaboradorEnquadramentoFuncionalID, y => y.MapFrom(z => z.EnquadramentoFuncionalEstaAtivo() ? z.ColaboradorEnquadramentoFuncionalID : null))
                .ForMember(x => x.Cargos, y => y.MapFrom(z => z.EnquadramentoFuncionalEstaAtivo() ? new List<CargoViewModel> { Mapper.Map<CargoViewModel>(z.EnquadramentoFuncional.Cargo) } : Enumerable.Empty<CargoViewModel>()))
                .ForMember(x => x.Lotacoes, y => y.MapFrom(z => z.PessoaFisica.PessoasAreasValidas));
            CreateMap<RamalGestaoPessoal, ResultadoConsultaRamalGestaoPessoalViewModel>();
            CreateMap<Colaborador, ColaboradorViewModel>()
                .ForMember(x => x.NomeCargoEnquadramentoFuncional, y => y.MapFrom(z => z.EnquadramentoFuncional != null ? z.EnquadramentoFuncional.Cargo.Nome : string.Empty))
                .ForMember(x => x.NomePessoaFisica, y => y.MapFrom(z => z.PessoaFisica != null ? z.PessoaFisica.Nome : string.Empty))
                .ForMember(x => x.CpfPessoaFisica, y => y.MapFrom(z => z.PessoaFisica != null ? z.PessoaFisica.Cpf : string.Empty));
            CreateMap<Colaborador, ColaboradorGerarPeticionamentoDividaAtivaExecutivaViewModel>()
                .ForMember(x => x.NomeCargoEnquadramentoFuncional, y => y.MapFrom(z => z.EnquadramentoFuncional != null ? z.EnquadramentoFuncional.Cargo.Nome : string.Empty))
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.PessoaFisica.Nome));


            CreateMap<ColaboradorEnquadramentoFuncional, VisualizarColaboradorEnquadramentoFuncionalViewModel>();

            CreateMap<Colaborador, VisualizarColaboradorViewModel>()
                .ForMember(x => x.Cpf, y => y.MapFrom(u => u.PessoaFisica.Cpf))
                .ForMember(x => x.Nome, y => y.MapFrom(u => u.PessoaFisica.Nome))

                .ForMember(x => x.CargoID, y =>
                {
                    y.PreCondition(x => x.EnquadramentoFuncionalEstaAtivo());
                    y.MapFrom(z => z.EnquadramentoFuncional.CargoID);
                })
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(x => x.EnquadramentoFuncionalEstaAtivo());
                    y.MapFrom(z => z.EnquadramentoFuncional.Cargo);
                })
                .ForMember(x => x.DataInicioEnquadramento, y =>
                {
                    y.PreCondition(x => x.EnquadramentoFuncionalEstaAtivo());
                    y.MapFrom(z => z.EnquadramentoFuncional.DataInicio);
                })
                .ForMember(t => t.PessoasAreas, x => x.MapFrom(u => u.PessoaFisica.PessoasAreas))
                .ForMember(x => x.PodeEditar, y => y.MapFrom(z => z.PodeEditar()))
                .ForMember(x => x.PodeAtivar, y => y.MapFrom(z => z.PodeAtivar()))
                .ForMember(x => x.PodeInativar, y => y.MapFrom(z => z.PodeInativar()));
            CreateMap<ColaboradorHistorico, VisualizarColaboradorHistoricoViewModel>();
            CreateMap<ColaboradorAreaLotacaoRamal, VisualizarColaboradorAreaLotacaoRamalViewModel>();
            CreateMap<LotacaoColaboradorViewModel, PessoaArea>();
            CreateMap<PessoaArea, LotacaoColaboradorViewModel>();
            CreateMap<RamalColaboradorViewModel, ColaboradorAreaLotacaoRamal>();
            CreateMap<AfastamentoColaboradorViewModel, ColaboradorAfastamento>();
            CreateMap<Colaborador, AfastamentoColaboradorViewModel>();
            CreateMap<ColaboradorAfastamento, VisualizarColaboradorAfastamentoViewModel>();
            CreateMap<AcessoColaboradorViewModel, ColaboradorAcessoForaExpediente>()
                 .ForMember(x => x.DataInicio, y => y.MapFrom(z => z.DataHoraInicio))
                .ForMember(x => x.DataFinal, y => y.MapFrom(z => z.DataHoraFim));
        }
    }
}