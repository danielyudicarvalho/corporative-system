namespace Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote.Visualizar
{
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations;
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using System.Collections.Generic;
    public class VisualizarProcessoAIDistribuicaoLoteViewModel
    {
        public int ProcessoAIDistribuicaoLoteID { get; set; }

        [Display(Name = "Tipo Distribuição:")]
        public ETipoDistribuicao TipoDistribuicaoValorID { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int ProcessoAIInstanciaJulgadoraID { get; set; }

        [Display(Name = "Nível Instância:")]
        public ENivelInstanciaProcesso NivelInstanciaValorID { get; set; }
        [Display(Name = "Situação Processo AI:")]
        public ESituacaoProcessoAutoInfracao SituacaoProcessoAIValorID { get; set; }
        public int? ProfissionalPessoaID { get; set; }
        public ESituacaoProcessoAIDistribuicaoLote SituacaoValorID { get; set; }

        [Display(Name = "Usuário Cadastro:")]
        public int UsuarioCadastroID { get; set; }
        [Display(Name = "Data Cadastro:")]
        public DateTime DataCadastro { get; set; }
        [Display(Name = "Usuário Atualização:")]
        public int? UsuarioAtualizacaoID { get; set; }
        [Display(Name = "Data Atualização:")]
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public string InstanciaJulgadora { get; set; }
        [Display(Name = "Conselheiro/Analista técnico:")]
        public string ProfissionalSistema { get; set; }

        [Display(Name = "Apenas os processos com instrução?")]
        public bool ProcessosComInstrucao { get; set; }


        public string LabelProfissional => TipoDistribuicaoValorID == ETipoDistribuicao.Relato ? "Conselheiros" : "Analistas Técnicos";

        public IList<VisualizarProcessoAIDistribuicaoLoteProfissionalViewModel> Profissionais { get; set; } = new List<VisualizarProcessoAIDistribuicaoLoteProfissionalViewModel>();
        public IList<VisualizarProcessoAIDistribuicaoLoteProcessoViewModel> Processos { get; set; } = new List<VisualizarProcessoAIDistribuicaoLoteProcessoViewModel>();


    }
}
