namespace Application.AutoMapper.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.Collections.Generic;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Administrativa.Cobranca;
    using ViewModel.DividaAtiva.Administrativa.Cobranca.Notificacao;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca.TermoInscricao;
    public partial class DividaAtivaMapper
    {
        public void MapearFaseAdministrativa()
        {
            CreateMap<DividaAtiva, GerarCDADividaAtivaAdmViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(x => x.MemoriasDeCalculos, y => y.MapFrom(z => z.DividaAtivaCobrancaValida != null ? z.DividaAtivaCobrancaValida.MemoriasDeCalculos : new List<DividaAtivaCobrancaMemoriaCalculo>()));
            CreateMap<DividaAtiva, GerarCartaCobrancaDividaAtivaViewModel>()
                .ForMember(x => x.Enderecos, y =>
                {
                    y.PreCondition(z => z.ObterInteressado().Pessoa != null);
                    y.MapFrom(z => z.ObterInteressado().Pessoa.ObterEnderecosCorrespondencia());
                });
            CreateMap<GerarCartaCobrancaDividaAtivaViewModel, DividaAtivaCartaCobranca>()
                .ForMember(x => x.DataConsultaExterna, y =>
                {
                    y.PreCondition(z => z.RealizouConsultaExterna);
                    y.MapFrom(z => z.DataConsultaExterna);
                });
            CreateMap<AtualizarInformacoesCADINViewModel, DividaAtivaCADINHistorico>();


            CreateMap<DividaAtiva, GerarNotificacaoInscricaoDividaAtivaViewModel>()
                .ForMember(x => x.Enderecos, y =>
                {
                    y.PreCondition(z => z.ObterInteressado().Pessoa != null);
                    y.MapFrom(z => z.ObterInteressado().Pessoa.ObterEnderecosCorrespondencia());
                });
            CreateMap<GerarNotificacaoInscricaoDividaAtivaViewModel, DividaAtivaNotificacaoInscricao>()
                .ForMember(x => x.EnderecoCorrespondenciaID, y =>
                    {
                        y.PreCondition(z => !z.InformarNovoEnderco);
                        y.MapFrom(z => z.EnderecoCorrespondenciaID);
                    })
                .ForMember(x => x.EnderecoCorrespondencia, y =>
                {
                    y.PreCondition(z => z.InformarNovoEnderco);
                    y.MapFrom(z => z.Endereco);
                });

            CreateMap<DividaAtiva, GerarTermoInscricaoDividaAtivaViewModel>()
                .ForMember(x => x.Enderecos, y =>
                {
                    y.PreCondition(z => z.ObterInteressado().Pessoa != null);
                    y.MapFrom(z => z.ObterInteressado().Pessoa.ObterEnderecosCorrespondencia());
                });
            CreateMap<GerarTermoInscricaoDividaAtivaViewModel, DividaAtivaTermoInscricao>()
                .ForMember(x => x.EnderecoCorrespondenciaID, y =>
                {
                    y.PreCondition(z => !z.InformarNovoEnderco);
                    y.MapFrom(z => z.EnderecoCorrespondenciaID);
                })
                .ForMember(x => x.EnderecoCorrespondencia, y =>
                {
                    y.PreCondition(z => z.InformarNovoEnderco);
                    y.MapFrom(z => z.Endereco);
                });
        }
    }
}