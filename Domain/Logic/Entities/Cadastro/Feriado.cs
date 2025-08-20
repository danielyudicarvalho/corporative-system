namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Feriado : BaseEntity
    {
        public int FeriadoID { get; set; }
        public EFeriado TipoFeriadoValorID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int? Dia { get; set; }
        public EMes? Mes { get; set; }
        public DateTime DataCadastro { get; set; }
        public string Nome { get; set; }
        public string Observacao { get; set; }

        public virtual ICollection<FeriadoAno> FeriadosAno { get; set; } = new List<FeriadoAno>();

        public bool EhPontoFacultativoOuSemExpediente => new[] { EFeriado.PONTO_FACULTATIVO, EFeriado.SEM_EXPEDIENTE }.Contains(TipoFeriadoValorID);

        internal void CancelarFeriadoAno(int feriadoAnoID, int usuarioID)
        {
            var feriadoAno = FeriadosAno.FirstOrDefault(f => f.FeriadoAnoID == feriadoAnoID);
            if (feriadoAno == null)
            {
                AdicionarQuebraDeRegra("Nõ foi possível localizar o feriado!");
                return;
            }

            feriadoAno.Cancelar(usuarioID);
            if (feriadoAno.EhValido) return;

            AdicionarQuebrasDeRegra(feriadoAno.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return Nome;
        }

        internal void VerificaSePodeSerUtilizadoParaAdicionarFeriadoOuPontoFacultativo()
        {
            VerificaSeEstaComsituacao(ESituacao.ATIVO);
            if (!EhValido) return;

            if (!Mes.HasValue && !Dia.HasValue) return;

            AdicionarQuebraDeRegra($"O feriado {Nome} possui mês e dia preenchidos!");
        }

        internal void AdicionarFeriadoAno(DateTime data, string justificativa, int usuarioID)
        {
            if (FeriadosAno.Any(f => f.ObterData().Date == data.Date && f.SituacaoValorID == ESituacaoFeriadoAno.ATIVO))
            {
                AdicionarQuebraDeRegra($"O {(EhPontoFacultativoOuSemExpediente ? "ponto facultativo" : "feriado")} já possui o dia {data.ToShortDateString()} informado!");
                return;
            }

            var feriadoAno = new FeriadoAno(data, justificativa, usuarioID);
            if (feriadoAno.EstadoValido())
            {
                FeriadosAno.Add(feriadoAno);
                return;
            }

            AdicionarQuebrasDeRegra(feriadoAno.ObterMensagens());
        }

        private void VerificaSeEstaComsituacao(ESituacao situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O feriado {Nome} não está {situacaoValorID.Descricao()}!");
        }
    }
}