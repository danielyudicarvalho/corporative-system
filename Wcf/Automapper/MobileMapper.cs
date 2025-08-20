namespace Wcf.Automapper
{
    using Application.ViewModel.Art.Visualizar;
    using AutoMapper;
    using Commons.Util;
    using DataContract.Mobile.Poco;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Art.Poco.Mobile;
    using Domain.Logic.Entities.Cadastro;
    using System.Collections.Generic;
    using System.Linq;

    internal class MobileMapper : Profile
    {
        public MobileMapper()
        {
            CreateMap<Domain.Logic.Entities.Galera.ArtWebGaleraPoco, ArtRaPoco>();
            CreateMap<ArtRaPoco, Domain.Logic.Entities.Galera.ArtWebGaleraPoco>();
            CreateMap<PessoaPoco, Pessoa>();
            CreateMap<Pessoa, PessoaPoco>();
            CreateMap<ProfissionalPoco, Domain.Logic.Entities.Galera.ProfissionalSistemaLegado>()
                .ForMember(x => x.Nome, vw => vw.MapFrom(y => y.Nome))
                .ForMember(x => x.CPF, vw => vw.MapFrom(y => y.Cpf))
                .ForMember(x => x.NumeroRegistro, vw => vw.MapFrom(y => y.NumeroRegistro))
                .ForMember(x => x.NumeroVisto, vw => vw.MapFrom(y => y.NumeroVisto))
                .ForMember(x => x.ProfissionalPocoID, vw => vw.MapFrom(y => y.Id));
            CreateMap<Domain.Logic.Entities.Galera.ProfissionalSistemaLegado, ProfissionalPoco>()
                .ForMember(x => x.Nome, vw => vw.MapFrom(y => y.Nome))
                .ForMember(x => x.Cpf, vw => vw.MapFrom(y => y.CPF))
                .ForMember(x => x.NumeroRegistro, vw => vw.MapFrom(y => y.NumeroRegistro))
                .ForMember(x => x.NumeroVisto, vw => vw.MapFrom(y => y.NumeroVisto))
                .ForMember(x => x.Id, vw => vw.MapFrom(y => y.ProfissionalPocoID));
            CreateMap<EmpresaPoco, Domain.Logic.Entities.Galera.EmpresaSistemaLegado>()
                .ForMember(x => x.RazaoSocial, vw => vw.MapFrom(y => y.Nome))
                .ForMember(x => x.CNPJ, vw => vw.MapFrom(y => y.Cnpj))
                .ForMember(x => x.NumeroRegistro, vw => vw.MapFrom(y => y.NumeroRegistro))
                .ForMember(x => x.NumeroVisto, vw => vw.MapFrom(y => y.NumeroVisto))
                .ForMember(x => x.EmpresaPocoID, vw => vw.MapFrom(y => y.Id));
            CreateMap<Domain.Logic.Entities.Galera.EmpresaSistemaLegado, EmpresaPoco>()
                .ForMember(x => x.Nome, vw => vw.MapFrom(y => y.RazaoSocial))
                .ForMember(x => x.Cnpj, vw => vw.MapFrom(y => y.CNPJ))
                .ForMember(x => x.NumeroRegistro, vw => vw.MapFrom(y => y.NumeroRegistro))
                .ForMember(x => x.NumeroVisto, vw => vw.MapFrom(y => y.NumeroVisto))
                .ForMember(x => x.Id, vw => vw.MapFrom(y => y.EmpresaPocoID));
            CreateMap<EnderecoArt, EnderecoArtMobile>()
                .ForMember(x => x.Estado, vm =>
                {
                    vm.PreCondition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativa.UF);
                });
            CreateMap<ContratanteArt, ContratanteArtMobile>()
                .ForMember(x => x.EnderecosObra, vm => vm.MapFrom(x => x.Art.TipoArtValorID == ETipoArt.OBRA_SERVIÇO
                    ? Mapper.Map<List<EnderecoArtMobile>>(x.ObraServicoArt.Enderecos)
                    : x.Art.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ? new List<EnderecoArtMobile> { Mapper.Map<EnderecoArtMobile>(x.VinculoContratual.EnderecoArt) } : new List<EnderecoArtMobile> { Mapper.Map<EnderecoArtMobile>(x.EnderecoArt) }
                ));
            CreateMap<Art, ArtMobile>()
                .ForMember(t => t.CpfProfissional, vm => vm.MapFrom(v => v.Profissional.CpfCnpj))
                .ForMember(t => t.NomeProfissional, vm => vm.MapFrom(v => v.Profissional.Nome))
                .ForMember(t => t.NumeroRegistroProfissional, vm => vm.MapFrom(v => v.Profissional.NumeroRegistro))
                .ForMember(t => t.NumeroVistoProfissional, vm => vm.MapFrom(v => v.Profissional.NumeroVisto))
                .ForMember(t => t.UfRegistroID, vm => vm.MapFrom(v => v.Profissional.UFRegistroID))
                .ForMember(x => x.Atividades, vm =>
                {
                    vm.Condition(x => x.AtividadesTecnicas.Any());
                    vm.MapFrom(x => string.Join("\n", x.AtividadesTecnicas.Select(a => a.DescricaoObraServico)));
                })
                .ForMember(x => x.NomeContratada, vm =>
                {
                    vm.Condition(x => x.EmpresaContratadaID.HasValue);
                    vm.MapFrom(x => x.EmpresaContratada.Nome);
                })
                .ForMember(x => x.CnpjContratada, vm =>
                {
                    vm.Condition(x => x.EmpresaContratadaID.HasValue);
                    vm.MapFrom(x => x.EmpresaContratada.CpfCnpj);
                });
            CreateMap<EnderecoArtMobile, DataContract.Art.EnderecoMobile>();
            CreateMap<ContratanteArtMobile, DataContract.Art.ContratanteMobile>()
                .ForMember(x => x.EnderecosObra,
                    u => u.MapFrom(t => Mapper.Map<List<DataContract.Art.EnderecoMobile>>(t.EnderecosObra)))
                .ForMember(x => x.TipoContratanteValorID, u => u.MapFrom(x => (int)x.TipoContratanteValorID));
            CreateMap<ArtMobile, DataContract.Art.ArtMobile>()
                .ForMember(x => x.DataConclusao, u => u.MapFrom(t => t.DataConclusao.DateToStr()))
                .ForMember(x => x.Contratantes, u => u.MapFrom(t => Mapper.Map<IEnumerable<DataContract.Art.ContratanteMobile>>(t.Contratantes)));
            CreateMap<UnidadeAtividadeArtViewModel, DataContract.Art.UnidadeMedidaArt>();
        }
    }
}