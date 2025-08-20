namespace Wcf.Automapper
{
    using Application.ViewModel.Autenticacao.Wbs;
    using Application.ViewModel.Autenticacao.Usuario;
    using AutoMapper;
    using DataContract.Autenticacao;
    using DataContract.Fiscalizacao.Ficha;
    using Domain.Logic.Entities.Autenticacao;
    using Application.ViewModel.Autenticacao.Jwt;

    internal class AutenticacaoMapper : Profile
    {
        public AutenticacaoMapper()
        {
            CreateMap<Usuario, UsuarioMobile>()
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.PessoaFisica.Nome))
                .ForMember(x => x.Cpf, y => y.MapFrom(z => z.PessoaFisica.CpfCnpj));
            CreateMap<AnexoFichaVisitaMobile, UsuarioLogado>()
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.NomeUsuario));
            CreateMap<UsuarioWbs, UsuarioWbsViewModel>();
            CreateMap<UsuarioWbsViewModel, UsuarioWbs>();
            CreateMap<WbsLogAcessoViewModel, WbsLogAcesso>();

            CreateMap<Token, TokenViewModel>();
            CreateMap<TokenViewModel, Token>();
        }
    }
}