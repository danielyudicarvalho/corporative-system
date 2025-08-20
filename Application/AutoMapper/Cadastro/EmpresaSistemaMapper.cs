namespace Application.AutoMapper.Cadastro
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.Linq;
    using ViewModel.Anuidade.Cobranca.Gerar;
    using ViewModel.Anuidade.Cobranca.Gerar.Individual;
    using ViewModel.Anuidade.Empresa.Visualizar;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.Cadastro.Componentes.Telefone;
    using ViewModel.Cadastro.EmpresaSistema;
    using ViewModel.Cadastro.EmpresaSistema.Visualizar;
    using ViewModel.Cadastro.EmpresaSistema.Visualizar.Home;

    public partial class CadastroMapper
    {
        public void MapearEmpresaSistema()
        {
            CreateMap<EmpresaSistema, VisualizarEmpresaSistemaHomeViewModel>();

            CreateMap<EmpresaSistema, EmpresaSistemaViewModel>()
                .ForMember(p => p.TelefoneViewModel, o =>
                {
                    o.Condition(x => x.TelefonesValidos.Any());
                    o.MapFrom(x => new TelefoneViewModel { Telefones = x.TelefonesValidos.ToList() });
                })
                .ForMember(p => p.EnderecoViewModel, o =>
                {
                    o.Condition(x => x.Enderecos != null && x.Enderecos.Any());
                    o.MapFrom(x => new EnderecoViewModel { Enderecos = x.Enderecos.ToList() });
                });
            CreateMap<EmpresaSistemaViewModel, EmpresaSistema>();
            CreateMap<EmpresaSistema, EmpresaSimplificadaViewModel>()
                .ForMember(x => x.Cnpj, vw => vw.MapFrom(y => y.CpfCnpj));
            CreateMap<PesquisaEmpresaSistemaViewModel, EmpresaSistema>()
                .ForMember(x => x.SituacaoEmpresaSistemaValorID, o =>
                {
                    o.Condition(p => p.SituacaoEmpresaSistemaValorID.HasValue);
                    o.MapFrom(x => x.SituacaoEmpresaSistemaValorID);
                })
                .ForMember(x => x.TipoEmpresaValorID, o =>
                {
                    o.Condition(p => p.TipoEmpresaValorID.HasValue);
                    o.MapFrom(x => x.TipoEmpresaValorID);
                });
            CreateMap<NovaEmpresaSistemaViewModel, EmpresaSistema>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(h => h.CpfCnpj.RemoveMascara()));
            CreateMap<ConsultaPublicaEmpresaSistemaViewModel, EmpresaSistema>();
            CreateMap<AnuidadeEmpresaParcela, VisualizarAnuidadeEmpresaParcelaViewModel>()
                .ForMember(x => x.ValorBoleto, y => y.MapFrom(z => z.Boleto != null ? z.Boleto.Valor : 0))
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ObtarValorDevido()));
            CreateMap<AnuidadeEmpresa, VisualizarAnuidadeEmpresaViewModel>()
                .ForMember(x => x.EstaNaDivida, y => y.MapFrom(z => z.DividasAtivaValidas.Any()))
                .ForMember(x => x.SituacaoPagamentoValorID, y => y.MapFrom(z => z.TotalParcelas == z.TotalParcelasPagas ? ESituacaoPagamento.Quite : ESituacaoPagamento.Aberto))
                .ForMember(x => x.EhRenegociacao, y => y.MapFrom(z => z.Titulo != null && z.Titulo.EhRenegociacao))
                .ForMember(x => x.Saldo, y => y.MapFrom(z => z.Titulo != null ? z.Titulo.Saldo : 0))
                .ForMember(x => x.SaldoGuias, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any());
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Sum(g => g.ObterSaldoDevido()));
                })
                  .ForMember(x => x.DividaAtivaID, y =>
                  {
                      y.PreCondition(z => z.DividasAtivaValidas.Any());
                      y.MapFrom(z => z.DividasAtivaValidas.Last().DividaAtivaID);
                  })
                .ForMember(x => x.EhDivida, y => y.MapFrom(z => z.Titulo != null && (!z.Titulo.Guias.Any() || !z.Titulo.GuiasAtivas.Any() || z.Titulo.GuiasAtivas.All(x => x.EstaVencidaSemPagamento() && !x.BoletoID.HasValue))))
                .ForMember(x => x.PodeImprimir, y => y.MapFrom(z => z.PodeImprimir()))
                .ForMember(x => x.PermiteGerarSegundaViaProporcionalInterrupcao, y => y.MapFrom(z => z.PermiteGerarSegundaViaProporcionalInterrupcao()))
                .ForMember(x => x.PermiteGerarBoletoPorGuias, y => y.MapFrom(z => z.PermiteGerarBoletoPorGuias()))
                .ForMember(x => x.PermitePrescrever, y => y.MapFrom(z => z.PermitePrescrever()))
                .ForMember(x => x.Parcelas, y => y.MapFrom(z => z.ParcelasAtivas));
            CreateMap<QuadroTecnico, VisualizarQuadroTecnicoViewModel>()
                .ForMember(x => x.CnpjEmpresaSistema, y => y.MapFrom(z => z.EmpresaSistema != null ? z.EmpresaSistema.CpfCnpj : string.Empty))
                .ForMember(x => x.NomeEmpresaSistema, y => y.MapFrom(z => z.EmpresaSistema != null ? z.EmpresaSistema.Nome : string.Empty))
                .ForMember(x => x.PontuacaoEmpresaSistema, y => y.MapFrom(z => z.EmpresaSistema != null ? z.EmpresaSistema.ObterPontuacao() : 0))
                .ForMember(x => x.ProfissionalSistemaEhSocioDeUmaEmpresaEireli, y => y.MapFrom(z => z.EmpresaSistema != null && z.EhSocioEireliOuComponenteConsorcio(z.EmpresaSistema)))
                .ForMember(x => x.CpfProfissionalSistema, y => y.MapFrom(z => z.ProfissionalSistema != null ? z.ProfissionalSistema.CpfCnpj : string.Empty))
                .ForMember(x => x.NomeProfissionalSistema, y => y.MapFrom(z => z.ProfissionalSistema != null ? z.ProfissionalSistema.Nome : string.Empty))
                .ForMember(x => x.DescricaoTituloProfissionalResponsavelTecnicoProcessoPessoaJuridica, y => y.MapFrom(z => z.ProfissionalSistema != null && z.ResponsavelTecnicoProcessoPessoaJuridica != null && z.ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional != null ? z.ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional.ObterDescricaoTitulo(z.ProfissionalSistema.TipoSexoID) : string.Empty));
            CreateMap<EmpresaSistemaMovimento, VisualizarEmpresaSistemaMovimentoViewModel>();
            CreateMap<EmpresaSistema, VisualizarEmpresaSistemaViewModel>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.CpfCnpj))
                .ForMember(x => x.NomeMatriz, y => y.MapFrom(z => z.Matriz != null ? z.Matriz.Nome : string.Empty))
                .ForMember(x => x.CpfCnpjMatriz, y => y.MapFrom(z => z.Matriz != null ? z.Matriz.CpfCnpj : string.Empty))
                .ForMember(x => x.CapitalSocialMatriz, y => y.MapFrom(z => z.Matriz != null ? z.Matriz.CapitalSocial ?? 0 : 0))
                .ForMember(x => x.GrupoNaturezaValorID, y => y.MapFrom(z => (EGrupoNaturezaJuridica?)(z.NaturezaJuridica != null ? z.NaturezaJuridica.GrupoNaturezaValorID : (int?)null)))
                .ForMember(x => x.NomeNaturezaJuridica, y => y.MapFrom(z => z.NaturezaJuridica != null ? z.NaturezaJuridica.Nome : string.Empty))
                .ForMember(x => x.ContasBancarias, y => y.MapFrom(z => z.ContasBancariasAtivas))
                .ForMember(x => x.Enderecos, y => y.MapFrom(z => z.EnderecosValidos))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => z.TelefonesValidos))
                .ForMember(x => x.ProfissionaisQuadroTecnicoAtivos, y => y.MapFrom(z => z.ProfissionaisQuadroTecnicoValidos))
                .ForMember(x => x.ProfissionaisQuadroTecnicoInativos, y => y.MapFrom(z => z.ProfissionaisQuadroTecnicoInativos))
                .ForMember(x => x.AnuidadesCrea, y => y.MapFrom(z => z.AnuidadesEmpresaValidas))
                .ForMember(x => x.AnuidadesEmDividaAtiva, y => y.MapFrom(z => z.AnuidadesComSiutacao(ESituacaoAnuidade.COBRANÇA_EM_DÍVIDA_ATIVA)))
                .ForMember(x => x.AnuidadesPrescritas, y => y.MapFrom(z => z.AnuidadesComSiutacao(ESituacaoAnuidade.PRESCRITA)))
                .ForMember(x => x.Solicitacoes, y => y.MapFrom(z => z.SolicitacoesComProtocolo))
                .ForMember(x => x.Componentes, y => y.MapFrom(z => z.ComponentesAtivos))
                .ForMember(x => x.ProcessosAtendimento, y => y.MapFrom(z => z.SolicitacoesComProcesso.Select(s => s.Processo)))
                .ForMember(x => x.Movimentos, y => y.MapFrom(z => z.EmpresaSistemaMovimentos))
                .ForMember(x => x.CobrancasAnuidade, y => y.MapFrom(z => z.AnuidadeCobrancasValidas))
                .ForMember(x => x.DividasAtiva, y => y.MapFrom(z => z.DividasAtivaValidas))
                .ForMember(x => x.Pontuacao, y => y.MapFrom(z => z.ObterPontuacao()));
            CreateMap<EmpresaSistema, ResultadoConsultaEmpresaViewModel>()
                .ForMember(x => x.Cnpj, vw => vw.MapFrom(y => y.CpfCnpj));
            CreateMap<EmpresaSistema, GerarCobrancaIndividualEmpresaViewModel>()
                .ForMember(x => x.Cnpj, vw => vw.MapFrom(y => y.CpfCnpj))
                .ForMember(t => t.AnuidadesEmAberto, vm => vm.MapFrom(x => x.AnuidadesEmpresaValidasParaGerarCobranca));
            CreateMap<FaixaPontuacaoEmpresaEspecial, VisualizarFaixaPontuacaoEmpresaEspecialViewModel>();
        }
    }
}