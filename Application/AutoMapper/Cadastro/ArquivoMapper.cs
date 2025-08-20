namespace Application.AutoMapper.Cadastro
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Cadastro.Arquivo.Anexo.Sumario;
    using ViewModel.Cadastro.Arquivo.Documento;
    using ViewModel.Cadastro.Arquivo.Documento.Manutencao;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Manutencao.Documento;

    public partial class CadastroMapper
    {
        public void MapearArquivo()
        {
            CreateMap<Anexo, NovoAnexoViewModel>();
            CreateMap<NovoAnexoViewModel, Anexo>();
            CreateMap<SumarioAnexo, NovoAnexoViewModel>();
            CreateMap<SumarioAnexo, SumarioAnexoViewModel>();
            CreateMap<DocumentoServico, ResultadoConsultaDocumentoServicoViewModel>()
                .ForMember(x => x.Area, y =>
                {
                    y.PreCondition(z => z.Servico != null);
                    y.MapFrom(z => z.Servico.Area);
                });
            CreateMap<Documento, ResultadoConsultaDocumentoViewModel>();
            CreateMap<MetadadoViewModel, Metadado>();
            CreateMap<Metadado, MetadadoViewModel>();
            CreateMap<Documento, DocumentoViewModel>()
                .ForMember(p => p.Metadados, o => o.MapFrom(x => Mapper.Map<List<MetadadoViewModel>>(x.Metadados)))
                .ForMember(p => p.Servicos, o => o.MapFrom(x => Mapper.Map<List<DocumentoServicoViewModel>>(x.Servicos)))
                .ForMember(p => p.UsuarioCadastro, o =>
                {
                    o.PreCondition(x => x.UsuarioCadastro != null);
                    o.MapFrom(x => x.UsuarioCadastro.Nome);
                })
                .ForMember(p => p.UsuarioAtualizacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtualizacao != null);
                    o.MapFrom(x => x.UsuarioAtualizacao.Nome);
                });
            CreateMap<DocumentoViewModel, Documento>()
                .ForMember(p => p.Metadados, o =>
                {
                    o.PreCondition(x => x.Metadados.Any());
                    o.MapFrom(x => Mapper.Map<List<Metadado>>(x.Metadados));
                });
            CreateMap<DocumentoServicoViewModel, DocumentoServico>();
            CreateMap<DocumentoServico, DocumentoServicoViewModel>();
            CreateMap<Documento, VincularServicoDocumentoViewModel>()
                .ForMember(x => x.Documento, y => y.MapFrom(z => z));
            CreateMap<Metadado, ProcessoAdmDocumentoMetadadoViewModel>()
                .ForMember(x => x.Metadado, y => y.MapFrom(z => z));
            CreateMap<Metadado, MetadadoDocumentoPorMetadadoViewModel>();
            CreateMap<Documento, DocumentoPorMetadadoViewModel>();
        }
    }
}