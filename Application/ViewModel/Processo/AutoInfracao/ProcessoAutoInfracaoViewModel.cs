namespace Application.ViewModel.Processo.AutoInfracao
{
    using Administrativo;
    using Base;
    using Cadastro.Pessoa;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Fiscalizacao.FichaVisita;
    using Fiscalizacao.FichaVisita.Auto;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProcessoAutoInfracaoViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int? AutoInfracaoID { get; set; }
        public int EnderecoAutuadoID { get; set; }
        public DateTime DataAutuacao { get; set; }
        public DateTime? DataRecebimentoProcesso { get; set; }
        public int IrregularidadeFiscalizadaID { get; set; }
        public int FiscalAutuacaoID { get; set; }
        public ETipoProcessoAutoInfracao? TipoProcessoValorID { get; set; }
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public EAcaoProcessoAutoInfracao UltimaAcaoValorID { get; set; }
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public string Justificativa { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public bool BloquearEmissaoDeCertidao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int PessoaAutuadaID { get; set; }
        public string CpfCnpjAutuado { get; set; }
        public string NomeAutuado { get; set; }
        public string EmailAutuado { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public int? ProcessoMotivoModalidadeID { get; set; }
        public string JustificativaModalidade { get; set; }

        public AutoInfracaoViewModel AutoInfracao { get; set; }
        public ProcessoAdministrativoViewModel ProcessoAdministrativo { get; set; }
        public EnderecoFiscalizacaoViewModel Endereco { get; set; }
        public IrregularidadeFiscalizadaViewModel IrregularidadeFiscalizada { get; set; }
        public PessoaFisicaViewModel Fiscal { get; set; }
        public ProcessoMotivoViewModel ProcessoMotivo { get; set; }
        public ProcessoMotivoViewModel ProcessoMotivoModalidade { get; set; }
        public ProcessoAIInstanciaJulgadoraViewModel ProcessoAIInstanciaJulgadora { get; set; }

        public List<ProcessoAIProcessoAdmDocumentoViewModel> Documentos { get; set; } = new List<ProcessoAIProcessoAdmDocumentoViewModel>();
        public List<ProcessoAIJulgamentoViewModel> Julgamentos { get; set; } = new List<ProcessoAIJulgamentoViewModel>();
        public List<ProcessoAIConfissaoDividaViewModel> ConfissoesDeDivida { get; set; } = new List<ProcessoAIConfissaoDividaViewModel>();
        public List<ProcessoAIRecursoViewModel> Recursos { get; set; } = new List<ProcessoAIRecursoViewModel>();

        public List<ProcessoAIRecursoViewModel> RecursosComSituacao(ESituacaoProcessoAIRecurso situacaoValorID) => Recursos.Where(r => r.SituacaoValorID == situacaoValorID).ToList();
        public List<ProcessoAIJulgamentoViewModel> JulgamentosComSituacao(ESituacaoProcessoAIJulgamento situacao) => Julgamentos.Where(x => x.SituacaoValorID == situacao).ToList();
        public List<ProcessoAIConfissaoDividaViewModel> ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida situacao) => ConfissoesDeDivida.Where(x => x.SituacaoValorID == situacao).ToList();
    }
}