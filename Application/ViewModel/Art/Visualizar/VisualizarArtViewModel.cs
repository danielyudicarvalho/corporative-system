namespace Application.ViewModel.Art.Visualizar
{
    using Autenticacao.Usuario;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Financeiro.TitulosReceber;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    public class VisualizarArtViewModel : BaseViewModel
    {
        public int ArtID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public string Numero { get; set; }
        public int? ArtVinculadaID { get; set; }
        public int? ArtSubstituidaID { get; set; }
        public string NumeroArtVinculada { get; set; }
        public int? ArtComplementarID { get; set; }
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
        public string NumeroArtSubstituta { get; set; }
        public int? UsuarioAprovouDeferiuSubID { get; set; }
        public string MotivoIndeferimentoSubstituicao { get; set; }
        public bool Excluido { get; set; }
        public DateTime? DataExclusao { get; set; }

        public int? QtdMaximaRA { get; set; }
        public int? SaldoRA { get; set; }
        public DateTime? DataValidadeSaldoRA { get; set; }
        public DateTime? DataBaixaSaldoRA { get; set; }
        public string UsuarioBaixaSaldoRA { get; set; }

        public VisualizarArtViewModel ArtComplementar { get; set; }
        public VisualizarArtViewModel ArtSubstituida { get; set; }
        public VisualizarArtViewModel ArtVinculada { get; set; }
        public TituloViewModel TituloFinanceiro { get; set; }
        public UsuarioViewModel UsuarioAprovouDeferiuSubstituicao { get; set; }
        public UsuarioViewModel UsuarioCancelamento { get; set; }
        public List<VisualizarContratanteArtViewModel> Contratantes { get; set; } = new List<VisualizarContratanteArtViewModel>();
        public List<VisualizarAtividadeTecnicaArtViewModel> AtividadesTecnicas { get; set; } = new List<VisualizarAtividadeTecnicaArtViewModel>();
        //public List<VisualizarArtViewModel> Complementares { get; set; } = new List<VisualizarArtViewModel>();
        //public List<VisualizarArtViewModel> Vinculadas { get; set; } = new List<VisualizarArtViewModel>();
        public List<VisualizarArtVinculadaViewModel> VinculadasValidas { get; set; } = new List<VisualizarArtVinculadaViewModel>();

        public List<VisualizarTituloProfissionalArtViewModel> Titulos { get; set; } = new List<VisualizarTituloProfissionalArtViewModel>();

        public List<VisualizarArtReceitaAgronomicaViewModel> ReceitasAgronomicas { get; set; } = new List<VisualizarArtReceitaAgronomicaViewModel>();

        public string CpfProfissional { get; set; }
        public string RnpProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroProfissional { get; set; }
        public string NumeroVistoProfissional { get; set; }
        public string CnpjEmpresaContratada { get; set; }
        public string NomeEmpresaContratada { get; set; }
        public string RazaoSocialEmpresaContratada { get; set; }
        public string NumeroRegistroEmpresaContratada { get; set; }
        public string NumeroVistoEmpresaContratada { get; set; }
        public string CnpjEntidadeClasse { get; set; }
        public string NomeEntidadeClasse { get; set; }
        public string RazaoSocialEntidadeClasse { get; set; }
        public string NumeroRestricao { get; set; }
        public string TitulosStr { get; set; }
        public string NomeContratante { get; set; }
        public string ControllerArt { get; set; }
        public string CpfCnpjContratante { get; set; }
        public bool PodeSerComplementada { get; set; }
        public bool PodeSerSubstituida { get; set; }
        public bool PodeExcluir { get; set; }
        public bool EhSubstituicao { get; set; }
        public bool EhSubstituicaoLegado { get; set; }
        public bool SubstituicaoDoSistemaLegado { get; set; }
        public bool PermiteImpressaoDeDocumentos { get; set; }
        public bool PermiteCancelamento { get; set; }
        public string NumeroArtFormatado { get; set; }

        public string TextoRestricao { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        public bool TipoParticipacaoTecnicaValorIDFoiAlterada()
        {
            return EhSubstituicao && ArtSubstituida?.TipoParticipacaoTecnicaValorID != TipoParticipacaoTecnicaValorID;
        }

        public bool TipoVinculoParticipacaoTecnicaValorIDFoiAlterada()
        {
            return EhSubstituicao && ArtSubstituida?.TipoVinculoParticipacaoTecnicaValorID != TipoVinculoParticipacaoTecnicaValorID;
        }

        public bool EmpresaContratadaIDFoiAlterada()
        {
            return EhSubstituicao && ArtSubstituida?.EmpresaContratadaID != EmpresaContratadaID;
        }

        public bool ContratantesForamAlterados()
        {
            if (!EhSubstituicao) return false;

            if (Contratantes.Count != ArtSubstituida?.Contratantes.Count) return true;

            foreach (var contratante in Contratantes)
            {
                if (!ArtSubstituida.Contratantes.Any(x => x.NomeContratante == contratante.NomeContratante
                                                           && x.TipoContratanteValorID ==
                                                           contratante.TipoContratanteValorID
                                                           && x.CpfCnpjContratante == contratante.CpfCnpjContratante))

                    return true;

            }


            return false;
        }

        public bool HouveAlteracaoDoCampo(Object valorAntigo, Object novoValor)
        {
            if (valorAntigo == null && novoValor == null) return false;

            if (valorAntigo == null && novoValor != null || valorAntigo != null && novoValor == null) return true;

            return !valorAntigo.Equals(novoValor);
        }
    }
}