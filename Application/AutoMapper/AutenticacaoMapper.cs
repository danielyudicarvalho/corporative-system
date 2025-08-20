namespace Application.AutoMapper
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Autenticacao.GrupoAcesso;
    using ViewModel.Autenticacao.Metodo;
    using ViewModel.Autenticacao.Modulo;
    using ViewModel.Autenticacao.Perfil;
    using ViewModel.Autenticacao.Usuario;

    public class AutenticacaoMapper : Profile
    {
        public AutenticacaoMapper()
        {
            CreateMap<Usuario, UsuarioLogado>()
                .ForMember(x => x.Nome, vw => vw.MapFrom(y => y.PessoaFisica.Nome))
                .ForMember(x => x.CPF, vw => vw.MapFrom(y => y.PessoaFisica.CpfCnpj))
                .ForMember(x => x.GrupoAcessos, vw => vw.MapFrom(y => y.UsuarioGrupoAcessoPerfils.Where(x => x.SituacaoID == ESituacao.ATIVO).Select(x => x.GrupoAcessoPerfil)))
                .ForMember(x => x.UltimoHistoricoLogin, y =>
                {
                    y.PreCondition(z => z.HistoricosLogins.Count > 1);
                    y.MapFrom(z => z.HistoricosLogins.OrderBy(h => h.DataLogin).ToList()[z.HistoricosLogins.Count - 1]);
                });
            CreateMap<Usuario, VisualizarUsuarioViewModel>()
                .ForMember(x => x.Cpf, vw => vw.MapFrom(y => y.PessoaFisica.CpfCnpj))
                .ForMember(x => x.EmailValido, y => y.MapFrom(z => z.EmailValido ? EBoleano.SIM : EBoleano.NÃO))
                .ForMember(x => x.ConfiguracoesNotificacao, y => y.MapFrom(z => z.ConfiguracoesNotificacaoAtivas));
            CreateMap<UsuarioSenhaViewModel, Usuario>();
            CreateMap<PesquisaUsuarioViewModel, PessoaFisica>();
            CreateMap<PesquisaUsuarioViewModel, Usuario>()
                .ForMember(x => x.PessoaFisica, o => o.MapFrom(x => Mapper.Map<PessoaFisica>(x)))
                .ForMember(x => x.SituacaoUsuarioID, o => o.MapFrom(x => x.SituacaoID));
            CreateMap<UsuarioViewModel, PessoaFisica>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(h => h.Cpf));
            CreateMap<UsuarioViewModel, Usuario>()
                .ForMember(x => x.PessoaFisica, o => o.MapFrom(vw => Mapper.Map<PessoaFisica>(vw)));
            CreateMap<PessoaFisica, UsuarioViewModel>()
                .ForMember(x => x.Cpf, y => y.MapFrom(h => h.CpfCnpj))
                .ForMember(x => x.Nome, y => y.MapFrom(h => h.Nome));
            CreateMap<PessoaFisica, UsuarioViewModel>()
                .ForMember(x => x.Cpf, vw => vw.MapFrom(y => y.CpfCnpj))
                .ForMember(x => x.Nome, y => y.MapFrom(h => h.Nome));
            CreateMap<Usuario, UsuarioViewModel>()
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.PessoaFisica.Nome))
                .ForMember(x => x.Cpf, y => y.MapFrom(z => z.PessoaFisica.CpfCnpj))
                .ForMember(x => x.DataNascimento, y => y.MapFrom(z => z.PessoaFisica.DataNascimento));
            CreateMap<MetodoViewModel, Metodo>();
            CreateMap<Metodo, MetodoViewModel>();
            CreateMap<PesquisaMetodoViewModel, Metodo>();
            CreateMap<PerfilViewModel, Perfil>();
            CreateMap<Perfil, PerfilViewModel>();
            CreateMap<PesquisarPerfilViewModel, Perfil>();
            CreateMap<ModuloViewModel, Modulo>();
            CreateMap<Modulo, ModuloViewModel>();
            CreateMap<PesquisaModuloViewModel, Modulo>();
            CreateMap<PesquisarGrupoAcessoViewModel, GrupoAcesso>();
            CreateMap<GrupoAcessoAssociarPerfilViewModel, GrupoAcesso>();
            CreateMap<GrupoAcesso, GrupoAcessoAssociarPerfilViewModel>()
                .ForMember(x => x.GrupoAcesso, vw => vw.MapFrom(u => u))
                .ForMember(x => x.PerfisPermitidos, vw => vw.MapFrom(y => y.GrupoAcessoPerfils.Where(u => u.SituacaoValorID == ESituacao.ATIVO).Select(x => x.PerfilID).ToList()));
            CreateMap<UsuarioWbs, UsuarioWbsViewModel>();
            CreateMap<UsuarioWbsViewModel, UsuarioWbs>();
            CreateMap<UsuarioGrupoAcessoPerfil, VisualizarUsuarioGrupoAcessoPerfilViewModel>()
                .ForMember(x => x.CpfUsuario, y => y.MapFrom(z => z.Usuario != null && z.Usuario.PessoaFisica != null ? z.Usuario.PessoaFisica.Cpf : string.Empty))
                .ForMember(x => x.NomeUsuario, y => y.MapFrom(z => z.Usuario != null && z.Usuario.PessoaFisica != null ? z.Usuario.PessoaFisica.Nome : string.Empty))
                .ForMember(x => x.SituacaoUsuarioID, y => y.MapFrom(z => z.Usuario != null ? z.Usuario.SituacaoUsuarioID : 0));
            CreateMap<Perfil, AssociarPerfilMetodoViewModel>()
                .ForMember(x => x.MetodosAtivosJaAssociados, y => y.MapFrom(z => z.MetodosAtivos))
                .ForMember(x => x.ModulosAcessoRapidoJaAssociados, y => y.MapFrom(z => z.ModulosAcessoRapido))
                .ForMember(x => x.MetodosAtivos, y => y.MapFrom(z => new List<Metodo>()));
            CreateMap<PerfilMetodoPermitidoViewModel, PerfilMetodo>();
            CreateMap<PerfilMetodo, PerfilMetodoPermitidoViewModel>();
            CreateMap<AtribuirAliasMetodoViewModel, Metodo>();
            CreateMap<UsuarioConfiguracaoNotificacao, VisualizarUsuarioConfiguracaoNotificacaoViewModel>();
            CreateMap<InserirUsuarioConfiguracaoNotificacaoViewModel, UsuarioConfiguracaoNotificacao>();
            CreateMap<AdicionarUsuarioHistoricoLoginViewModel, UsuarioHistoricoLogin>();

            CreateMap<Perfil, ResultadoConsultaPerfilViewModel>();
        }
    }
}