using AutoMapper;
using Commons.Util;
using Domain.Logic.Entities.Eleicao;
using Domain.Logic.Entities.Poco.Eleicao;
using MVC.ViewModel.Eleicao;

namespace MVC.AutoMapper
{
    public static class EleicaoMapper
    {
        public static void CriaMapeamentos()
        {
            Mapper.CreateMap<LocalVotacaoViewModel, ConsultaLocalVotacao>()
                .ForMember(t => t.Cpf, y =>
                {
                    y.PreCondition(z => !string.IsNullOrEmpty(z.Cpf));
                    y.MapFrom(z => z.Cpf.RemoveMascara());
                });
            Mapper.CreateMap<CadernoVotacao, LocalVotacaoViewModel>();
        }
    }
}