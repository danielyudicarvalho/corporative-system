namespace Wcf.Automapper
{
    using AutoMapper;
    using Commons.Util;
    using DataContract.ConsultaPublica;
    using DataContract.ConsultaPublica.Certidao;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Cadastro;

    internal class ConsultaPublicaMapper : Profile
    {
        public ConsultaPublicaMapper()
        {
            CreateMap<Art, ArtPoco>()
                .ForMember(x => x.TipoArtValorID, y => y.MapFrom(z => z.TipoArtValorID.Descricao()))
                .ForMember(x => x.TipoVinculoParticipacaoTecnicaValorID, y => y.MapFrom(z => z.TipoVinculoParticipacaoTecnicaValorID.Descricao()))
                .ForMember(x => x.TipoParticipacaoTecnicaValorID, y => y.MapFrom(z => z.TipoParticipacaoTecnicaValorID.Descricao()))
                .ForMember(x => x.SituacaoValorID, y => y.MapFrom(z => z.SituacaoValorID.Descricao()))
                .ForMember(x => x.DataConclusao, y => y.MapFrom(z => z.DataConclusao.DateToStr()))
                .ForMember(x => x.DataBaixa, y => y.MapFrom(z => z.DataBaixa.DateToStr()))
                .ForMember(x => x.DataCancelamento, y => y.MapFrom(z => z.DataCancelamento.DateToStr()));
            CreateMap<CertidaoAcervoTecnico, CertidaoAcervoTecnicoPoco>();
            CreateMap<CertidaoPessoaJuridicaAtividadeEconomica, CertidaoPessoaJuridicaAtividadeEconomicaPoco>();
            CreateMap<Cnae, CnaePoco>();
            CreateMap<CertidaoPessoaFisica, CertidaoPessoaFisicaPoco>()
                .ForMember(x => x.TipoCertidaoPFValorID, y => y.MapFrom(z => z.TipoCertidaoPFValorID.Descricao()))
                .ForMember(x => x.DataValidade, y => y.MapFrom(z => z.DataValidade.DateToStr()))
                .ForMember(x => x.SituacaoValorID, y => y.MapFrom(z => z.SituacaoValorID.Descricao()))
                .ForMember(x => x.Numero, y => y.MapFrom(z => z.CertidaoPessoaFisicaID.ToString().PadLeft(13, '0')))
                .ForMember(x => x.NumeroVisto, y => y.MapFrom(z => z.ProfissionalSistema.NumeroVisto))
                .ForMember(x => x.NumeroRegistro, y => y.MapFrom(z => $"{z.ProfissionalSistema.NumeroRegistro} / {z.ProfissionalSistema.UFRegistroID.Descricao()}"))
                .ForMember(x => x.RegistroNacionalProfissional, y => y.MapFrom(z => z.ProfissionalSistema.RegistroNacionalProfissional));
            CreateMap<CertidaoPessoaJuridica, CertidaoPessoaJuridicaPoco>()
                .ForMember(x => x.TipoCertidaoPJValorID, y => y.MapFrom(z => z.TipoCertidaoPJValorID.Descricao()))
                .ForMember(x => x.DataValidade, y => y.MapFrom(z => z.DataValidade.DateToStr()))
                .ForMember(x => x.SituacaoValorID, y => y.MapFrom(z => z.SituacaoValorID.Descricao()))
                .ForMember(x => x.Numero, y => y.MapFrom(z => z.CertidaoPessoaJuridicaIDNumero))
                .ForMember(x => x.Cep, y => y.MapFrom(z => z.Cep.FormatarCep()));
        }
    }
}