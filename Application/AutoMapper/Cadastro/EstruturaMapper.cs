namespace Application.AutoMapper.Cadastro
{
    using global::AutoMapper;
    using System.Linq;
    using Application.ViewModel.Cadastro.Estrutura;
    using Application.ViewModel.Cadastro.Estrutura.Manutencao;
    using Application.ViewModel.Cadastro.Estrutura.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    public class EstruturaMapper : Profile
    {
        public EstruturaMapper()
        {
            CreateMap<EstruturaBasica, ResultadoConsultaEstruturaBasicaViewModel>()
                .ForMember(c => c.Integrantes, opt =>
                {
                    opt.PreCondition(x => x.Integrantes.Any(a=>a.PessoaArea.DataFinal == null));
                    opt.MapFrom(s => s.ObterPessoasAreasAtivos().Select(x=>x.ObterCargoComNome()).Distinct());
                });

            CreateMap<EstruturaBasica, EstruturaBasicaViewModel>();
            CreateMap<EstruturaBasica, VisualizarEstruturaBasicaViewModel>()
                .ForMember(c => c.IntegrantesAtivos, opt =>
                {
                    opt.PreCondition(x => x.Integrantes.Any());
                    opt.MapFrom(s => s.IntegrantesComSituacao(ESituacaoEstruturaBasicaPessoa.ATIVO));
                })
                .ForMember(c => c.IntegrantesFinalizados, opt =>
                {
                    opt.PreCondition(x => x.Integrantes.Any());
                    opt.MapFrom(s => s.IntegrantesComSituacao(ESituacaoEstruturaBasicaPessoa.FINALIZADO));
                });

            CreateMap<EstruturaBasicaViewModel, EstruturaBasica>();
                

            CreateMap<EstruturaBasicaPessoa, VisualizarEstruturaBasicaPessoaViewModel>()
                .ForMember(c => c.NomeEfetivo, opt =>
                {
                    opt.PreCondition(x => x.Efetivo != null);
                    opt.MapFrom(s => s.Efetivo.Nome);
                })
                .ForMember(x=>x.PodeInformarSuplente,vw=>vw.MapFrom(e=>e.PodeInformarSuplente()));

        }
    }
}
