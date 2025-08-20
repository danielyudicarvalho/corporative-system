namespace Application.AutoMapper.Cadastro
{
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Entities.Postagem;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Postagem;
    using ViewModel.Postagem;

    public partial class CadastroMapper
    {
        public void MapearPostagem()
        {
            CreateMap<ControlePostagem, ResultadoConsultaControlePostagemViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, t => t.MapFrom(u => u.AutoInfracaoID.HasValue ? u.AutoInfracao.Protocolo.ProtocoloFormatado : u.ProcessoAdmPostagem.ProcessoAdministrativo.NumeroProtocoloFormatado));
            CreateMap<RelatorioPostagem, ResultadoConsultaRelatorioPostagemViewModel>()
                .ForMember(x => x.NomeUsuarioCadatro, t => t.MapFrom(u => u.UsuarioCadastro != null ? u.UsuarioCadastro.Nome : string.Empty))
                .ForMember(x => x.ControlesPostagem, t => t.MapFrom(u => Mapper.Map<List<ResultadoConsultaControlePostagemViewModel>>(u.Postagens)));
            CreateMap<ControlePostagem, VisualizarControlePostagemViewModel>()
                .ForMember(x => x.UsuarioCadastroAR, t => t.MapFrom(u => u.UsuarioCadastro != null ? u.UsuarioCadastro.Nome : string.Empty))
                .ForMember(x => x.UsuarioDevolucao, o =>
                {
                    o.Condition(p => p.UsuarioDevolucaoID.HasValue);
                    o.MapFrom(x => x.UsuarioDevolucao.Nome);
                })
                .ForMember(x => x.UsuarioRecebimento, o =>
                {
                    o.Condition(p => p.UsuarioRecebimentoID.HasValue);
                    o.MapFrom(x => x.UsuarioRecebimento.Nome);
                })
                .ForMember(p => p.MotivosDevolucao, o =>
                {
                    o.PreCondition(x => x.MotivosDevolucaoAR.Any());
                    o.MapFrom(x => x.MotivosDevolucaoAR.Select(m => m.Descricao).ToList());
                })
                .ForMember(x => x.UsuarioPostagem, o =>
                {
                    o.Condition(p => p.UsuarioPostagemID.HasValue);
                    o.MapFrom(x => x.UsuarioPostagem.Nome);
                });

            CreateMap<InformarNumeroARPostagemViewModel, ControlePostagem>()
                .ForMember(x => x.NumeroAR, y => y.MapFrom(z => z.NumeroAR.RemoveMascara().RemoveEspacoVazio()))
                .ForMember(x => x.Cep, y =>
                {
                    y.PreCondition(z => z.Endereco != null);
                    y.MapFrom(z => z.Endereco.Cep.RemoveMascara());
                })
                .ForMember(x => x.Logradouro, y =>
                {
                    y.PreCondition(z => z.Endereco != null && !z.Endereco.EhCaixaPostal);
                    y.MapFrom(z => z.Endereco.Logradouro);
                })
                .ForMember(x => x.Bairro, y =>
                {
                    y.PreCondition(z => z.Endereco != null && !z.Endereco.EhCaixaPostal);
                    y.MapFrom(z => z.Endereco.Bairro);
                })
                .ForMember(x => x.Numero, y =>
                {
                    y.PreCondition(z => z.Endereco != null && !z.Endereco.EhCaixaPostal);
                    y.MapFrom(z => z.Endereco.Numero);
                })
                .ForMember(x => x.Complemento, y =>
                {
                    y.PreCondition(z => z.Endereco != null && !z.Endereco.EhCaixaPostal);
                    y.MapFrom(z => z.Endereco.Complemento);
                })
                .ForMember(x => x.CaixaPostal, y =>
                {
                    y.PreCondition(z => z.Endereco != null);
                    y.MapFrom(z => z.Endereco.CaixaPostal);
                })
                .ForMember(x => x.MunicipioID, y =>
                {
                    y.PreCondition(z => z.Endereco != null);
                    y.MapFrom(z => z.Endereco.MunicipioEnderecoID);
                });
        }
    }
}