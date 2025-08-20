namespace Application.ViewModel.SistemaLegado.Art.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes.Galera;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarArtSistemaLegadoViewModel : BaseViewModel
    {
        public long ArtID { get; set; }
        public int EmpresaID { get; set; }

        [Display(Name = "Código de Verificação:")]
        public string CodigoVerificacao { get; set; }

        [Display(Name = "Número:")]
        public string NumeroArt { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoArtGalera SituacaoAtual { get; set; }

        [Display(Name = "Nome:")]
        public string Contratante { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjContratante { get; set; }

        [Display(Name = "Nome:")]
        public string NomeProprietario { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjProprietario { get; set; }

        [Display(Name = "Tipo da ART:")]
        public ETipoArtGalera TipoArt { get; set; }

        [Display(Name = "Modelo:")]
        public EModeloARTGalera ModeloArt { get; set; }

        [Display(Name = "CPF:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Nome:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Data da Situação:")]
        public DateTime? DataSituacao { get; set; }

        [Display(Name = "Data da Baixa:")]
        public DateTime? DataBaixa { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime? DataCadastro { get; set; }

        [Display(Name = "Sistema:")]
        public ESistemaArtSistemaLegado Sistema { get; set; }

        [Display(Name = "Valor Pago:")]
        public decimal ValorPago { get; set; }

        [Display(Name = "Logradouro:")]
        public string LogradouroObra { get; set; }

        [Display(Name = "Bairro:")]
        public string BairroObra { get; set; }

        [Display(Name = "Cep:")]
        public string CepObra { get; set; }

        [Display(Name = "Número ART Vinculada:")]
        public string NumeroArtVinculada { get; set; }

        [Display(Name = "Observação:")]
        public string Observacao { get; set; }

        [Display(Name = "Número Registro/Visto:")]
        public string NumeroRegistroVistoProfissional { get; set; }

        [Display(Name = "Tipo do Registro:")]
        public ETipoRegistroArtSistemaLegado TipoRegistro { get; set; }

        [Display(Name = "Tipo da Participação:")]
        public ETipoParticipacaoArtSistemaLegado TipoParticipacao { get; set; }

        [Display(Name = "Tipo do Vínculo:")]
        public ETipoVinculoArtSistemaLegado TipoVinculo { get; set; }

        [Display(Name = "Valor do Contrato:")]
        public decimal ValorContrato { get; set; }

        [Display(Name = "Telefone:")]
        public string TelefoneObra { get; set; }

        [Display(Name = "Cidade:")]
        public string CidadeEnderecoObra { get; set; }

        [Display(Name = "Telefone:")]
        public string TelefoneProprietario { get; set; }

        [Display(Name = "Telefone:")]
        public string TelefoneContratante { get; set; }

        [Display(Name = "Cep:")]
        public string CepContratante { get; set; }

        [Display(Name = "Cidade:")]
        public string CidadeContratante { get; set; }

        [Display(Name = "Bairro:")]
        public string BairroContratante { get; set; }

        [Display(Name = "Logradouro:")]
        public string EnderecoContratante { get; set; }

        [Display(Name = "E-mail:")]
        public string EmailProfissional { get; set; }

        [Display(Name = "Telefone:")]
        public string TelefoneProfissional { get; set; }

        [Display(Name = "Data do Pagamento:")]
        public DateTime? DataPagamento { get; set; }

        [Display(Name = "Título:")]
        public string TituloProfissionalSistema { get; set; }

        [Display(Name = "Area Total:")]
        public decimal AreaTotal { get; set; }

        [Display(Name = "Motivo Situação Atual:")]
        public string MotivoSituacaoAtual { get; set; }

        [Display(Name = "Objeto do Contrato:")]
        public string ObjetoContrato { get; set; }

        [Display(Name = "Data da ART:")]
        public DateTime? DataART { get; set; }

        [Display(Name = "Empresa Contratada:")]
        public string EmpresaSistemaContratada { get; set; }

        [Display(Name = "E-mail:")]
        public string EmailProfissionalSistema { get; set; }

        [Display(Name = "Telefone:")]
        public string TelefoneProfissionalSistema { get; set; }

        [Display(Name = "Setor:")]
        public ESetorArtSistemaLegado Setor { get; set; }

        [Display(Name = "Autarquia:")]
        public EAutarquiaArtSistemaLegado Autarquia { get; set; }

        [Display(Name = "Entidade:")]
        public string Entidade { get; set; }

        [Display(Name = "Atribuição:")]
        public EAtribuicaoArtSistemaLegado Atribuicao { get; set; }

        [Display(Name = "Honorário:")]
        public string Honorario { get; set; }

        [Display(Name = "Nome:")]
        public string NomeUsuarioCadastroeCrea { get; set; }

        [Display(Name = "Nome:")]
        public string NomeUsuarioAtualizacaoeCrea { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacaoeCrea { get; set; }

        public List<VisualizarAtividadeArtSistemaLegadoViewModel> Atividades { get; set; } = new List<VisualizarAtividadeArtSistemaLegadoViewModel>();
    }
}