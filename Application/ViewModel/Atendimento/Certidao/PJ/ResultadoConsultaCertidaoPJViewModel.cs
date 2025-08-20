namespace Application.ViewModel.Atendimento.Certidao.PJ
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;
    using static System.DateTime;

    public class ResultadoConsultaCertidaoPJViewModel
    {
        public int CertidaoPessoaJuridicaID { get; set; }
        public Guid Numero { get; set; }
        public string NumeroProtocolo { get; set; }
        public ETipoCertidaoPJ TipoCertidaoPJValorID { get; set; }
        public string Cnpj { get; set; }
        public string RazaoSocial { get; set; }
        public ESituacaoCertidaoPessoaJuridica SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public bool NaoEstaVencida => !DataValidade.HasValue || DataValidade >= Today;
        public bool PodeImprimir { get; internal set; }
        public bool PodeImprimirDesatualizadaOuVencida { get; internal set; }

        public bool FuncionarioCreaPodeImprimir(bool ehFuncionarioCrea)
        {
            return ehFuncionarioCrea && PodeImprimirDesatualizadaOuVencida;
        }

        //public bool PermiteImpressaoRegistroDePessoaJurdica => TipoCertidaoPJValorID == ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica && PermiteImpressao;
        //public bool PermiteImpressaoitemRegistroTemporarioExecuçaoObraServico => TipoCertidaoPJValorID == ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço && PermiteImpressao;
        //public bool PermiteImpressaoRegistroTemporarioParticipacaoLicitacao => TipoCertidaoPJValorID == ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações && PermiteImpressao;
    }
}