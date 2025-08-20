namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using System;
    using static System.DateTime;

    public class DividaAtivaCADINHistorico : BaseEntity
    {
        public DividaAtivaCADINHistorico() { }

        public DividaAtivaCADINHistorico(EAcaoDividaAtivaCADIN acaoValorID, ETipoDataCADIN tipoDataValorID, DateTime data, string justificativa, int usuarioID)
        {
            AcaoValorID = acaoValorID;
            TipoDataValorID = tipoDataValorID;
            Data = data;
            Justificativa = justificativa;
            DataCadastro = Now;
            UsuarioID = usuarioID;
        }

        public DividaAtivaCADINHistorico(EAcaoDividaAtivaCADIN acaoValorID, ETipoDataCADIN tipoDataValorID, DateTime data, int usuarioID)
        {
            AcaoValorID = acaoValorID;
            TipoDataValorID = tipoDataValorID;
            Data = data;
            DataCadastro = Now;
            UsuarioID = usuarioID;
        }

        public int DividaAtivaCADINHistoricoID { get; set; }
        public int DividaAtivaCADINID { get; set; }
        public EAcaoDividaAtivaCADIN AcaoValorID { get; set; }
        public ETipoDataCADIN? TipoDataValorID { get; set; }
        public DateTime? Data { get; set; }
        public string Justificativa { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioID { get; set; }

        public virtual DividaAtivaCADIN CADIN { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ação!");

            if (UsuarioID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal bool EstadoValidoAtualizarData(DividaAtivaCADINHistorico ultimoHistorico)
        {
            EstadoValidoAtualizarData(true);
            if (!EhValido) return false;

            if (ultimoHistorico != null && Data < ultimoHistorico.Data)
                AdicionarQuebraDeRegra($"A data de {TipoDataValorID.Descricao().ToLower()} do CADIN não poder ser menor que a data de {ultimoHistorico.TipoDataValorID.Descricao()} ({ultimoHistorico.Data.DateToStr()})!");

            return EhValido;
        }

        internal bool EstadoValidoAtualizarDataFisico()
        {
            EstadoValidoAtualizarData(false);
            return EhValido;
        }

        public bool HistoricoPodeSerDetalhado()
        {
            return !string.IsNullOrWhiteSpace(Justificativa);
        }

        private void EstadoValidoAtualizarData(bool validarJustificativa)
        {
            EstadoValido();
            if (!EhValido) return;

            if (!TipoDataValorID.HasValue || TipoDataValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da data!");

            if (!Data.HasValue || Data == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data!");
            else if (Data > Today)
                AdicionarQuebraDeRegra("A data não pode ser futura!");

            if (validarJustificativa && string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
        }
    }
}