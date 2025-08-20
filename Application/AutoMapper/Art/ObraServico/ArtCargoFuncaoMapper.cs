namespace Application.AutoMapper.Art.ObraServico
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Art;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Art;
    using ViewModel.Art.CargoFuncao;
    using ViewModel.Art.Visualizar;
    using ViewModel.Cadastro.Componentes.Endereco;

    public class ArtCargoFuncaoMapper : Profile
    {
        public ArtCargoFuncaoMapper()
        {
            CreateMap<EnderecoArt, VinculoContratualViewModel>()
                .ForMember(t => t.NumeroEndereco, vm => vm.MapFrom(v => v.Numero))
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(v => v.Municipio.UnidadeFederativaID));
            CreateMap<VinculoContratualViewModel, VinculoContratual>()
                .ForMember(t => t.EnderecoArt, vm => vm.MapFrom(v => Mapper.Map<EnderecoArt>(v)));
            CreateMap<VinculoContratualViewModel, EnderecoArt>()
                .ForMember(t => t.Cep, vm => vm.MapFrom(v => v.Cep.RemoveMascara()))
                .ForMember(t => t.Numero, vm => vm.MapFrom(v => v.NumeroEndereco));

            CreateMap<EnderecoArtViewModel, VinculoContratualViewModel>()
                .ForMember(x => x.Municipios, vm =>
                {
                    vm.PreCondition(x => x.Municipios != null && x.Municipios.Any());
                    vm.MapFrom(x => Mapper.Map<List<SelectListItem>>(x.Municipios));
                })
                .ForMember(t => t.NumeroEndereco, vm => vm.MapFrom(x => x.Numero));


            CreateMap<EnderecoViewModel, VinculoContratualViewModel>()
                .ForMember(x => x.Municipios, vm =>
                {
                    vm.PreCondition(x => x.Municipios != null && x.Municipios.Any());
                    vm.MapFrom(x => Mapper.Map<List<SelectListItem>>(x.Municipios));
                })
                .ForMember(t => t.NumeroEndereco, vm => vm.MapFrom(x => x.Numero))
                .ForMember(t => t.MunicipioID, vm => vm.MapFrom(x => x.MunicipioEnderecoID))
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.UnidadeFederativaEnderecoID));
            CreateMap<VinculoContratual, VisualizarVinculoContratualViewModel>()
                .ForMember(x => x.UnidadeAdministrativa, vm =>
                {
                    vm.PreCondition(x => x.UnidadeAdministrativa != null);
                    vm.MapFrom(x => Mapper.Map<UnidadeAdministrativaViewModel>(x.UnidadeAdministrativa));
                })
                .ForMember(x => x.EnderecoArt, vm =>
                {
                    vm.PreCondition(x => x.EnderecoArt != null);
                    vm.MapFrom(x => Mapper.Map<EnderecoArtViewModel>(x.EnderecoArt));
                });
            CreateMap<Art, VinculoContratualViewModel>()
                .ForMember(x => x.EhAposteriori, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.EhAposteriori);
                })
                .ForMember(x => x.UnidadeAdministrativaID, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.UnidadeAdministrativaID);
                })
                .ForMember(x => x.TipoAdministracaoValorID, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.UnidadeAdministrativa != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.UnidadeAdministrativa.TipoAdministracaoValorID);
                })
                .ForMember(x => x.DesignacaoCargoFuncao, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.DesignacaoCargoFuncao);
                })
                .ForMember(x => x.TipoVinculoValorID, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.TipoVinculoValorID);
                })
                .ForMember(x => x.PrevisaoTermino, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.PrevisaoTermino);
                })
                .ForMember(x => x.DataInicio, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.DataInicio);
                })
                .ForMember(x => x.Complemento, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.EnderecoArt != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.EnderecoArt.Complemento);
                })
                .ForMember(x => x.MunicipioNome, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.EnderecoArt?.Municipio != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.EnderecoArt.Municipio.Nome);
                })
                .ForMember(x => x.MunicipioID, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.EnderecoArt != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.EnderecoArt.MunicipioID);
                })
                .ForMember(x => x.UnidadeFederativaID, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.EnderecoArt?.Municipio != null));
                    y.MapFrom(z => (EUF)z.Contratantes.First().VinculoContratual.EnderecoArt.Municipio.UnidadeFederativaID);
                })
                .ForMember(x => x.Bairro, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.EnderecoArt != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.EnderecoArt.Bairro);
                })
                .ForMember(x => x.Cep, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.EnderecoArt != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.EnderecoArt.Cep);
                })
                .ForMember(x => x.NumeroEndereco, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.EnderecoArt != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.EnderecoArt.Numero);
                })
                .ForMember(x => x.Logradouro, y =>
                {
                    y.PreCondition(x => x.Contratantes.Any(c => c.VinculoContratual?.EnderecoArt != null));
                    y.MapFrom(z => z.Contratantes.First().VinculoContratual.EnderecoArt.Logradouro);
                });
        }
    }
}