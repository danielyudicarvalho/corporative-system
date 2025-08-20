namespace Wcf.Automapper.Financeiro
{
    using Application.ViewModel.Financeiro.Boleto;
    using Application.ViewModel.Financeiro.Boleto.WbsBancos;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Poco;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto;
    using System.Linq;

    public partial class FinanceiroMapper
    {
        private void BoletoMapper()
        {
            CreateMap<TransmissaoBoletoBancoViewModel, ConsultaBoletoTransmissao>()
                .ForMember(x => x.BancoID, y =>
                {
                    y.PreCondition(z => z.EBanco.HasValue);
                    y.MapFrom(z => z.EBanco);
                });
            CreateMap<Boleto, BoletoWbsBancoViewModel>()
                .ForMember(x => x.CodigoCedente, y => y.MapFrom(z => z.Convenio.Codigo))
                .ForMember(x => x.CpfCnpjPagador, y => y.MapFrom(z => z.PagadorPessoa.CpfCnpj))
                .ForMember(x => x.NossoNumero, b => b.MapFrom(v => v.NossoNumeroImpressao))
                .ForMember(x => x.NomePagador, y => y.MapFrom(z => z.PagadorPessoa.CpfCnpj.ValidarCPF() ? z.PagadorPessoa.Nome : ((PessoaJuridica)z.PagadorPessoa).RazaoSocial))
                .ForMember(x => x.NomeBeneficiario, y => y.MapFrom(z => z.BeneficiarioContaBancaria.Pessoa.Nome))
                .ForMember(x => x.CnpjBeneficiario, y => y.MapFrom(z => z.BeneficiarioContaBancaria.Pessoa.CpfCnpj))
                .ForMember(x => x.EnderecoCorrespondencia, y => y.MapFrom(z => z.PagadorPessoa.EnderecosValidos.First(e => e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA)));
            CreateMap<Envelope, BoletoRetornoCaixa>()
                .ForMember(x => x.CodigoTransmissaoBoletoCaixa, y => y.MapFrom(z => (ECodigoTransmissaoBoletoCaixa)z.Body.SERVICO_SAIDA.DADOS.CONTROLE_NEGOCIAL.COD_RETORNO))
                .ForMember(x => x.Mensagem, y => y.MapFrom(z => z.Body.SERVICO_SAIDA.DADOS.CONTROLE_NEGOCIAL.MSG_RETORNO ?? z.Body.SERVICO_SAIDA.DADOS.CONTROLE_NEGOCIAL.MENSAGENS.RETORNO));
            CreateMap<Boleto, BoletoViewModel>()
                .ForMember(x => x.NossoNumero, y => y.MapFrom(z => z.NossoNumeroImpressao))
                .ForMember(x => x.PermiteImpressao, y => y.MapFrom(z => z.PermiteImpressaoBoleto()))
                .ForMember(x => x.PodeCancelar, y => y.MapFrom(z => z.PodeCancelar()))
                .ForMember(x => x.PodeGerarBoletoResidual, y => y.MapFrom(z => z.PodeGerarBoletoResidual()))
                .ForMember(x => x.PodeCancelarBoletoResidual, y => y.MapFrom(z => z.PodeCancelarBoletoResidual()))
                .ForMember(x => x.PodeEmitirSegundaVia, y => y.MapFrom(z => z.PodeEmitirSegundaVia()))
                .ForMember(x => x.PodeEmitirSegundaViaParcelamentoDeAnuidade, y => y.MapFrom(z => z.PodeEmitirSegundaViaParcelamentoDeAnuidade()))
                .ForMember(x => x.NumeroParcela, mp =>
                {
                    mp.PreCondition(x => x.Guias.Any());
                    mp.MapFrom(x => x.Guias.First().NumeroParcela);
                });
            CreateMap<ConsultaBoletoBaixadoViewModel, ConsultaBoletoBaixadoPoco>();
            CreateMap<ConsultaBoletoBaixadoPoco, ConsultaBoletoBaixadoViewModel>();
        }
    }
}