namespace Application.ViewModel.Fiscalizacao.FichaVisita.Visualizar
{
    using Cadastro.MotivoFiscalizacao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Endereco;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class VisualizarFichaVisitaViewModel
    {
        public int FichaVisitaID { get; set; }
        public int? FiscalPessoaID { get; set; }
        public string FiscalNome { get; set; }
        public int? PessoaProprietarioID { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public string NomeProprietario { get; set; }
        public string Email { get; set; }
        public string CaixaPostalProprietario { get; set; }
        public string CepCaixaPostalProprietario { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string NomeContratante { get; set; }
        public string EmailContratante { get; set; }
        public int? PessoaContratanteID { get; set; }
        public string CaixaPostalContratante { get; set; }
        public string CepCaixaPostalContratante { get; set; }
        public DateTime? DataVisita { get; set; }
        public ETipoLocalObraServico? TipoLocalValorID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public bool? EhPropriedadeRural { get; set; }
        public string NomePropriedadeRural { get; set; }
        public string EnderecoPropriedadeRural { get; set; }
        public string CartorioNumeroCedulaRural { get; set; }
        public decimal? CartorioValorCedulaRural { get; set; }
        public string CartorioNomeLocal { get; set; }
        public string CartorioNumeroRegistroCedula { get; set; }
        public string CartorioNomeCartorio { get; set; }
        public int? CartorioMunicipioID { get; set; }
        public DateTime? CartorioDataEmissao { get; set; }
        public DateTime? CartorioDataValidade { get; set; }
        public int? CartorioInstituicaoFinanceiraID { get; set; }
        public string Observacao { get; set; }
        public ETipoJustificativaArquivamento? TipoJustificativaArquivamentoValorID { get; set; }
        public string JustificativaArquivamento { get; set; }
        public ESituacaoFichaVisita SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string UsuarioCadastroNome { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? ArtID { get; set; }
        public string ArtNumero { get; set; }
        public int? FichaVisitaPaiID { get; set; }
        public string NumeroFichaVisitaMobile { get; set; }
        public DateTime? DataCadastroMobile { get; set; }
        public DateTime? DataTransmissao { get; set; }
        public int? UsuarioTransmissaoID { get; set; }

        public  MotivoFiscalizacaoViewModel LocalObraServicoMotivoFiscalizacao { get; set; }

        public IEnumerable<TelefoneFichaViewModel> TelefonesProprietario { get; set; } = new List<TelefoneFichaViewModel>();
        public  IEnumerable<TelefoneFichaViewModel> TelefonesContratante { get; set; } = new List<TelefoneFichaViewModel>();
        public  IEnumerable<VisualizarEnderecoFiscalizacaoViewModel> EnderecosProprietario { get; set; } = new List<VisualizarEnderecoFiscalizacaoViewModel>();
        public  IEnumerable<VisualizarEnderecoFiscalizacaoViewModel> EnderecosContratante { get; set; } = new List<VisualizarEnderecoFiscalizacaoViewModel>();
        public  IEnumerable<VisualizarEnderecoFiscalizacaoViewModel> EnderecosObraServico { get; set; } = new List<VisualizarEnderecoFiscalizacaoViewModel>();
        public  IEnumerable<VisualizarResponsavelFichaVisitaViewModel> Responsaveis { get; set; } = new List<VisualizarResponsavelFichaVisitaViewModel>();

        public Guid? ObterArquivoIDPdfAssinadoPorCpfCnpjDoResponsavel(string cpfCnpj)
        {
           return Responsaveis.FirstOrDefault(x => x.CpfCnpj == cpfCnpj)?.ArquivoPdfAssinadoID;
        }
    }
}