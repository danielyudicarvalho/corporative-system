using Application.ViewModel.Postagem.DiarioOficial.Visualizar;
using Application.ViewModel.Fiscalizacao.Assinatura;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Application.ViewModel.Fiscalizacao.Endereco;
using System;
using System.Collections.Generic;
using Application.ViewModel.Cadastro.Postagem;

namespace Application.ViewModel.Fiscalizacao.Auto.Visualizar
{
    public class VisualizarAutoInfracaoViewModel : BaseViewModel
    {
        public bool EhFuncionarioCrea { get; set; }
        public int AutoInfracaoID { get; set; }
        public int IrregularidadeAtividadeID { get; set; }
        public long ProtocoloID { get; set; }
        public int FiscalPessoaID { get; set; }
        public bool EhDoSistema { get; set; }
        public int? PessoaAutuadoID { get; set; }
        public string NomeAutuado { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public int EnderecoAutuadoFiscalizacaoID { get; set; }
        public int? EnderecoObraServicoFiscalizacaoID { get; set; }
        public string EnderecoPropriedadeRural { get; set; }
        public Guid Numero { get; set; }
        public bool EhGrauMaximo { get; set; }
        public ESituacaoAutoInfracao SituacaoValorID { get; set; }
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? AutoInfracaoPaiID { get; set; }
        public int? ControlePostagemAutoInfracaoID { get; set; }
        public int? ComunicadoFiscalizacaoID { get; set; }
        public bool EmailEnviado { get; set; }
        public int? TituloID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public DateTime? DataLeituraECrea { get; set; }
        public int? UsuarioLeituraECreaID { get; set; }
        public string JustificativaArquivamento { get; set; }
        public int? MotivoFiscalizacaoID { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroProtocolo { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public int FichaVisitaID { get; set; }
        public string Penalidade { get; set; }
        public string Infracao { get; set; }
        public string AtividadeFiscalizada { get; set; }
        public string IrregularidadeFiscalizada { get; set; }
        public DateTime DataVisita { get; set; }
        public string NomeProprietario { get; set; }
        public decimal Valor { get; set; }
        public string Protocolo { get; set; }
        public string Fiscal { get; set; }
        public string PessoaAutuada { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioLeituraECrea { get; set; }
        public string MotivoFiscalizacao { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public bool PodeGerarAISubstituto { get; set; }
        public bool PodeAnexarAIAssinado { get; set; }
        public bool PodeGerarBoleto { get; set; }
        public bool PodeImprimirBoleto { get; set; }
        public bool PodeGerarSegundaViaBoleto { get; set; }
        public bool PodeTrocarDeArea { get; set; }
        public bool PodeAlterarSituacao { get; set; }
        public bool AutoJaFoiAssinado { get; set; }
        public bool ExisteBoletoParaImpressao { get; set; }
        public bool PodeApresentarDefesa { get; set; }
        public bool PodeInstruir { get; set; }

        public VisualizarEnderecoFiscalizacaoViewModel EnderecoAutuado { get; set; }
        public VisualizarEnderecoFiscalizacaoViewModel EnderecoObra { get; set; }
        public VisualizarControlePostagemViewModel UltimoControlePostagem { get; set; }
        public VisualizarSimplificadoPublicacaoDiarioOficialViewModel PublicacaoDiarioOficial { get; set; }

        public List<VisualizarControlePostagemViewModel> ControlesPostagem { get; set; } = new List<VisualizarControlePostagemViewModel>();
        public List<VisualizarHistoricoAutoInfracaoViewModel> Historicos { get; set; } = new List<VisualizarHistoricoAutoInfracaoViewModel>();
        public List<string> AreasModalidade { get; set; } = new List<string>();
        public List<DefesaAutoInfracaoViewModel> Defesas { get; set; } = new List<DefesaAutoInfracaoViewModel>();
        public List<VisualizarAutoInfracaoInstrucaoViewModel> Instrucoes { get; set; } = new List<VisualizarAutoInfracaoInstrucaoViewModel>();

        private SubstituirAutoInfracaoViewModel substituirViewModel;
        public SubstituirAutoInfracaoViewModel SubstituirViewModel
        {
            get { return substituirViewModel ?? (SubstituirViewModel = new SubstituirAutoInfracaoViewModel()); }
            set { substituirViewModel = value; }
        }

        private AssinaturaViewModel assinaturaViewModel;
        public AssinaturaViewModel AssinaturaViewModel
        {
            get { return assinaturaViewModel ?? (assinaturaViewModel = new AssinaturaViewModel()); }
            set { assinaturaViewModel = value; }
        }

        private AreaAutoInfracaoViewModel areaViewModel;
        public AreaAutoInfracaoViewModel AreaViewModel
        {
            get { return areaViewModel ?? (areaViewModel = new AreaAutoInfracaoViewModel()); }
            set { areaViewModel = value; }
        }

        private AlterarSituacaoAutoViewModel alterarSituacaoViewModel;
        public AlterarSituacaoAutoViewModel AlterarSituacaoViewModel
        {
            get { return alterarSituacaoViewModel ?? (alterarSituacaoViewModel = new AlterarSituacaoAutoViewModel()); }
            set { alterarSituacaoViewModel = value; }
        }

    }
}
