namespace Application.AutoMapper
{
    using Application.ViewModel.Ouvidoria.Manifesto.Visualizar;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Ouvidoria;
    using global::AutoMapper;
    using System.Linq;
    using ViewModel.Cadastro.Componentes.Telefone;
    using ViewModel.Ouvidoria.Manifesto;
    using ViewModel.Ouvidoria.Manifesto.Manutencao;

    public class OuvidoriaMapper : Profile
    {
        public OuvidoriaMapper()
        {
            CreateMap<ManifestoViewModel, Manifesto>()
                 .ForMember(x => x.CpfCnpj, y => y.MapFrom(h => h.CpfCnpj.RemoveMascara()))
                 .ForMember(x => x.TelefonesManifestante, vw => vw.MapFrom(y => from t in y.TelefoneViewModel.Telefones select Mapper.Map<Telefone>(t)))
                 .ForMember(c => c.OrigemManifestoValorID, opt =>
                 {
                     opt.PreCondition(x => x.OrigemManifestoValorID != null && x.OrigemManifestoValorID != 0);
                     opt.MapFrom(s => (EOrigemManifesto)s.OrigemManifestoValorID);
                 });
            CreateMap<Manifesto, ManifestoViewModel>()
                  .ForMember(t => t.TelefoneViewModel, vm => vm.MapFrom(x => new TelefoneViewModel { Telefones = x.TelefonesAtivosManifestante.ToList() }));
            CreateMap<TelefoneViewModel, Telefone>()
                  .ForMember(t => t.DDD, vm => vm.MapFrom(x => x.DDD.Descricao().SoNumeros()));
            CreateMap<Manifesto, ResultadoConsultaManifestoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProtocoloManifesto != null);
                    y.MapFrom(z => z.ProtocoloManifesto.ProtocoloFormatado);
                })
                .ForMember(x => x.Manifestante, y =>
                {
                    y.PreCondition(z => !z.Anonimo);
                    y.MapFrom(z => $"{z.CpfCnpj.FormatarIeCpfCnpj()} - {z.NomeManifestante}");
                })
                .ForMember(x => x.TarefasAtivas, y =>
                {
                    y.PreCondition(z => z.ManifestoTarefasAtivas.Any());
                    y.MapFrom(z => z.ManifestoTarefasAtivas.Select(t => t.TarefaID));
                })
                .ForMember(x => x.PodeEditar, y => y.MapFrom(z => z.PodeEditar))
                .ForMember(x => x.PodeVincularTarefa, y => y.MapFrom(z => z.PodeVincularTarefa))
                .ForMember(x => x.PodeDesVincularTarefa, y => y.MapFrom(z => z.PodeDesVincularTarefa))
                .ForMember(x => x.PodeFinalizar, y => y.MapFrom(z => z.PodeFinalizar))
                .ForMember(x => x.TemManifestoTipoAtivoParaSetar, y => y.MapFrom(z => z.TemManifestoTipoAtivoParaSetar));
            CreateMap<Manifesto, VisualizarManifestoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProtocoloManifesto != null);
                    y.MapFrom(z => z.ProtocoloManifesto.ProtocoloFormatado);
                })
                .ForMember(x => x.TelefonesAtivos, y =>
                {
                    y.PreCondition(z => z.TelefonesAtivosManifestante.Any());
                    y.MapFrom(z => z.TelefonesAtivosManifestante);
                })
                .ForMember(x => x.TarefasAtivas, y =>
                {
                    y.PreCondition(z => z.ManifestoTarefasAtivas.Any());
                    y.MapFrom(z => z.ManifestoTarefasAtivas.Select(t => t.Tarefa));
                });
        }
    }
}