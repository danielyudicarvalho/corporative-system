namespace Application.AutoMapper.Reuniao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using System.Linq;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Reuniao.Convocacao;
    using ViewModel.Reuniao.Convocacao.Convocado;
    using ViewModel.Reuniao.Convocacao.Convocado.Manutencao;

    public partial class ReuniaoMapper
    {
        public void ReuniaoConvocacaoMapper()
        {
            CreateMap<ReuniaoPauta, GerarOuAlterarConvocacaoViewModel>()
                .ForMember(x => x.AreaID, y =>
                {
                    y.PreCondition(z => z.Agenda != null);
                    y.MapFrom(z => z.Agenda.AreaID);
                })
                .ForMember(x => x.Area, y =>
                {
                    y.PreCondition(z => z.Agenda != null);
                    y.MapFrom(z => z.Agenda.Area);
                });
            CreateMap<ReuniaoConvocado, AdicionarConvocadoConselheiroViewModel>()
                .ForMember(x => x.ConselheiroSelecionado, y => y.MapFrom(z => z.CargoID == (int)ECargo.CONSELHEIRO))
                .ForMember(x => x.ConselheiroSuplenteSelecionado, y => y.MapFrom(z => z.CargoID == (int)ECargo.CONSELHEIRO_SUPLENTE))
                .ForMember(x => x.ProfissionalSistemaConselheiroID, y =>
                {
                    y.PreCondition(z => z.CargoID == (int)ECargo.CONSELHEIRO);
                    y.MapFrom(z => (z.PessoaFisica as ProfissionalSistema).ObterUltimoConselheiro().ProfissionalSistemaConselheiroID);
                })
                .ForMember(x => x.ProfissionalSistemaConselheiroSuplenteID, y =>
                {
                    y.PreCondition(z => z.CargoID == (int)ECargo.CONSELHEIRO_SUPLENTE);
                    y.MapFrom(z => (z.PessoaFisica as ProfissionalSistema).ObterUltimoConselheiro().ProfissionalSistemaConselheiroID);
                });
            CreateMap<ReuniaoConvocado, AdicionarConvocadoIntegranteViewModel>()
                .ForMember(x => x.Selecionado, y => y.MapFrom(z => true))
                .ForMember(x => x.PessoaID, y => y.MapFrom(z => z.PessoaFisicaID))
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(z => z.Cargo != null);
                    y.MapFrom(z => z.Cargo.ObterNomeCargoDeAcordoComSexo(z.Usuario.PessoaFisica.TipoSexoID));
                });
            CreateMap<ReuniaoConvocado, AdicionarConvocadoViewModel>();
            CreateMap<ReuniaoConvocacao, GerarOuAlterarConvocacaoViewModel>()
                .ForMember(x => x.Agenda, y =>
                {
                    y.PreCondition(z => z.Pauta?.Agenda != null);
                    y.MapFrom(z => z.Pauta.Agenda);
                })
                .ForMember(x => x.AreaID, y =>
                {
                    y.PreCondition(z => z.Pauta?.Agenda != null);
                    y.MapFrom(z => z.Pauta.Agenda.AreaID);
                })
                .ForMember(x => x.Area, y =>
                {
                    y.PreCondition(z => z.Pauta?.Agenda != null);
                    y.MapFrom(z => z.Pauta.Agenda.Area);
                })
                .ForMember(x => x.Conselheiros, y =>
                {
                    y.PreCondition(z => new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada }.Contains(z.Pauta?.Agenda?.FinalidadeValorID ?? 0));
                    y.MapFrom(z => z.ConvocadosAtivos.Where(c => c.CargoID.HasValue));
                })
                .ForMember(x => x.Integrantes, y =>
                {
                    y.PreCondition(z => new[] { EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Diretoria }.Contains(z.Pauta?.Agenda?.FinalidadeValorID ?? 0));
                    y.MapFrom(z => z.ConvocadosAtivos.Where(c => c.CargoID.HasValue));
                })
                .ForMember(x => x.ConvocadosAdicionados, y => y.MapFrom(z => z.ConvocadosAtivos.Where(c => !c.CargoID.HasValue)));
            CreateMap<AdicionarConvocadoViewModel, ReuniaoConvocado>();
            CreateMap<ProfissionalSistemaConselheiro, AdicionarConvocadoConselheiroViewModel>()
                .ForMember(x => x.NomeConselheiro, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Nome);
                })
                .ForMember(x => x.ConselheiroProfissionalSistemaID, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.ProfissionalSistemaID);
                })
                .ForMember(x => x.NomeConselheiroSuplente, y =>
                {
                    y.PreCondition(z => z.SuplentesAtivos.Any() && z.SuplentesAtivos.Last().Profissional != null);
                    y.MapFrom(z => z.SuplentesAtivos.Last().Profissional.Nome);
                })
                .ForMember(x => x.SituacaoSuplenteValorID, y =>
                {
                    y.PreCondition(z => z.SuplentesAtivos.Any() && z.SuplentesAtivos.Last().Profissional != null);
                    y.MapFrom(z => z.SuplentesAtivos.Last().SituacaoValorID);
                })
                .ForMember(x => x.ConselheiroSuplenteProfissionalSistemaID, y =>
                {
                    y.PreCondition(z => z.SuplentesAtivos.Any());
                    y.MapFrom(z => z.SuplentesAtivos.Last().ProfissionalSistemaID);
                })
                .ForMember(x => x.ProfissionalSistemaConselheiroSuplenteID, y =>
                {
                    y.PreCondition(z => z.SuplentesAtivos.Any());
                    y.MapFrom(z => z.SuplentesAtivos.Last().ProfissionalSistemaConselheiroID);
                });
            CreateMap<ReuniaoConvocacao, VisualizarReuniaoConvocacaoViewModel>()
                .ForMember(x => x.PodeEnviar, y => y.MapFrom(z => z.PodeEnviar()))
                .ForMember(x => x.PodeAlterar, y => y.MapFrom(z => z.PodeAlterar()));
            CreateMap<ReuniaoConvocadoHistorico, VisualizarReuniaoConvocadoHistoricoViewModel>()
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.PreCondition(z => z.SumarioAnexo != null);
                    y.MapFrom(z => z.SumarioAnexo.ArquivoID);
                });
            CreateMap<ReuniaoConvocado, VisualizarReuniaoConvocadoViewModel>()
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                 {
                     y.PreCondition(z => z.SumarioAnexo != null);
                     y.MapFrom(z => z.SumarioAnexo.ArquivoID);
                 })
                .ForMember(x => x.NomeConvocadoEfetivo, y =>
                {
                    y.PreCondition(z => z.ConvocadoEfetivo != null);
                    y.MapFrom(z => z.ConvocadoEfetivo.Nome);
                })
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(z => z.Cargo != null);
                    y.MapFrom(z => z.Cargo.ObterNomeCargoDeAcordoComSexo(z.Usuario.PessoaFisica.TipoSexoID));
                })
                .ForMember(x => x.PodeReenviarConvocacao, y => y.MapFrom(z => z.PodeReenviarConvocacao()))
                .ForMember(x => x.PodeSerCancelado, y => y.MapFrom(z => z.PodeSerCancelado()))
                .ForMember(x => x.PodeSolicitarConvocacaoDoSuplente, y => y.MapFrom(z => z.PodeSolicitarConvocacaoDoSuplente()));
            CreateMap<ReuniaoConvocado, ResultadoConsultaConvocacoesConvocadoReuniaoViewModel>()
                .ForMember(x => x.Texto, y => y.MapFrom(z => z.Convocacao.Texto))
                .ForMember(x => x.DataEnvioConvocacao, y => y.MapFrom(z => z.Convocacao.DataEnvio))
                .ForMember(x => x.Agenda, y =>
                {
                    y.PreCondition(z => z.Convocacao?.Pauta?.Agenda != null);
                    y.MapFrom(z => z.Convocacao.Pauta.Agenda);
                })
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(z => z.Cargo != null);
                    y.MapFrom(z => z.Cargo.ObterNomeCargoDeAcordoComSexo(z.Usuario.PessoaFisica.TipoSexoID));
                });
            CreateMap<ReuniaoConvocado, PessoaFisicaViewModel>();
            CreateMap<ReuniaoConvocado, VisualizarConvocacaoConvocadoReuniaoViewModel>()
                .ForMember(x => x.DataConfirmacao, y => y.MapFrom(z => z.ObterUltimaDataConfirmacao()))
                .ForMember(x => x.ReuniaoPautaID, y => y.MapFrom(z => z.Convocacao.ReuniaoPautaID))
                .ForMember(x => x.Texto, y => y.MapFrom(z => z.Convocacao.Texto))
                .ForMember(x => x.DataEnvioConvocacao, y => y.MapFrom(z => z.Convocacao.DataEnvio))
                .ForMember(x => x.Agenda, y =>
                {
                    y.PreCondition(z => z.Convocacao?.Pauta?.Agenda != null);
                    y.MapFrom(z => z.Convocacao.Pauta.Agenda);
                })
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(z => z.Cargo != null);
                    y.MapFrom(z => z.Cargo.ObterNomeCargoDeAcordoComSexo(z.Usuario.PessoaFisica.TipoSexoID));
                });
            CreateMap<ReuniaoConvocado, ReenviarConvocacaoConvocadoViewModel>()
                .ForMember(x => x.Texto, y => y.MapFrom(z => z.Convocacao.Texto))
                .ForMember(x => x.EmailUsuario, y =>
                 {
                     y.PreCondition(z => z.PessoaFisica != null && z.PessoaFisica.Usuarios.Any());
                     y.MapFrom(z => z.PessoaFisica.Usuarios.First().Email);
                 });
            CreateMap<PessoaArea, AdicionarConvocadoIntegranteViewModel>()
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.PessoaNome))
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(z => z.Cargo != null);
                    y.MapFrom(z => z.Cargo.ObterNomeCargoDeAcordoComSexo(z.Pessoa.TipoSexoID));
                });
            CreateMap<ProfissionalSistema, AdicionarConvocadoIntegranteViewModel>()
                .ForMember(x => x.PessoaAreaID, y =>
                {
                    y.PreCondition(z => z.PessoasAreasValidas.Any(pa => new[] { (int)ECargo.PRESIDENTE, (int)ECargo._1º_VICE___PRESIDENTE, (int)ECargo._2º_VICE___PRESIDENTE }.Contains((int)pa.CargoID)));
                    y.MapFrom(z => z.PessoasAreasValidas.First(pa => new[] { (int)ECargo.PRESIDENTE, (int)ECargo._1º_VICE___PRESIDENTE, (int)ECargo._2º_VICE___PRESIDENTE }.Contains((int)pa.CargoID)).PessoaAreaID);
                })
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(z => z.PessoasAreasValidas.Any(pa => new[] { (int)ECargo.PRESIDENTE, (int)ECargo._1º_VICE___PRESIDENTE, (int)ECargo._2º_VICE___PRESIDENTE }.Contains((int)pa.CargoID)));
                    y.MapFrom(z => z.PessoasAreasValidas.First(pa => new[] { (int)ECargo.PRESIDENTE, (int)ECargo._1º_VICE___PRESIDENTE, (int)ECargo._2º_VICE___PRESIDENTE }.Contains((int)pa.CargoID)).Cargo.ObterNomeCargoDeAcordoComSexo(z.PessoasAreasValidas.First(pa => new[] { (int)ECargo.PRESIDENTE, (int)ECargo._1º_VICE___PRESIDENTE, (int)ECargo._2º_VICE___PRESIDENTE }.Contains((int)pa.CargoID)).Pessoa.TipoSexoID));
                });
            CreateMap<ReuniaoConvocacao, AdicionarConvocadoConvocacaoGeradaViewModel>()
                .ForMember(x => x.AreaID, y =>
                {
                    y.PreCondition(z => z.Pauta?.Agenda != null);
                    y.MapFrom(z => z.Pauta.Agenda.AreaID);
                })
                .ForMember(x => x.FinalidadeValorID, y =>
                {
                    y.PreCondition(z => z.Pauta?.Agenda != null);
                    y.MapFrom(z => z.Pauta.Agenda.FinalidadeValorID);
                });
        }
    }
}