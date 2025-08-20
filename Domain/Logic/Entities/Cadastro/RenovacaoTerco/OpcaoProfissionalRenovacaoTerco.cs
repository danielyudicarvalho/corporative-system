namespace Domain.Logic.Entities.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using PF.Profissional;
    using System;
    using static System.DateTime;

    public class OpcaoProfissionalRenovacaoTerco : BaseEntity
    {
        public OpcaoProfissionalRenovacaoTerco() { }

        public OpcaoProfissionalRenovacaoTerco(CalendarioRenovacaoTerco calendario, ETipoNaoOptouRenovacaoTerco naoOptouValorID, int profissionalSistemaID)
        {
            Calendario = calendario;
            CalendarioRenovacaoTercoID = calendario.CalendarioRenovacaoTercoID;
            ProfissionalSistemaID = profissionalSistemaID;
            NaoOptouValorID = naoOptouValorID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoOpcaoRenovacaoTerco.ATIVO;
        }

        public OpcaoProfissionalRenovacaoTerco(CalendarioRenovacaoTerco calendario, EntidadeClasseCalendarioRenovacaoTerco entidadeClasse, int profissionalSistemaID)
        {
            Calendario = calendario;
            CalendarioRenovacaoTercoID = calendario.CalendarioRenovacaoTercoID;
            ProfissionalSistemaID = profissionalSistemaID;
            EntidadeClasse = entidadeClasse;
            EntidadeClasseCalendarioRenovacaoTercoID = entidadeClasse?.EntidadeClasseCalendarioRenovacaoTercoID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoOpcaoRenovacaoTerco.ATIVO;
        }

        public OpcaoProfissionalRenovacaoTerco(CalendarioRenovacaoTerco calendario, ProfissionalTituloRenovacaoTerco titulo, int profissionalSistemaID)
        {
            Calendario = calendario;
            CalendarioRenovacaoTercoID = calendario.CalendarioRenovacaoTercoID;
            ProfissionalSistemaID = profissionalSistemaID;
            Titulo = titulo;
            ProfissionalTituloRenovacaoTercoID = titulo?.ProfissionalTituloRenovacaoTercoID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoOpcaoRenovacaoTerco.ATIVO;
        }

        public int OpcaoProfissionalRenovacaoTercoID { get; set; }
        public int CalendarioRenovacaoTercoID { get; set; }
        public int? ProfissionalTituloRenovacaoTercoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int? EntidadeClasseCalendarioRenovacaoTercoID { get; set; }
        public ETipoNaoOptouRenovacaoTerco? NaoOptouValorID { get; set; }
        public long ProtocoloID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ESituacaoOpcaoRenovacaoTerco SituacaoValorID { get; set; }

        public virtual CalendarioRenovacaoTerco Calendario { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual ProfissionalTituloRenovacaoTerco Titulo { get; set; }
        public virtual EntidadeClasseCalendarioRenovacaoTerco EntidadeClasse { get; set; }
        public virtual Protocolo Protocolo { get; set; }

        public override bool EstadoValido()
        {
            if (Calendario == null)
                AdicionarQuebraDeRegra("Obrigatório informar o calendário!");
            else
            {
                Calendario.VerificaSePodeSerUtilizado();
                if (!Calendario.EhValido) AdicionarQuebrasDeRegra(Calendario.ObterMensagens());
            }

            if (ProfissionalSistemaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o profissional do sistema!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void EstadoValidoNaoOptar()
        {
            EstadoValido();
            if (!EhValido) return;

            if (!NaoOptouValorID.HasValue || NaoOptouValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da não opção!");
            else
            {
                switch (Calendario.TipoOpcaoValorID)
                {
                    case ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO:
                        if (NaoOptouValorID != ETipoNaoOptouRenovacaoTerco.Título)
                            AdicionarQuebraDeRegra($"A não opção deve ser do tipo {ETipoNaoOptouRenovacaoTerco.Título.Descricao()}!");

                        if (ProfissionalTituloRenovacaoTercoID.HasValue)
                            AdicionarQuebraDeRegra("Quando a não opção for informada, o título não pode ser informado!");
                        break;
                    case ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE:
                        if (NaoOptouValorID != ETipoNaoOptouRenovacaoTerco.Entidade_de_Classe)
                            AdicionarQuebraDeRegra($"A não opção deve ser do tipo {ETipoNaoOptouRenovacaoTerco.Entidade_de_Classe.Descricao()}");

                        if (EntidadeClasseCalendarioRenovacaoTercoID.HasValue)
                            AdicionarQuebraDeRegra("Quando a não opção for informada, a entidade de classe não pode ser informada!");
                        break;
                }
            }
        }

        internal void EstadoValidoEntidadeClasse()
        {
            EstadoValido();
            if (!EhValido) return;

            if (EntidadeClasse == null)
                AdicionarQuebraDeRegra("Obrigatório informar a entidade de classe!");
            else
            {
                EntidadeClasse.VerificaSeEstaComSituacao(ESituacaoEntidadeClasseCalendarioRenovacaoTerco.ATIVA);
                if (!EntidadeClasse.EhValido) AdicionarQuebrasDeRegra(EntidadeClasse.ObterMensagens());
            }
        }

        internal void EstadoValidoTitulo()
        {
            EstadoValido();
            if (!EhValido) return;

            if (Titulo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o título!");
        }

        internal void VerificaSePodeSerAlterada(int profissionalSistemaID)
        {
            if (ProfissionalSistemaID != profissionalSistemaID)
                AdicionarQuebraDeRegra("A opção do terço não pode ser alterada, pois não pertence ao profissional logado!");

            if (SituacaoValorID != ESituacaoOpcaoRenovacaoTerco.ATIVO)
                AdicionarQuebraDeRegra("A opção informada não está mais válida!");

            if (!Calendario.PodeEditar)
                AdicionarQuebraDeRegra("A opção do terço não pode ser alterada, pois o calendário esta fechado!");
        }

        internal void Cancelar()
        {
            DataAtualizacao = Now;
            SituacaoValorID = ESituacaoOpcaoRenovacaoTerco.CANCELADO;
        }
    }
}