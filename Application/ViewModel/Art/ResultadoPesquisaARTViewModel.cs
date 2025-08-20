namespace Application.ViewModel.Art
{
    using Base;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Financeiro.TitulosReceber;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ResultadoPesquisaARTViewModel : BaseViewModel
    {
        public int ArtID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public string Numero { get; set; }
        public int? ArtVinculadaID { get; set; }
        public int? ArtSubstituidaID { get; set; }
        public string NumeroArtVinculada { get; set; }
        public int? ArtComplementarID { get; set; }
        public string NumeroArtComplementar { get; set; }
        public string NumeroSubstituta { get; set; }
        public ETipoVinculoParticipacaoTecnica? TipoVinculoParticipacaoTecnicaValorID { get; set; }
        public ETipoParticipacaoTecnica? TipoParticipacaoTecnicaValorID { get; set; }
        public int? EmpresaContratadaID { get; set; }
        public int ProfissionalID { get; set; }
        public string Observacao { get; set; }
        public int? EntidadeClasseID { get; set; }
        public bool? Lei9307 { get; set; }
        public bool? Decreto5296 { get; set; }
        public bool? PossuiContratosSubEmpreitada { get; set; }
        public int? TituloFinanceiroID { get; set; }
        public ESituacaoART SituacaoValorID { get; set; }
        public DateTime? DataConclusao { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataBaixa { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public EMotivosCancelamentoART? MotivoCancelamentoValorID { get; set; }
        public int? UsuarioCancelamentoID { get; set; }
        public bool EhAposteriori { get; set; }
        public string NumeroArtSubstituida { get; set; }
        public int? UsuarioAprovouDeferiuSubID { get; set; }
        public string MotivoIndeferimentoSubstituicao { get; set; }
        public bool Excluido { get; set; }
        public DateTime? DataExclusao { get; set; }
        public string NomeContratante { get; set; }
        public string ControllerArt { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string CnpjEmpresaContratada { get; set; }
        public string NomeEmpresaContratada { get; set; }
        public string RazaoSocialEmpresaContratada { get; set; }
        public string NumeroRegistroEmpresaContratada { get; set; }
        public string NumeroVistoEmpresaContratada { get; set; }
        public string NumeroRegistroVistoProfissional { get; set; }
        public string CpfCnpjContratante { get; set; }
        public bool PodeSerComplementada { get; set; }
        public bool PodeSerSubstituida { get; set; }
        public bool PodeExcluir { get; set; }
        public bool EhSubstituicao { get; set; }
        public string NossoNumero => TituloFinanceiro?.GuiasAtivas?.FirstOrDefault()?.Boleto?.NossoNumero;
        public string TitulosStr { get; set; }

        public bool PermiteImpressaoDeDocumentos
        {
            get
            {
                VerificaSePodeImprimirDocumentos();
                return EhValido;
            }
        }

        public bool PermiteCancelamento { get; set; }
        public int QuantidadeArtVinculada { get; set; }
        public int QuantidadeArtComplementar { get; set; }
        public bool PossuiArtSubstituicao { get; set; }
        public string NumeroArtFormatado { get; set; }
        public string Proprietario { get; set; }
        public TituloViewModel TituloFinanceiro { get; set; }
        public ResultadoPesquisaARTViewModel ArtSubstituida { get; set; }

        public List<ResultadoPesquisaEnderecoArtViewModel> Enderecos { get; set; } = new List<ResultadoPesquisaEnderecoArtViewModel>();
        public List<ResultadoPesquisaAtividadeTecnicaArtViewModel> AtividadesTecnicas { get; set; } = new List<ResultadoPesquisaAtividadeTecnicaArtViewModel>();

        public void VerificaSePodeImprimirDocumentos()
        {
            if (!new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA, ESituacaoART.CONCLUÍDA }.Contains(SituacaoValorID))
            {
                AdicionarMensagem($"ART não pode ser impressa pois está <strong>{SituacaoValorID.Descricao()}</strong>!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
            }
            else if (!EhAposteriori && SituacaoValorID == ESituacaoART.CONCLUÍDA && TituloFinanceiro != null && TituloFinanceiro.GuiasAtivas.Any() && TituloFinanceiro.GuiasAtivas.First().DataVencimento < Today)
            {
                AdicionarMensagem("ART não pode ser impressa pois se passaram os 10 dias de validade e não foi identificado o pagamento da mesma!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
            }
        }

        public string ObterSituacaoFormatada()
        {
            var situacao = SituacaoValorID.Descricao();

            return SituacaoValorID != ESituacaoART.SUBSTITUÍDA ? situacao : $"{situacao} por Nº {NumeroSubstituta}";
        }

        public string ObterDadosContratada()
        {
            if (string.IsNullOrEmpty(RazaoSocialEmpresaContratada)) return null;

            var nome = NomeEmpresaContratada ?? RazaoSocialEmpresaContratada;

            return !string.IsNullOrEmpty(CnpjEmpresaContratada)
                ? $"{CnpjEmpresaContratada.FormatarCNPJ()} - {nome}"
                : nome;
        }
    }
}