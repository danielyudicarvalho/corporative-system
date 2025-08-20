namespace Application.AutoMapper.Anuidade
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Anuidade.Poco.Cobranca;
    using global::AutoMapper;
    using System;
    using System.Linq;
    using ViewModel.Anuidade.Cobranca;
    using ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;
    using ViewModel.Anuidade.Cobranca.Manutencao;
    using ViewModel.Anuidade.Cobranca.Visualizar;
    using ViewModel.Cadastro.Componentes.Endereco;

    public partial class AnuidadeMapper
    {
        public void MapearAnuidadeCobranca()
        {
            CreateMap<AnuidadeCobrancaHistorico, VisualizarAnuidadeCobrancaHistoricoViewModel>()
                .ForMember(x => x.NomeUsuario, y => y.MapFrom(z => z.Usuario != null ? z.Usuario.Nome : string.Empty))
                .ForMember(x => x.DescricaoProcessoMotivo, y => y.MapFrom(z => z.ProcessoMotivo != null ? z.ProcessoMotivo.Descricao : string.Empty))
                .ForMember(x => x.TipoDocumentoValorID, y => y.MapFrom(z => z.UltimaAnuidadeCobrancaDocumento != null ? z.UltimaAnuidadeCobrancaDocumento.TipoDocumentoValorID : (ETipoDocumentoAnuidadeCobranca?)null));
            CreateMap<AnuidadeCobrancaDocumento, VisualizarAnuidadeCobrancaDocumentoViewModel>()
                .ForMember(x => x.SumarioAnexoArquivoID, y => y.MapFrom(z => z.ProcessoAdmDocumento != null && z.ProcessoAdmDocumento.SumarioAnexo != null ? z.ProcessoAdmDocumento.SumarioAnexo.ArquivoID : (Guid?)null))
                .ForMember(x => x.TextoProcessoAdmDocumento, y => y.MapFrom(z => z.ProcessoAdmDocumento != null ? z.ProcessoAdmDocumento.Texto : string.Empty))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Protocolo != null ? z.Protocolo.ProtocoloFormatado : string.Empty))
                .ForMember(x => x.NomeUsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro != null ? z.UsuarioCadastro.Nome : string.Empty))
                .ForMember(x => x.NomeUsuarioAssinatura, y => y.MapFrom(z => z.UsuarioAssinatura != null ? z.UsuarioAssinatura.Nome : string.Empty))
                .ForMember(x => x.DataAssinatura, y => y.MapFrom(z => z.ProcessoAdmDocumento != null ? z.ProcessoAdmDocumento.DataAssinatura : null))
                .ForMember(x => x.NomeUsuarioAtualizacao, y => y.MapFrom(z => z.UsuarioAtualizacao != null ? z.UsuarioAtualizacao.Nome : string.Empty));
            CreateMap<AnuidadeCobranca, VisualizarAnuidadeCobrancaViewModel>()
                .ForMember(x => x.Exercicios, y => y.MapFrom(z => z.ExerciciosAtivos.Select(e => e.Exercicio).ToList()))
                .ForMember(x => x.RazaoSocial, y => y.MapFrom(z => z.RazaoSocialEmpresa))
                .ForMember(x => x.DescricaoProcessoMotivo, y => y.MapFrom(z => z.ProcessoMotivo != null ? z.ProcessoMotivo.Descricao : string.Empty))
                .ForMember(x => x.NomeUsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro != null ? z.UsuarioCadastro.Nome : string.Empty))
                .ForMember(x => x.NomeUsuarioAtualizacao, y => y.MapFrom(z => z.UsuarioAtualizacao != null ? z.UsuarioAtualizacao.Nome : string.Empty))
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.CpfCnpjProfissionalEmpresa))
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.NomeProfissionalEmpresa))
                .ForMember(x => x.SituacaoPostagemValorID, y => y.MapFrom(z => z.ProcessoAdmPostagem != null ? z.ProcessoAdmPostagem.SituacaoPostagemValorID : (ESituacaoPostagem?)null))
                .ForMember(x => x.ProcessoAdmPostagemID, y => y.MapFrom(z => z.ProcessoAdmPostagem != null ? z.ProcessoAdmPostagem.ProcessoAdmPostagemID : (int?)null))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(x => x.PodeGerarNotificacaoLancamento, y => y.MapFrom(z => z.PodeGerarNotificacaoLancamento()))
                .ForMember(x => x.PodeGerarDespachoCancelamento, y => y.MapFrom(z => z.PodeGerarDespachoCancelamento()));
            CreateMap<AnuidadeCobranca, ResultadoConsultaAnuidadeCobrancaViewModel>()
                .ForMember(x => x.NumeroProtocolo, y => y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado))
                .ForMember(x => x.Exercicios, y => y.MapFrom(z => z.ExerciciosAtivos.Select(e => e.Exercicio).ToList()))
                .ForMember(x => x.RazaoSocial, y => y.MapFrom(z => z.RazaoSocialEmpresa))
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.CpfCnpjProfissionalEmpresa))
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.NomeProfissionalEmpresa))
                .ForMember(x => x.SituacaoPostagemValorID, y => y.MapFrom(z => z.ProcessoAdmPostagem != null ? z.ProcessoAdmPostagem.SituacaoPostagemValorID : (ESituacaoPostagem?)null));
            CreateMap<GerarDocumentoAnuidadeCobrancaViewModel, GerarDocumentoAnuidadeCobrancaPoco>();
            CreateMap<GerarDocumentoAnuidadeCobrancaPoco, GerarDocumentoAnuidadeCobrancaViewModel>();
            CreateMap<ArquivarAnuidadeCobrancaViewModel, AnuidadeCobranca>();
            CreateMap<AnuidadeCobrancaExercicio, AnuidadeCobrancaExercicioViewModel>()
                .ForMember(x => x.ValorAnuidade, y => y.MapFrom(z => z.ObterValorOriginal()))
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ObterValorDevido()))
                .ForMember(x => x.ValorPago, y => y.MapFrom(z => z.ObterValorPago()))
                .ForMember(x => x.TotalParcelasPagas, y => y.MapFrom(z => z.ObterTotalParcelasPagas()))
                .ForMember(x => x.TotalParcelasEmAberto, y => y.MapFrom(z => z.ObterTotalParcelasEmAberto()));
            CreateMap<AnuidadeCobranca, EnviarDividaAtivaAnuidadeCobrancaViewModel>()
                .ForMember(x => x.EnderecoViewModel, y =>
                {
                    y.Condition(z => z.ObterInteressado() != null && z.ObterInteressado().PossuiEnderecoCorrespondenciaAtivo());
                    y.MapFrom(z => Mapper.Map<EnderecoViewModel>(z.ObterInteressado().ObterEnderecoCorrespondencia()));
                })
                .ForMember(x => x.Exercicios, y => y.MapFrom(z => z.ExerciciosAtivos))
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.CpfCnpjProfissionalEmpresa))
                .ForMember(x => x.NumeroRegistro, y => y.MapFrom(z => z.NumeroRegistroProfissionalEmpresa))
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.NomeProfissionalEmpresa));
        }
    }
}