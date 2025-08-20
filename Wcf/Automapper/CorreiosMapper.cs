using AutoMapper;
using Wcf.CorreiosAtendeClienteService;
using Wcf.DataContract.CorreiosService;

namespace Wcf.Automapper
{
    internal class CorreiosMapper : Profile
    {        
        public CorreiosMapper()
        {
            CreateMap<enderecoERP, ConsultaCep>()
                  .ForMember(r => r.EhValido, opt => opt.MapFrom(x => true))
                  .ForMember(r => r.Bairro, opt => opt.MapFrom(x => x.bairro))
                  .ForMember(r => r.Cep, opt => opt.MapFrom(x => x.cep))
                  .ForMember(r => r.Cidade, opt => opt.MapFrom(x => x.cidade))
                  .ForMember(r => r.Logradouro, opt => opt.MapFrom(x => x.end))
                  .ForMember(r => r.UF, opt => opt.MapFrom(x => x.uf));            
        }
    }
}