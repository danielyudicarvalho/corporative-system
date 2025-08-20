namespace Application.AutoMapper.Art.ObraServico
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Art.Emissao.AtividadeTecnica;
    using ViewModel.Art.ObraServico;

    public class ArtObraServicoMapper : Profile
    {
        public ArtObraServicoMapper()
        {
            CreateMap<Art, ArtObraServicoTipoParticipacaoTecnicaViewModel>()
                 .ForMember(x => x.ExisteVinculo, y =>
                 {
                     y.PreCondition(z => z.TipoParticipacaoTecnicaValorID.HasValue);
                     y.MapFrom(z => !string.IsNullOrEmpty(z.NumeroArtVinculada));
                 });
            CreateMap<ArtObraServicoTipoParticipacaoTecnicaViewModel, Art>();
            CreateMap<Art, ArtObraServicoDadosViewModel>();
            CreateMap<ArtObraServicoDadosViewModel, Art>();
            CreateMap<ObraServicoArt, ArtObraServicoDadosViewModel>()
                 .ForMember(x => x.EhAposteriori, y =>
                 {
                     y.PreCondition(z => z.ContratanteArt?.Art != null);
                     y.MapFrom(z => z.ContratanteArt.Art.EhAposteriori);
                 })
                 .ForMember(x => x.EhSubstituicao, y =>
                 {
                     y.PreCondition(z => z.ContratanteArt?.Art != null);
                     y.MapFrom(z => z.ContratanteArt.Art.EhSubstituicao);
                 })
                 .ForMember(x => x.ArtID, y =>
                 {
                     y.PreCondition(z => z.ContratanteArt != null);
                     y.MapFrom(z => z.ContratanteArt.ArtID);
                 })
                 .ForMember(x => x.Numero, y =>
                 {
                     y.PreCondition(z => z.ContratanteArt?.Art != null);
                     y.MapFrom(z => z.ContratanteArt.Art.Numero);
                 })
                 .ForMember(x => x.TipoArtValorID, y =>
                 {
                     y.PreCondition(z => z.ContratanteArt?.Art != null);
                     y.MapFrom(z => z.ContratanteArt.Art.TipoArtValorID);
                 })
                 .ForMember(x => x.CpfCnpjProprietario, y => y.MapFrom(z => z.CpfCnpjProprietario.FormatarIeCpfCnpj()))
                 .ForMember(x => x.FinalidadeArtID, y =>
                 {
                     y.PreCondition(z => z.FinalidadeArtID.HasValue || !string.IsNullOrWhiteSpace(z.Finalidade));
                     y.MapFrom(z => z.FinalidadeArtID ?? (int)EFinalidadeArt.Outro);
                 });
            CreateMap<ArtObraServicoDadosViewModel, ObraServicoArt>()
                .ForMember(x => x.CpfCnpjProprietario, y => y.MapFrom(z => z.CpfCnpjProprietario.RemoveMascara()))
                .ForMember(art => art.Enderecos, vm =>
                {
                    vm.Condition(x => x.Enderecos.Any());
                    vm.MapFrom(x => x.Enderecos);
                })
                .ForMember(c => c.CustoObraValorContrato, vm => vm.MapFrom(f => Convert.ToDecimal(f.CustoObraValorContrato)));
            CreateMap<ArtObraServicoDeclaracaoSubempreitadaViewModel, Art>();
            CreateMap<ArtObraServicoComplementarSubstituicaoViewModel, ObraServicoArt>()
                .ForMember(c => c.CustoObraValorContrato, vm => vm.MapFrom(f => Convert.ToDecimal(f.CustoObraValorContrato)));
            CreateMap<Art, ArtObraServicoDeclaracaoSubempreitadaViewModel>();
            CreateMap<ArtObraServicoComplementarSubstituicaoViewModel, Art>()
                .ForMember(x => x.Contratantes, y
                    => y.MapFrom(x => new List<ContratanteArt> { new ContratanteArt { ObraServicoArt = Mapper.Map<ObraServicoArt>(x) } }))
                .ForMember(x => x.AtividadesTecnicas, y =>
                {
                    y.PreCondition(z => z.NovaAtividadeTecnicaArt != null && z.NovaAtividadeTecnicaArt.AtividadesTecnicas.Any());
                    y.MapFrom(z => z.NovaAtividadeTecnicaArt.AtividadesTecnicas);
                });
            CreateMap<Art, ArtObraServicoComplementarSubstituicaoViewModel>()
                .ForMember(x => x.CabecalhoArt, t => t.MapFrom(x => x))
                .ForMember(x => x.NovaAtividadeTecnicaArt, vm => vm.MapFrom(x => new NovaAtividadeTecnicaArtViewModel { TipoArtValorID = x.TipoArtValorID }))
                .ForMember(t => t.CustoObraValorContrato, vm => vm.MapFrom(x => x.Contratantes.First().ObraServicoArt.CustoObraValorContrato))
                .ForMember(t => t.DataCelebracaoContrato, vm => vm.MapFrom(x => x.Contratantes.First().ObraServicoArt.DataCelebracaoContrato))
                .ForMember(t => t.DataInicio, vm => vm.MapFrom(x => x.Contratantes.First().ObraServicoArt.DataInicio))
                .ForMember(t => t.NumeroContrato, vm => vm.MapFrom(x => x.Contratantes.First().ObraServicoArt.NumeroContrato))
                .ForMember(t => t.PrevisaoTermino, vm => vm.MapFrom(x => x.Contratantes.First().ObraServicoArt.PrevisaoTermino))
                .ForMember(t => t.NumeroArtPai, vm => vm.MapFrom(x => x.Numero));
        }
    }
}