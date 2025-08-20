using Application.ViewModel.Processo.Administrativo.Classificacao;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;

namespace Application.AutoMapper.Processo
{
    public partial class ProcessoAdministrativoMapper
    {
        public void MapeamentosClassificacao()
        {
            CreateMap<ClassificacaoProcessoAdm, ClassificacaoProcessoAdmViewModel>()
                .ForMember(p => p.UsuarioAtualizacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtualizacaoID.HasValue);
                    o.MapFrom(x => x.UsuarioAtualizacao.Nome);
                })
                .ForMember(x => x.UsuarioCadastro, t => t.MapFrom(u => u.UsuarioCadastro.Nome))
                .ForMember(x => x.ServicoDescricao, t => t.MapFrom(u => u.Servico.Descricao));


            CreateMap<NovaClassificacaoProcessoAdmViewModel, ClassificacaoProcessoAdm>();
        }
    }
}
