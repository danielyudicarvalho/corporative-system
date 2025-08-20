namespace Wcf.Automapper
{
    using Application.ViewModel.Cadastro.Componentes;
    using Application.ViewModel.Cadastro.Componentes.Endereco;
    using Application.ViewModel.Cadastro.Componentes.Telefone;
    using Application.ViewModel.Cadastro.EmpresaSistema;
    using Application.ViewModel.Cadastro.Municipio;
    using AutoMapper;
    using Commons.Util;
    using DataContract.Cadastro.Municipio;
    using DataContract.EmpresaSistema;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;

    public class CadastroMapper : Profile
    {
        public CadastroMapper()
        {
            CreateMap<TelefoneViewModel, Telefone>();
            CreateMap<EmpresaSistema, EmpresaSimplificadaViewModel>()
                //.ForMember(t=>t.SituacaoAnuidade,vm=>vm.MapFrom(u=>u.ObterDescricaoSituacaoAnuidade()))
                .ForMember(t => t.Cnpj, vm => vm.MapFrom(x => x.CpfCnpj))
                .ForMember(t => t.TipoEmpresaSistema, vm => vm.MapFrom(x => x.TipoEmpresaSistemaValorID.Descricao()))
                .ForMember(t => t.TipoEmpresaSistemaValorID, vm => vm.MapFrom(x => (int?)x.TipoEmpresaSistemaValorID));
            CreateMap<EmpresaSimplificadaViewModel, EmpresaSistemaMobile>()
                .ForMember(m => m.DataValidadeVisto, x => x.MapFrom(y => y.DataValidadeVisto.DateToStr()))
                .ForMember(m => m.UfRegistroID, x => x.MapFrom(y => !string.IsNullOrWhiteSpace(y.NumeroRegistro) ? (int)EUF.MS : (int?)null));



            CreateMap<EmpresaSimplificadaViewModel, EmpresaSistemaConfea>()
                .ForMember(m => m.TipoRegistro, x => x.MapFrom(y => y.TipoEmpresaSistema))
                .ForMember(m => m.DataValidadeVisto, x => x.MapFrom(y => y.DataValidadeVisto.DateToStr()))
                .ForMember(m => m.UfRegistro, x => x.MapFrom(y => !string.IsNullOrWhiteSpace(y.NumeroRegistro) ? "MS" : y.UFRegistroOrigemID.Descricao()));




            CreateMap<Municipio, MunicipioViewModel>();
            CreateMap<MunicipioViewModel, MunicipioMobile>();
            CreateMap<UnidadeFederativa, UnidadeFederativaViewModel>();
            CreateMap<CoordenadaViewModel, CoordenadaGeografica>();
            CreateMap<EnderecoViewModel, Endereco>()
                .ForMember(x => x.Cep, vw => vw.MapFrom(y => Funcoes.RemoveMascara(y.Cep)))
                .ForMember(x => x.MunicipioID, vw => vw.MapFrom(y => y.MunicipioEnderecoID));
            CreateMap<Endereco, EnderecoViewModel>()
                .ForMember(x => x.MunicipioNome, vw => vw.MapFrom(y => y.Municipio.Nome))
                .ForMember(x => x.MunicipioEnderecoID, vm => vm.MapFrom(j => j.MunicipioID))
                .ForMember(x => x.UnidadeFederativaNome, vm => vm.MapFrom(j => j.Municipio.UnidadeFederativa.UF))
                .ForMember(x => x.PaisNome, vw => vw.MapFrom(y => y.Pais.Nome))
                .ForMember(x => x.UnidadeFederativaEnderecoID, vw => vw.MapFrom(y => y.Municipio.UnidadeFederativaID));
            CreateMap<Endereco, VisualizarEnderecoViewModel>()
                .ForMember(p => p.MunicipioNome, o =>
                {
                    o.Condition(x => x.Municipio != null);
                    o.MapFrom(x => x.Municipio.Nome);
                })
                .ForMember(p => p.UnidadeFederativaNome, o =>
                {
                    o.Condition(x => x.Municipio != null);
                    o.MapFrom(x => x.Municipio.UnidadeFederativa.UF);
                })
                .ForMember(p => p.UnidadeFederativaID, o =>
                {
                    o.Condition(x => x.Municipio != null);
                    o.MapFrom(x => x.Municipio.UnidadeFederativaID);
                })
                .ForMember(p => p.PaisNome, o =>
                {
                    o.Condition(x => x.Pais != null);
                    o.MapFrom(x => x.Pais.Nome);
                });
            CreateMap<Telefone, VisualizarTelefoneViewModel>();
        }
    }
}