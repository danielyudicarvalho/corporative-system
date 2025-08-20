namespace Domain.Logic.Entities.Diaria.AlcadaAprovacao
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaAlcadaAprovacao : BaseEntity
    {
        public const int MenorNumeroOrdemAprovador = 1;

        public int DiariaAlcadaAprovacaoID { get; set; }
        public int AreaID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public ESituacaoDiariaAlcadaAprovacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Area Area { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DiariaAlcadaAprovacaoAprovador> Aprovadores { get; set; } = new List<DiariaAlcadaAprovacaoAprovador>();

        public IEnumerable<DiariaAlcadaAprovacaoAprovador> AprovadoresAtivos => Aprovadores.Where(a => a.SituacaoValorID == ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO);
        public IEnumerable<DiariaAlcadaAprovacaoAprovador> AprovadoresCancelados => Aprovadores.Where(a => a.SituacaoValorID == ESituacaoDiariaAlcadaAprovacaoAprovador.CANCELADO);


        public void VerificaSeEstaComSituacao(ESituacaoDiariaAlcadaAprovacao situacaoValorID)
        {
            if(SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A alçadas não está {situacaoValorID.Descricao()}!");

        }

        public override bool EstadoValido()
        {
            if (AreaID <= 0 || Area == null)
                AdicionarQuebraDeRegra("Obrigatório informar a área!");
            else
            {
                Area.VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
                if (!Area.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(Area.ObterMensagens());
                }
            }

            if (TipoParticipacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da participação!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            EstadoValidoAprovadores();
            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.ATIVA;
            Aprovadores.ToList().ForEach(a => a.ConfigurarCamposInsercao(usuarioID));
        }

        public override string ToString()
        {
            return $"{Area} - {TipoParticipacaoValorID.Descricao()}";
        }

        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void EstadoValidoAprovadores()
        {
            if (!AprovadoresAtivos.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um aprovador!");
                return;
            }

            if (AprovadoresAtivos.Min(a => a.Ordem) != MenorNumeroOrdemAprovador)
                AdicionarQuebraDeRegra($"A ordem inicial deve ser {MenorNumeroOrdemAprovador}!");

            var aprovadoresDuplicadosPorCargoArea = AprovadoresAtivos.GroupBy(a => new { a.AreaID, a.CargoID }).ToList();
            if (aprovadoresDuplicadosPorCargoArea.Any(a => a.Count() > 1))
            {
                AdicionarQuebraDeRegra($"Os aprovadores '{string.Join(", ", aprovadoresDuplicadosPorCargoArea.Select(a => $"{a.First().Area} - {a.First().Cargo.Nome}"))}' estão duplicados!");
                return;
            }

            if (AprovadoresAtivos.GroupBy(a => a.Ordem).Any(a => a.Count() > 1))
            {
                AdicionarQuebraDeRegra("A ordem dos aprovadores está duplicada!");
                return;
            }

            foreach (var aprovador in AprovadoresAtivos.OrderBy(a => a.Ordem))
            {
                var aprovadorAnterior = AprovadoresAtivos.LastOrDefault(a => a.Ordem < aprovador.Ordem);
                if (aprovadorAnterior != null && aprovador.Ordem - aprovadorAnterior.Ordem != 1)
                {
                    AdicionarQuebraDeRegra($"A ordem do aprovador {aprovador} para o {aprovadorAnterior} deve ser sequencial!");
                    continue;
                }

                aprovador.EstadoValido();
                if (aprovador.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(aprovador.ObterMensagens());
            }
        }
    }
}