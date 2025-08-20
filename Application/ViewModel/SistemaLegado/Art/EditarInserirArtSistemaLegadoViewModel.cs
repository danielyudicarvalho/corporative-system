namespace Application.ViewModel.SistemaLegado.Art
{
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Galera;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class EditarInserirArtSistemaLegadoViewModel : BaseViewModel
    {
        public long ArtID { get; set; }
        public string NomeProfissionalSistema { get; set; }
        public int ProfissionalID { get; set; }
        public int EmpresaID { get; set; }

        [Display(Name = "Número ART:"), StringLength(30, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroArt { get; set; }

        [Display(Name = "Data da ART:")]
        public DateTime? DataART { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoArtGalera? SituacaoAtual { get; set; }

        [Display(Name = "Nome do Contratante:"), StringLength(80, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string Contratante { get; set; }

        [Display(Name = "CPF/CNPJ do Contratante:"), StringLength(18, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CpfCnpjContratante { get; set; }

        [Display(Name = "Nome:"), StringLength(80, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string NomeProprietario { get; set; }

        [Display(Name = "CPF/CNPJ:"), StringLength(18, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CpfCnpjProprietario { get; set; }

        [Display(Name = "Tipo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoArtGalera? TipoArt { get; set; }

        [Display(Name = "Modelo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EModeloARTGalera? ModeloArt { get; set; }

        [Display(Name = "Sistema:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESistemaArtSistemaLegado? Sistema { get; set; }
        public string SistemaStr => Sistema == ESistemaArtSistemaLegado.ELETRONICA ? "E" : Sistema == ESistemaArtSistemaLegado.FORMULARIO ? "F" : Sistema == ESistemaArtSistemaLegado.ART_NET ? "G" : Sistema == ESistemaArtSistemaLegado.NACIONAL ? "N" : Sistema == ESistemaArtSistemaLegado.ART_WEB ? "W" : string.Empty;

        [Display(Name = "Data da Situação:")]
        public DateTime? DataSituacao { get; set; }

        [Display(Name = "Data da Baixa:")]
        public DateTime? DataBaixa { get; set; }

        [Display(Name = "Valor Pago:")]
        public string ValorPago { get; set; }

        [Display(Name = "Logradouro da Obra:"), StringLength(60, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string LogradouroObra { get; set; }

        [Display(Name = "Bairro da Obra:"), StringLength(60, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string BairroObra { get; set; }

        [Display(Name = "Cep da Obra:"), StringLength(11, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CepObra { get; set; }

        [Display(Name = "Número ART Vinculada:"), StringLength(16, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string NumeroArtVinculada { get; set; }

        [Display(Name = "Observação:"), AllowHtml]
        public string Observacao { get; set; }

        [Display(Name = "CPF:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string CpfProfissionalSistema { get; set; }

        [Display(Name = "Tipo do Registro:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoRegistroArtSistemaLegado? TipoRegistro { get; set; }

        [Display(Name = "Tipo da Participação:")]
        public ETipoParticipacaoArtSistemaLegado? TipoParticipacao { get; set; }

        [Display(Name = "Tipo do Vínculo:")]
        public ETipoVinculoArtSistemaLegado? TipoVinculo { get; set; }

        [Display(Name = "Valor do Contrato:")]
        public string ValorContrato { get; set; }

        [Display(Name = "Honorário:"), StringLength(20, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string Honorario { get; set; }

        [Display(Name = "Telefone:"), StringLength(30, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string TelefoneObra { get; set; }

        [Display(Name = "UF:")]
        public EUF? UfEnderecoObra { get; set; }

        [Display(Name = "Cidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? CidadeEnderecoObra { get; set; }
        public List<SelectListItem> CidadesEnderecoObra { get; set; } = new List<SelectListItem>();

        [Display(Name = "Telefone:"), StringLength(30, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string TelefoneProprietario { get; set; }

        [Display(Name = "Telefone:"), StringLength(30, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string TelefoneContratante { get; set; }

        [Display(Name = "Cep:"), StringLength(11, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CepContratante { get; set; }

        [Display(Name = "UF:")]
        public EUF? UfContratante { get; set; }

        [Display(Name = "Cidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? CidadeContratante { get; set; }
        public List<SelectListItem> CidadesContratante { get; set; } = new List<SelectListItem>();

        [Display(Name = "Bairro:"), StringLength(60, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string BairroContratante { get; set; }

        [Display(Name = "Logradouro:"), StringLength(60, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), AllowHtml]
        public string EnderecoContratante { get; set; }

        [Display(Name = "E-mail:"), StringLength(80, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string EmailProfissionalSistema { get; set; }

        [Display(Name = "Telefone:"), StringLength(30, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string TelefoneProfissionalSistema { get; set; }

        [Display(Name = "Data de Pagamento:")]
        public DateTime? DataPagamento { get; set; }

        [Display(Name = "Empresa Contratada:")]
        public string CnpjEmpresaContratada { get; set; }
        public string NomeRazaoSocialEmpresaSistema { get; set; }

        [Display(Name = "Título:")]
        public long? TituloProfissionalSistema { get; set; }
        public List<SelectListItem> Titulos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Setor:")]
        public ESetorArtSistemaLegado? Setor { get; set; }

        [Display(Name = "Autarquia:")]
        public EAutarquiaArtSistemaLegado? Autarquia { get; set; }

        [Display(Name = "Entidade:")]
        public int? Entidade { get; set; }
        public List<SelectListItem> Entidades { get; set; } = new List<SelectListItem>();

        [Display(Name = "Atribuição:")]
        public EAtribuicaoArtSistemaLegado? Atribuicao { get; set; }

        [Display(Name = "Motivo Situação Atual:"), AllowHtml]
        public string MotivoSituacaoAtual { get; set; }

        [Display(Name = "Objeto do Contrato:"), AllowHtml]
        public string ObjetoContrato { get; set; }

        [Display(Name = "Area Total:")]
        public decimal? AreaTotal { get; set; }

        public List<EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel> Atividades { get; set; } = new List<EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel>();

        public void AdicionarAtividadeTecnica(EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel viewModel)
        {
            if (Atividades.Any(a => a.Atividade == viewModel.Atividade && a.Codigo == viewModel.Codigo && a.Nivel == viewModel.Nivel && a.Unidade == viewModel.Unidade))
            {
                AdicionarQuebraDeRegra($"A atividade {viewModel.AtividadeFormatadaSemQuantidade()} já foi adicionada!");
                return;
            }

            Atividades.Add(viewModel);
            AdicionarMensagemDeSucesso($"Atividade {viewModel.AtividadeFormatadaSemQuantidade()} adicionada com sucesso!");
        }

        public void RemoverAtividadeTecnica(Guid id)
        {
            var atividade = Atividades.LastOrDefault(a => a.Id == id);
            if (atividade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível localizar a atividade!");
                return;
            }

            Atividades.Remove(atividade);
            AdicionarMensagemDeSucesso($"Atividade {atividade} removida com sucesso!");
        }
    }
}