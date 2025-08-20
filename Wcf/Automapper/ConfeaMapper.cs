using System.Linq;
using AutoMapper;
using Wcf.ConfeaAnuidadeService;
using Wcf.DataContract.ConfeaService;

namespace Wcf.Automapper
{
    internal class ConfeaMapper : Profile
    {
        public ConfeaMapper()
        {
            CreateMap<anuidadeBLL, ConsultaAnuidade.RetornoAnuidade>()
                  .ForMember(r => r.Rnp, opt => opt.MapFrom(x => x.RNP))
                  .ForMember(r => r.Ano, opt => opt.MapFrom(x => x.ANO))
                  .ForMember(r => r.Situacao, opt => opt.MapFrom(x => x.STO))
                  .ForMember(r => r.CodigoCrea, opt => opt.MapFrom(x => x.CREA));

            CreateMap<anuidadeBLL[], ConsultaAnuidade>()
                .ForMember(r => r.Anuidades, vw =>
                vw.MapFrom(y => from anuidade in y.ToArray()  select Mapper.Map<ConsultaAnuidade.RetornoAnuidade>(anuidade)));
        }
    }
}