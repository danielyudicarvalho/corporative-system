namespace Application.AutoMapper.Cadastro
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using global::AutoMapper;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Anuidade.Cobranca.Gerar;
    using ViewModel.Anuidade.Cobranca.Gerar.Individual;
    using ViewModel.Anuidade.Profissional.Visualizar;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.Cadastro.Componentes.Telefone;
    using ViewModel.Cadastro.ProfissionalSistema;
    using ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico;
    using ViewModel.Cadastro.ProfissionalSistema.Confea;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Manutencao;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Visualizar;
    using ViewModel.Cadastro.ProfissionalSistema.Manutencao;
    using ViewModel.Cadastro.ProfissionalSistema.Visualizar;
    using ViewModel.Cadastro.ProfissionalSistema.Visualizar.Home;
    using ViewModel.Cadastro.RenovacaoTerco.OpcaoProfissionalRenovacaoTerco;
    using static System.DateTime;

    public partial class CadastroMapper
    {
        public void MapearProfissionalSistema()
        {
            CreateMap<ConsultaProfissionalSistemaViewModel, ProfissionalSistema>()
                .ForMember(x => x.DataRegistro, y => y.MapFrom(h => h.DataInicio))
                .ForMember(x => x.DataAtualizacao, y => y.MapFrom(h => h.DataFinal));
            CreateMap<ProfissionalTituloViewModel, ProfissionalTitulo>();
            CreateMap<NovoProfissionalSistemaViewModel, ProfissionalSistema>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(h => h.CpfCnpj.RemoveMascara()))
                .ForMember(x => x.Titulos, vw => vw.MapFrom(y => from titulo in y.Titulos select Mapper.Map<ProfissionalTitulo>(titulo)));
            CreateMap<ConsultaPublicaProfissionalSistemaViewModel, ProfissionalSistema>();
            CreateMap<ProfissionalSistemaViewModel, ProfissionalSistema>();
            CreateMap<ProfissionalSistema, ProfissionalSistemaViewModel>()
                .ForMember(t => t.PossuiRNP, vm => vm.MapFrom(x => x.PossuiRNP()))
                .ForMember(x => x.NomeMunicipioNaturalidade, o =>
                {
                    o.Condition(p => p.MunicipioNaturalidadeID.HasValue);
                    o.MapFrom(x => x.MunicipioNaturalidade.Nome);
                })
                .ForMember(x => x.NomeOrgaoEmissor, o =>
                {
                    o.Condition(p => p.OrgaoEmissorID.HasValue);
                    o.MapFrom(x => x.OrgaoEmissor.Nome);
                })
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
            CreateMap<ProfissionalTitulo, ProfissionalTituloVisualizacaoViewModel>();
            CreateMap<ProfissionalSistema, ProfissionalSimplificadoViewModel>()
                .ForMember(t => t.Cpf, vm => vm.MapFrom(x => x.CpfCnpj))
                .ForMember(p => p.TitulosValidos, o => o.MapFrom(x => x.TitulosValidos));
            CreateMap<ConsultaProfissionalSistemaViewModel, InativaProfissionalSistemaViewModel>()
                .ForMember(x => x.Profissionais, vm => vm.Ignore());
            CreateMap<ProfissionalSistema, NovoConselheiroViewModel>()
                .ForMember(t => t.ProfissionalSistemaID, vm => vm.MapFrom(x => x.PessoaID))
                .ForMember(p => p.Modalidades, o =>
                {
                    o.PreCondition(x => x.TitulosValidos.Any());
                    o.MapFrom(x => x.ObterModalidades().Select(m => new SelectListItem { Value = m.ValorID.ToString(), Text = m.Descricao }));
                });
            CreateMap<NovoConselheiroViewModel, ProfissionalSistemaConselheiro>();
            CreateMap<ProfissionalSistema, ProfissionalParaEmissaoDeReceitaViewModel>()
                .ForMember(x => x.QuantidadeUtilizada, y => y.MapFrom(z => z.ObterQuantidadeUtilizadaRA()))
                .ForMember(x => x.Saldo, y => y.MapFrom(z => z.ObterSaldoAtualRA()))
                .ForMember(x => x.Cpf, y => y.MapFrom(z => z.CpfCnpj))
                .ForMember(x => x.RGOrgaoExpeditor, y => y.MapFrom(z => (z.OrgaoEmissor != null ? z.OrgaoEmissor.Sigla : string.Empty)))
                .ForMember(x => x.RGOrgaoExpeditorUF, y => y.MapFrom(z => z.UFRG))
                .ForMember(x => x.Nacionalidade, y => y.MapFrom(z => !z.EhValido ? null : !z.PaisNacionalidadeID.HasValue ? "Brasil" : z.PaisNacionalidadeID.Descricao()))
                .ForMember(x => x.UFCrea, y => y.MapFrom(z => z.UFRegistroID))
                .ForMember(x => x.RNP, y => y.MapFrom(z => z.RegistroNacionalProfissional))
                .ForMember(x => x.TitulosValidos, y => y.MapFrom(z => z.TitulosValidos))
                .ForMember(x => x.EnderecosAtivos, y => y.MapFrom(z => z.EnderecosValidos))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => z.TelefonesValidos));
            CreateMap<ProfissionalTitulo, ProfissionalTituloParaEmissaoDeReceitaViewModel>()
                .ForMember(x => x.ProvisorioOuDefinitivo, y => y.MapFrom(z => z.EhProvisorio ? "Provisório" : "Definitivo"))
                .ForMember(x => x.DescricaoTitulo, y => y.MapFrom(z => z.TituloProfissional.TituloMasculino))
                .ForMember(x => x.CodigoConfea, y => y.MapFrom(z => z.TituloProfissional.Codigo))
                .ForMember(x => x.DataValidadeProvisorio, y => y.MapFrom(z => z.DataFim.DateToStr()))
                .ForMember(x => x.HabilitadoParaEmissaoReceituario, y => y.MapFrom(z => z.TituloProfissional.PodeEmitirRA));
            CreateMap<Endereco, ProfissionalEnderecoParaEmissaoDeReceitaViewModel>()
                .ForMember(x => x.Tipo, y => y.MapFrom(z => z.TipoEnderecoValorID.Descricao()))
                .ForMember(x => x.TipoEnderecoID, y => y.MapFrom(z => (int)z.TipoEnderecoValorID))
                .ForMember(x => x.Municipio, y => y.MapFrom(z => z.Municipio.Nome))
                .ForMember(x => x.MunicipioIBGE, y => y.MapFrom(z => z.Municipio.MunicipioIBGE));
            CreateMap<Telefone, ProfissionalTelefoneParaEmissaoDeReceitaViewModel>()
                .ForMember(x => x.Tipo, y => y.MapFrom(z => z.TipoTelefoneValorID.Descricao()))
                .ForMember(x => x.TipoTelefoneID, y => y.MapFrom(z => (int)z.TipoTelefoneValorID));
            CreateMap<AnuidadeProfissionalParcela, VisualizarAnuidadeProfissionalParcelaViewModel>()
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ObtarValorDevido()))
                .ForMember(x => x.ValorBoleto, y => y.MapFrom(z => z.ObterValorBoletoPorParcela()));
            CreateMap<AnuidadeProfissional, VisualizarAnuidadeProfissionalViewModel>()
                .ForMember(x => x.EstaNaDivida, y => y.MapFrom(z => z.DividasAtivaValidas.Any()))
                .ForMember(x => x.PodeObterAnuidadeDoConfea, y => y.MapFrom(z => z.PodeObterAnuidadeDoConfea()))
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

                .ForMember(x => x.EhDivida, y => y.MapFrom(z => z.Titulo != null && (!z.Titulo.Guias.Any() || !z.Titulo.GuiasAtivas.Any() || z.Titulo.GuiasAtivas.All(g => g.EstaVencidaSemPagamento() && !g.BoletoID.HasValue))))
                .ForMember(x => x.PodeImprimir, y => y.MapFrom(z => z.PodeImprimir()))
                .ForMember(x => x.PermiteGerarBoletoPorGuias, y => y.MapFrom(z => z.PermiteGerarBoletoPorGuias()))
                .ForMember(x => x.PermiteGerarSegundaViaProporcionalInterrupcao, y => y.MapFrom(z => z.PermiteGerarSegundaViaProporcionalInterrupcao()))
                .ForMember(x => x.PermitePrescrever, y => y.MapFrom(z => z.PermitePrescrever()))
                .ForMember(x => x.Parcelas, y => y.MapFrom(z => z.ParcelasValidas));
            CreateMap<ProfissionalTitulo, VisualizarProfissionalTituloViewModel>()
                .ForMember(x => x.InstituicaoCursoInstituicaoCampusInstituicaoRazaoSocial, y =>
                {
                    y.PreCondition(z => z.InstituicaoCurso != null);
                    y.MapFrom(z => z.InstituicaoCurso.InstituicaoCampus.Instituicao.RazaoSocial);
                })
                .ForMember(x => x.InstituicaoCursoInstituicaoCampusNome, y =>
                {
                    y.PreCondition(z => z.InstituicaoCurso != null);
                    y.MapFrom(z => z.InstituicaoCurso.InstituicaoCampus.Nome);
                })
                .ForMember(x => x.InstituicaoCursoNome, y =>
                {
                    y.PreCondition(z => z.InstituicaoCurso != null);
                    y.MapFrom(z => z.InstituicaoCurso.Curso.Nome);
                });
            CreateMap<SolicitacaoBaixaAnuidadeParcela, VisualizarSolicitacaoBaixaAnuidadeParcelaViewModel>();
            CreateMap<SolicitacaoBaixaAnuidade, VisualizarSolicitacaoBaixaAnuidadeViewModel>()
                .ForMember(x => x.Anos, y => y.MapFrom(z => z.Anos.Select(a => a.Ano)));
            CreateMap<ProfissionalSistema, VisualizarProfissionalSistemaViewModel>()
                .ForMember(v => v.AtualizacoesCadastraisAtivas, opt =>
                {
                    opt.PreCondition(x => x.AtualizacoesCadastraisComSituacao(ESituacaoAtualizacaoCadastral.ATIVO).Any());
                    opt.MapFrom(s => s.AtualizacoesCadastraisComSituacao(ESituacaoAtualizacaoCadastral.ATIVO).ToList());
                })
                .ForMember(x => x.PossuiRNP, y => y.MapFrom(z => z.PossuiRNP()))
                .ForMember(x => x.EUFRG, vw => vw.MapFrom(y => y.UFRG))
                .ForMember(x => x.UFNaturalidadeID, y => y.MapFrom(z => z.MunicipioNaturalidade != null ? (EUF)z.MunicipioNaturalidade.UnidadeFederativaID : (EUF?)null))
                .ForMember(x => x.NomeMunicipioNaturalidade, y => y.MapFrom(z => z.MunicipioNaturalidade != null ? z.MunicipioNaturalidade.Nome : string.Empty))
                .ForMember(x => x.UFEleitoralID, y => y.MapFrom(z => z.MunicipioEleitoral != null ? (EUF)z.MunicipioEleitoral.UnidadeFederativaID : (EUF?)null))
                .ForMember(x => x.NomeMunicipioEleitoral, y => y.MapFrom(z => z.MunicipioEleitoral != null ? z.MunicipioEleitoral.Nome : string.Empty))
                .ForMember(x => x.NomeOrgaoEmissor, y => y.MapFrom(z => z.OrgaoEmissor != null ? z.OrgaoEmissor.Nome : string.Empty))
                .ForMember(x => x.Enderecos, y => y.MapFrom(z => z.EnderecosValidos))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => z.TelefonesValidos))                
                .ForMember(x => x.CobrancasAnuidade, y => y.MapFrom(z => z.AnuidadeCobrancasValidas))
                .ForMember(x => x.EmpresasInativas, y => y.MapFrom(z => z.Empresas.Where(e => e.SituacaoValorID == ESituacao.INATIVO)))
                .ForMember(x => x.AnuidadesProfissionalRecebidas, y => y.MapFrom(z => z.AnuidadesProfissionalRecebidas.Where(e => e.SituacaoValorID == ESituacaoAnuidade.ATIVA)))
                .ForMember(x => x.AnuidadesProfissionalECrea, y => y.MapFrom(z => z.AnuidadesProfissionalValidas.Where(x => !new[] { ESituacaoEnvioRecebimento.Recebida, ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade }.Contains(x.SituacaoEnvioRecebimentoValorID))))
                .ForMember(x => x.AnuidadesEmDividaAtiva, y => y.MapFrom(z => z.AnuidadesComSituacao(ESituacaoAnuidade.COBRANÇA_EM_DÍVIDA_ATIVA)))
                .ForMember(x => x.AnuidadesPrescritas, y => y.MapFrom(z => z.AnuidadesComSituacao(ESituacaoAnuidade.PRESCRITA)))
                .ForMember(x => x.Solicitacoes, y => y.MapFrom(z => z.SolicitacoesComProtocolo))
                .ForMember(x => x.ProcessosAtendimento, y => y.MapFrom(z => z.SolicitacoesComProcesso.Select(s => s.Processo)))
                .ForMember(x => x.DividasAtiva, y => y.MapFrom(z => z.DividasAtivaValidas))
                .ForMember(x => x.OpcoesAtivasRenovacaoTerco, y => y.MapFrom(z => z.OpcoesRenovacaoTercoComSituacao(ESituacaoOpcaoRenovacaoTerco.ATIVO)))
                .ForMember(x => x.OpcoesAtivasLocalVotacao, y => y.MapFrom(z => z.OpcoesLocalVotacaoComSituacao(ESituacaoOpcaoLocalVotacao.ATIVO)));
            CreateMap<ProfissionalSistema, ResultadoConsultaProfissionalViewModel>();
            CreateMap<ProfissionalSistema, GerarCobrancaIndividualProfissionalViewModel>()
                .ForMember(t => t.AnuidadesEmAberto, vm => vm.MapFrom(x => x.AnuidadesProfissionalValidasParaGerarCobranca));
            CreateMap<ProfissionalSistemaSituacaoConfea, ProfissionalSistemaSituacaoConfeaViewModel>();
            CreateMap<ProfissionalSistemaSituacaoConfeaViewModel, ProfissionalSistemaSituacaoConfea>();
            CreateMap<ProfissionalSistemaSituacaoConfeaLogTransmissao, SituacaoConfeaLogTransmissaoViewModel>();
            CreateMap<SituacaoConfeaLogTransmissaoViewModel, ProfissionalSistemaSituacaoConfeaLogTransmissao>();
            CreateMap<ProfissionalSistema, ProfissionalTransmissaoConfeaViewModel>()
                .ForMember(t => t.SituacaoProfissionalConfeaID, vm => vm.MapFrom(x => x.ObterSituacaoConfeaBaseadaNaSituacaoEcrea()))
                .ForMember(t => t.Cpf, vm => vm.MapFrom(x => x.CpfCnpj))
                .ForMember(p => p.DataUltimoMovimentoProfissional, o =>
                {
                    o.PreCondition(x => x.Movimentos.Any());
                    o.MapFrom(x => x.Movimentos.Last().DataCadastro);
                });
            CreateMap<ProfissionalSistema, NovaAnotacaoCursoProfissionalSistemaViewModel>()
                .ForMember(x => x.ProfissionalSistemaID, y => y.MapFrom(z => z.PessoaID))
                .ForMember(x => x.NomeProfissional, y => y.MapFrom(z => z.Nome));
            CreateMap<NovaAnotacaoCursoProfissionalSistemaViewModel, ProfissionalSistemaAnotacaoCurso>();
            CreateMap<ProfissionalSistemaAnotacaoCurso, VisualizarProfissionalSistemaAnotacaoCursoViewModel>();
            CreateMap<ProfissionalSistema, ProfissionalSistemaVistoTransmissaoConfeaViewModel>()
                .ForMember(x => x.ProfissionalSistemaID, y => y.MapFrom(z => z.PessoaID))
                .ForMember(x => x.DataVisto, y => y.MapFrom(z => z.DataRegistro ?? MinValue))
                .ForMember(x => x.Endereco, y =>
                {
                    y.PreCondition(z => z.PossuiEnderecoCorrespondenciaAtivo());
                    y.MapFrom(z => z.ObterEnderecoCorrespondencia());
                })
                .ForMember(x => x.Telefone, y =>
                {
                    y.PreCondition(z => z.TelefonesValidos.Any());
                    y.MapFrom(z => z.TelefonesValidos.FirstOrDefault(t => t.TipoTelefoneValorID == ETipoTelefone.CELULAR) ?? z.TelefonesValidos.First());
                });
            CreateMap<ProfissionalTituloRenovacaoTerco, VisualizarProfissionalTituloRenovacaoTercoViewModel>()
                .ForMember(x => x.TituloProfissional, y =>
                {
                    y.PreCondition(z => z.ProfissionalSistema != null && z.TituloProfissional != null);
                    y.MapFrom(z => z.TituloProfissional.ObterDescricaoTitulo(z.ProfissionalSistema.TipoSexoID));
                })
                .ForMember(x => x.Calendarios, y => y.MapFrom(z => z.Calendarios.Where(op => op.SituacaoValorID == ESituacaoCalendarioRenovacaoTerco.ATIVO)))
                .ForMember(x => x.Opcoes, y => y.MapFrom(z => z.Opcoes.Where(op => op.SituacaoValorID == ESituacaoOpcaoRenovacaoTerco.ATIVO)));
            CreateMap<ProfissionalSistemaConselheiro, ResultadoConsultaConselheiroViewModel>()
                .ForMember(x => x.CpfProfissional, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Cpf);
                })
                .ForMember(x => x.NomeProfissional, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Nome);
                })
                .ForMember(x => x.CpfProfissionalSuplente, y =>
                {
                    y.PreCondition(z => z.Suplentes.Any(s => s.SituacaoValorID != ESituacaoProfissionalSistemaConselheiro.CANCELADO && s.Profissional != null));
                    y.MapFrom(z => z.Suplentes.Last(s => s.SituacaoValorID != ESituacaoProfissionalSistemaConselheiro.CANCELADO && s.Profissional != null).Profissional.CpfCnpj);
                })
                .ForMember(x => x.NomeProfissionalSuplente, y =>
                {
                    y.PreCondition(z => z.Suplentes.Any(s => s.SituacaoValorID != ESituacaoProfissionalSistemaConselheiro.CANCELADO && s.Profissional != null));
                    y.MapFrom(z => z.Suplentes.Last(s => s.SituacaoValorID != ESituacaoProfissionalSistemaConselheiro.CANCELADO && s.Profissional != null).Profissional.Nome);
                })
                .ForMember(x => x.DataInicioMandato, y =>
                {
                    y.PreCondition(z => z.CalendarioRenovacaoTerco != null);
                    y.MapFrom(z => z.CalendarioRenovacaoTerco.DataInicioMandato);
                })
                .ForMember(x => x.DataFinalMandato, y =>
                {
                    y.PreCondition(z => z.CalendarioRenovacaoTerco != null);
                    y.MapFrom(z => z.CalendarioRenovacaoTerco.DataFimMandato);
                });
            CreateMap<ProfissionalSistemaConselheiro, VisualizarConselheiroViewModel>()
                .ForMember(x => x.CpfConselheiro, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Cpf);
                })
                .ForMember(x => x.NomeConselheiro, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Nome);
                })
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(z => z.Profissional?.Colaboradores.LastOrDefault()?.EnquadramentoFuncional != null);
                    y.MapFrom(z => z.Profissional.Colaboradores.Last().EnquadramentoFuncional.Cargo);
                })
                .ForMember(x => x.DataInicioMandatoCalendarioRenovacaoTerco, y =>
                {
                    y.PreCondition(z => z.CalendarioRenovacaoTerco != null);
                    y.MapFrom(z => z.CalendarioRenovacaoTerco.DataInicioMandato);
                })
                .ForMember(x => x.DataFinalMandatoCalendarioRenovacaoTerco, y =>
                {
                    y.PreCondition(z => z.CalendarioRenovacaoTerco != null);
                    y.MapFrom(z => z.CalendarioRenovacaoTerco.DataFimMandato);
                })
                .ForMember(x => x.PodeSerCancelado, y => y.MapFrom(z => z.PodeSerCancelado()))
                .ForMember(x => x.PodeEncerrarOuLicenciarOuRenunciar, y => y.MapFrom(z => z.PodeLicenciar() || z.PodeEncerrarOuRenunciar()))
                .ForMember(x => x.PodeCadastrarSuplente, y => y.MapFrom(z => z.PodeCadastrarSuplente()))
                .ForMember(x => x.PodeProrrogarOuRetornarLicenciamento, y => y.MapFrom(z => z.PodeProrrogarOuRetornarLicenciamento()));
            CreateMap<ProfissionalSistemaConselheiro, VisualizarConselheiroSuplenteOuEfetivoViewModel>()
                .ForMember(x => x.CpfConselheiro, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Cpf);
                })
                .ForMember(x => x.NomeConselheiro, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Nome);
                })
                .ForMember(x => x.PodeSerCancelado, y => y.MapFrom(z => z.PodeSerCancelado()))

                .ForMember(x => x.PodeEncerrarOuLicenciarOuRenunciar, y => y.MapFrom(z => z.PodeLicenciar() || z.PodeEncerrarOuRenunciar()))
                .ForMember(x => x.PodeProrrogarOuRetornarLicenciamento, y => y.MapFrom(z => z.PodeProrrogarOuRetornarLicenciamento()));


            CreateMap<ProfissionalSistemaConselheiro, EncerrarLicenciarRenunciarMandatoConselheiroViewModel>()
                .ForMember(x => x.CpfConselheiro, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Cpf);
                })
                .ForMember(x => x.NomeConselheiro, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Nome);
                })
                .ForMember(x => x.DataInicioMandatoCalendario, y =>
                {
                    y.PreCondition(z => z.CalendarioRenovacaoTerco != null);
                    y.MapFrom(z => z.CalendarioRenovacaoTerco.DataInicioMandato);
                })
                .ForMember(x => x.DataFinalMandatoCalendario, y =>
                {
                    y.PreCondition(z => z.CalendarioRenovacaoTerco != null);
                    y.MapFrom(z => z.CalendarioRenovacaoTerco.DataFimMandato);
                })
                .ForMember(x => x.DataInicioLicenciamentoValido, y =>
                {
                    y.PreCondition(z => z.LicenciamentoValido != null);
                    y.MapFrom(z => z.LicenciamentoValido.DataInicio);
                })
                .ForMember(x => x.DataFinalLicenciamentoValido, y =>
                {
                    y.PreCondition(z => z.LicenciamentoValido != null);
                    y.MapFrom(z => z.LicenciamentoValido.DataFinal);
                })
                .ForMember(x => x.DeveInformarMotivoParaEncerrar, y => y.MapFrom(t => t.PeriodoDoMandatoEstaValido()))
                .ForMember(x => x.SituacaoValorID, y => y.Ignore())
                .ForMember(x => x.MotivoID, y => y.Ignore())
                .ForMember(x => x.Justificativa, y => y.Ignore());
            CreateMap<ProfissionalTitulo, ResultadoConsultaTituloProfissionalSistemaViewModel>()
                .ForMember(x => x.DescricaoTitulo, y =>
                {
                    y.PreCondition(z => z.TituloProfissional != null && z.Profissional != null);
                    y.MapFrom(z => z.TituloProfissional.ObterDescricaoTitulo(z.Profissional.TipoSexoID));
                })
                .ForMember(x => x.ModalidadeCursoValorID, y =>
                {
                    y.PreCondition(z => z.TituloProfissional != null);
                    y.MapFrom(z => z.TituloProfissional.ModalidadeCursoValorID);
                });
            CreateMap<ProfissionalSistema, ResultadoConsultaProfissionalSistemaViewModel>()
                .ForMember(x => x.EhProvisorioValido, y => y.MapFrom(z => z.EhProvisorio && z.TitulosValidos.Any()))
                .ForMember(x => x.PodeGerarUsuario, y => y.MapFrom(z => z.PodeGerarUsuario()))
                .ForMember(x => x.PodeAtivarPelaManutencao, y => y.MapFrom(z => z.PodeAtivarPelaManutencao()))
                .ForMember(x => x.Titulos, y => y.MapFrom(z => z.TitulosAtivos))
                .ForMember(x => x.Municipios, y =>
                {
                    y.PreCondition(z => z.EnderecosValidos.Any());
                    y.MapFrom(z => z.EnderecosValidos.GroupBy(m => m.MunicipioID).Select(e => $"{e.First().Municipio.Nome}/{e.First().Municipio.UnidadeFederativa.UF}"));
                });
            CreateMap<OpcaoProfissionalRenovacaoTerco, VisualizarOpcaoProfissionalRenovacaoTercoRealizadaViewModel>();
            CreateMap<ProfissionalSistema, ResultadoConsultaProfissionalSistemaAnalistaTecnicoViewModel>()
                .ForMember(x => x.NumeroRegistroFormatado, y => y.MapFrom(z => z.NumeroRegistroFormatado()))
                .ForMember(x => x.CpfNome, y => y.MapFrom(z => z.ProfissionalDescricao()))
                .ForMember(x => x.TitulosAtivos, y =>
                {
                    y.PreCondition(z => z.TitulosAtivos.Any());
                    y.MapFrom(z => z.TitulosAtivos.Select(x => x.DescricaoTitulo));
                });
            CreateMap<ProfissionalSistema, VisualizarAutorizacaoAnalistaTecnicoViewModel>()
                .ForMember(x => x.NumeroRegistroFormatado, y => y.MapFrom(z => z.NumeroRegistroFormatado()))
                .ForMember(x => x.CpfNome, y => y.MapFrom(z => z.ProfissionalDescricao()))
                .ForMember(x => x.TitulosAtivos, y =>
                {
                    y.PreCondition(z => z.TitulosAtivos.Any());
                    y.MapFrom(z => z.TitulosAtivos.Select(x => x.DescricaoTitulo));
                });

            CreateMap<ProfissionalSistema, VisualizarProfissionalSistemaHomeViewModel>();
        }
    }
}