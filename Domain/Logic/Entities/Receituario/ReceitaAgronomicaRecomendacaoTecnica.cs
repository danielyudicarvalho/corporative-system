namespace Domain.Logic.Entities.Receituario
{
    using Architecture;
    using Externa;
    public class ReceitaAgronomicaRecomendacaoTecnica : BaseEntity
    {
        public ReceitaAgronomicaRecomendacaoTecnica() {}

        public ReceitaAgronomicaRecomendacaoTecnica(ReceitaAgroExternaRecomendacaoTecnica receitaAgroExterna)
        {
            DiagnosticoIDIAGRO = receitaAgroExterna.DiagnosticoIDIAGRO;
            ProdutoIDIAGRO = receitaAgroExterna.ProdutoIDIAGRO;
            ClasseAgronomicaIDIAGRO = receitaAgroExterna.ClasseAgronomicaIDIAGRO;
            ModalidadeIDIAGRO = receitaAgroExterna.ModalidadeIDIAGRO;
            AreaTratar = receitaAgroExterna.AreaTratar;
            NumeroAplicacao = receitaAgroExterna.NumeroAplicacao;
            EpocaAplicacao = receitaAgroExterna.EpocaAplicacao;
            QuantidadeTotal = receitaAgroExterna.QuantidadeTotal;
            IntervaloSeguranca = receitaAgroExterna.IntervaloSeguranca;
            Observacao = receitaAgroExterna.Observacao;
            Dose = receitaAgroExterna.Dose;
            VolumeCalda = receitaAgroExterna.VolumeCalda;
            InstrucoesAplicacaoAerea = receitaAgroExterna.InstrucoesAplicacaoAerea;
            NomePopularDiagnostico = receitaAgroExterna.NomePopularDiagnostico;

            UnidadeMedidaDoseID = receitaAgroExterna.UnidadeMedidaDoseID;
            UnidadeMedidaVolumeCaladaID = receitaAgroExterna.UnidadeMedidaVolumeCaldaID;
            UnidadeMedidaTotalID = receitaAgroExterna.UnidadeMedidaTotalID;

            DiagnosticoDescricao = receitaAgroExterna.DiagnosticoDescricao;
            ProdutoDescricao = receitaAgroExterna.ProdutoDescricao;
            ClasseAgronomicaDescricao = receitaAgroExterna.ClasseAgronomicaDescricao;
            ClasseToxicologicaDescricao = receitaAgroExterna.ClasseToxicologicaDescricao;
            ClasseToxicologicaIDIAGRO = receitaAgroExterna.ClasseToxicologicaIDIAGRO;
            ModalidadeDescricao = receitaAgroExterna.ModalidadeDescricao;

        }

        public int RecomendacaoTecnicaID { get; set; }
        public int ReceitaAgronomicaID { get; set; }
        public int? CodigoDiagnosticoIagroID { get; set; }
        public int? CodigoProdutoIagroID { get; set; }
        public int? CodigoClasseIagroID { get; set; }
        public int? CodigoClasseToxicologicaIagroID { get; set; }
        public int? ModalidadeAplicacaoID { get; set; }
        public int? DiagnosticoIDIAGRO { get; set; }
        public string DiagnosticoDescricao { get; set; }
        public int? ProdutoIDIAGRO { get; set; }
        public string ProdutoDescricao { get; set; }
        public int? ClasseAgronomicaIDIAGRO { get; set; }
        public string ClasseAgronomicaDescricao { get; set; }
        public int? ClasseToxicologicaIDIAGRO { get; set; }
        public string ClasseToxicologicaDescricao { get; set; }
        public int? ModalidadeIDIAGRO { get; set; }
        public string ModalidadeDescricao { get; set; }
        public decimal AreaTratar { get; set; }
        public short NumeroAplicacao { get; set; }
        public string EpocaAplicacao { get; set; }
        public decimal QuantidadeTotal { get; set; }
        public short IntervaloSeguranca { get; set; }
        public string Observacao { get; set; }
        public decimal Dose { get; set; }
        public decimal VolumeCalda { get; set; }
        public string NomePopularDiagnostico { get; set; }
        public string InstrucoesAplicacaoAerea { get; set; }
        public int UnidadeMedidaDoseID { get; set; }
        public int UnidadeMedidaVolumeCaladaID { get; set; }
        public int? UnidadeMedidaTotalID { get; set; }

        public bool DeveExcluir { get; private set; }

        public virtual Diagnostico Diagnostico { get; set; }
        public virtual UnidadeMedidaAgrotoxico UnidadeMedidaDose { get; set; }
        public virtual UnidadeMedidaAgrotoxico UnidadeMedidaVolumeCalda { get; set; }
        public virtual UnidadeMedidaAgrotoxico UnidadeMedidaTotal { get; set; }

        public virtual ClasseAgronomica ClasseAgronomica { get; set; }
        public virtual ClasseToxicologica ClasseToxicologica { get; set; }
        public virtual ModalidadeAplicacao ModalidadeAplicacao { get; set; }
        public virtual ProdutoComercial ProdutoComercial { get; set; }
        public virtual ReceitaAgronomica ReceitaAgronomica { get; set; }



        internal void Excluir()
        {
            DeveExcluir = true;
        }

        public override bool EstadoValido()
        {
            if (!CodigoProdutoIagroID.HasValue && !ProdutoIDIAGRO.HasValue)
                AdicionarQuebraDeRegra("Informe o Produto comercial!");

            if(ProdutoIDIAGRO <=0)
                AdicionarQuebraDeRegra("Informe o Produto comercial!");

            if (AreaTratar <= 0)
                AdicionarQuebraDeRegra("Informe a área a tratar!");

            if (UnidadeMedidaDoseID == 0)
                AdicionarQuebraDeRegra("Informe a unidade de medida da Dose!");

            if (Dose <= 0)
                AdicionarQuebraDeRegra("Informe a Dose!");

            if (IntervaloSeguranca <= 0)
                AdicionarQuebraDeRegra("Informe o intervalo de segurança!");

            if (QuantidadeTotal <= 0)
                AdicionarQuebraDeRegra("Informe a quantidade total!");

            if (UnidadeMedidaVolumeCaladaID == 0)
                AdicionarQuebraDeRegra("Informe a unidade de medida do Volume de Calda!");

            if (VolumeCalda <= 0)
                AdicionarQuebraDeRegra("Informe o Volume de Calda!");

            if (!ClasseAgronomicaIDIAGRO.HasValue || ClasseAgronomicaIDIAGRO.Value == 0 || string.IsNullOrEmpty(ClasseAgronomicaDescricao))
                AdicionarQuebraDeRegra("Informe a Classe Agronômica!");

            if (!ClasseToxicologicaIDIAGRO.HasValue || ClasseToxicologicaIDIAGRO.Value == 0 || string.IsNullOrEmpty(ClasseToxicologicaDescricao))
                AdicionarQuebraDeRegra("Informe a Classe Toxicológica!");

            if (!ModalidadeAplicacaoID.HasValue && !ModalidadeIDIAGRO.HasValue)
                AdicionarQuebraDeRegra("Informe a Modalidade de Aplicação!");
            else
            {
                // se o webservice da iagro não retornar modadlidades, o usuário deverá preencher com modalidade do nosso cadastro
                if (ModalidadeAplicacaoID.HasValue && ModalidadeAplicacaoID.Value == 0)
                    AdicionarQuebraDeRegra("Informe a Modalidade de Aplicação!");

                if (ModalidadeIDIAGRO.HasValue && (ModalidadeIDIAGRO.Value == 0 || string.IsNullOrEmpty(ModalidadeDescricao)))
                    AdicionarQuebraDeRegra("Informe a Modalidade de Aplicação!");
            }
            if (string.IsNullOrEmpty(EpocaAplicacao))
                AdicionarQuebraDeRegra("Informe a época de aplicação!");

            if (string.IsNullOrEmpty(Observacao))
                AdicionarQuebraDeRegra("Informe a observação!");

            return EhValido;
        }
    }
}
