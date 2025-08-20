using Application.ViewModel.Administracao.Area.Visualizar;

namespace Application.AutoMapper
{
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Administracao.Notificacao;
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Administracao;
    using ViewModel.Administracao.Area;
    using ViewModel.Administracao.Area.Manutencao;
    using ViewModel.Administracao.Notificacao;
    using ViewModel.Administracao.PessoaArea;
    using ViewModel.Administracao.Servico;
    using ViewModel.Administracao.Versao;
    public class AdministracaoMapper : Profile
    {
        public AdministracaoMapper()
        {
            DateTime data;

            CreateMap<Select2, SelectListItem>()
                .ForMember(x => x.Text, y => y.MapFrom(z => z.text))
                .ForMember(x => x.Value, y => y.MapFrom(z => z.id));
            CreateMap<SelectListItem, Select2>()
                .ForMember(x => x.text, y => y.MapFrom(z => z.Text))
                .ForMember(x => x.id, y => y.MapFrom(z => z.Value));

            CreateMap<AuditoriaViewModel, Auditoria>()
                .ForMember(x => x.Data, vm =>
                {
                    vm.Condition(y => DateTime.TryParse(y.DataInicial.Value.ToString(), out data));
                    vm.MapFrom(x => x.DataInicial);
                })
                .ForMember(x => x.NovoValor, vw => vw.MapFrom(y => y.Filtro));
            CreateMap<LogSistemaViewModel, LogSistema>();
            CreateMap<PesquisaVersaoViewModel, Versao>()
                .ForMember(x => x.DataCadastro, vm => vm.MapFrom(u => u.DataInicial))
                .ForMember(x => x.DataAtualizacao, vm => vm.MapFrom(u => u.DataFinal));
            CreateMap<VersaoViewModel, Versao>();
            CreateMap<Versao, VersaoViewModel>();
            CreateMap<Versao, VisualizarVersaoViewModel>()
                .ForMember(p => p.ArquivoID, o =>
                {
                    o.PreCondition(x => x.SumarioAnexo != null);
                    o.MapFrom(x => x.SumarioAnexo.ArquivoID);
                })
                .ForMember(p => p.UsuarioAtualizacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtualizacao != null);
                    o.MapFrom(x => x.UsuarioAtualizacao.PessoaFisica.Nome);
                }).ForMember(p => p.UsuarioCadastro, o =>
                {
                    o.PreCondition(x => x.UsuarioCadastro != null);
                    o.MapFrom(x => x.UsuarioCadastro.PessoaFisica.Nome);
                });
            CreateMap<PesquisaServicoViewModel, Servico>();
            CreateMap<ServicoViewModel, Servico>()
                .ForMember(p => p.AreasPermitidas, o =>
                {
                    o.Condition(x => x.AreasPermitidas != null);
                    o.MapFrom(x => (from y in x.AreasPermitidas select new Area { AreaID = y }).ToList());
                })
                .ForMember(p => p.UsuariosPermitidos, o =>
                {
                    o.Condition(x => x.UsuariosPermitidos != null);
                    o.MapFrom(x => (from y in x.UsuariosPermitidos select new Usuario { UsuarioID = y }).ToList());
                });

            CreateMap<Servico, VisualizarServicoViewModel>();
            CreateMap<Servico, ResultadoPesquisaServicoViewModel>();

            CreateMap<ServicoAprovador, VisualizarServicoAprovadorViewModel>();

            CreateMap<InserirServicoAprovadorViewModel, ServicoAprovador>();

            CreateMap<Servico, InserirServicoAprovadorViewModel>()
                .ForMember(p => p.AreaServico, o =>
            {
                o.PreCondition(x => x.Area != null);
                o.MapFrom(x => x.Area);
            }).ForMember(p => p.DescricaoServico, o =>
                {
                    o.PreCondition(x => x.Descricao != null);
                    o.MapFrom(x => x.Descricao);
                });

            CreateMap<Servico, ServicoViewModel>()
                .ForMember(x => x.AreasPermitidas, u => u.MapFrom(x => x.AreasPermitidas.Select(_ => _.AreaID).ToList()))
                .ForMember(x => x.UsuariosPermitidos, u => u.MapFrom(x => x.UsuariosPermitidos.Select(_ => _.UsuarioID).ToList()));
            CreateMap<PessoaAreaViewModel, PessoaArea>();
            CreateMap<PessoaArea, PessoaAreaViewModel>();
            CreateMap<ConsultaNotificacaoViewModel, Notificacao>();
            CreateMap<NotificacaoViewModel, Notificacao>();
            CreateMap<Notificacao, NotificacaoViewModel>();
            CreateMap<Notificacao, VisualizarNotificacaoViewModel>();
            CreateMap<Notificacao, VisualizarNotificacaoDetalhadaViewModel>();
            CreateMap<NotificacaoLida, NotificacaoLidaViewModel>();
            CreateMap<Area, AreaViewModel>();
            CreateMap<PainelControleWbs, PainelControleWbsViewModel>();
            CreateMap<Area, ResultadoConsultaAreaViewModel>()
                .ForMember(x => x.DescricaoAreaPai, y => y.MapFrom(z => z.AreaPai != null ? z.AreaPai.Descricao : string.Empty))
                .ForMember(x => x.NomeMunicipio, y => y.MapFrom(z => z.Municipio != null ? z.Municipio.Nome : string.Empty))
                .ForMember(x => x.RamaisAtivos, y => y.MapFrom(z => z.RamaisAtivos.Select(r => r.Ramal)))
                .ForMember(x => x.PodeCancelar, y => y.MapFrom(z => z.PodeCancelar()))
                .ForMember(x => x.PodeEditar, y => y.MapFrom(z => z.PodeEditar()));
            CreateMap<EditarOuInserirAreaViewModel, Area>()
                .ForMember(x => x.Email, y => y.MapFrom(z => z.Email.RemoveEspacoVazio()))
                .ForMember(x => x.Sigla, y => y.MapFrom(z => z.Sigla.RemoveEspacoVazio()));
            CreateMap<Area, EditarOuInserirAreaViewModel>()
                .ForMember(x => x.Email, y => y.MapFrom(z => z.Email.RemoveEspacoVazio()))
                .ForMember(x => x.Sigla, y => y.MapFrom(z => z.Sigla.RemoveEspacoVazio()))
                .ForMember(x => x.Ramais, y => y.MapFrom(z => z.RamaisAtivos));
            CreateMap<Cargo, CargoViewModel>();
            CreateMap<AreaRamal, AreaRamalViewModel>();
            CreateMap<AreaRamal, InserirAreaRamalViewModel>();
            CreateMap<InserirAreaRamalViewModel, AreaRamal>();
            CreateMap<PessoaArea, VisualizarPessoaAreaViewModel>();
            CreateMap<ConfiguracaoModulo, ConfiguracaoModuloViewModel>();

            CreateMap<AreaCargo, VisualizarAreaCargoViewModel>()
                .ForMember(p => p.Pai, o =>
                {
                    o.PreCondition(x => x.AreaCargoPai != null);
                    o.MapFrom(x => x.AreaCargoPai.Cargo.ToString());
                });
            CreateMap<Area, VisualizarAreaViewModel>();
            CreateMap<InserirAreaCargoViewModel, AreaCargo>();
            
        }
    }
}