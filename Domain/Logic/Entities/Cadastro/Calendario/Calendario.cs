namespace Domain.Logic.Entities.Cadastro.Calendario
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using Estrutura;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class Calendario : BaseEntity
    {
        public Calendario() { }

        public Calendario(string descricao, DateTime dataInicio, DateTime dataFim, ETipoCalendario tipo, int usuarioID)
        {
            Descricao = descricao;
            DataInicio = dataInicio;
            DataFim = dataFim;
            TipoCalendarioValorID = tipo;
            SituacaoValorID = ESituacaoCalendario.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int CalendarioID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public ETipoCalendario TipoCalendarioValorID { get; set; }
        public ESituacaoCalendario SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<CalendarioPerfil> Perfis { get; set; } = new List<CalendarioPerfil>();
        public virtual ICollection<PessoaAtualizacaoCadastral> AtualizacoesCadastrais { get; set; } = new List<PessoaAtualizacaoCadastral>();
        public virtual ICollection<EstruturaBasica> EstruturasBasicasBasicas { get; set; } = new List<EstruturaBasica>();

        public IEnumerable<CalendarioPerfil> PerfisComSituacao(ESituacaoCalendario situacao) => Perfis.Where(x => x.SituacaoValorID == situacao);

        public IEnumerable<CalendarioPerfil> ObterPerfisAtivos()
        {
            return PerfisComSituacao(ESituacaoCalendario.ATIVO);
        }

        public bool PodeEditarOuCancelar()
        {
            return EstaVigente() && SituacaoValorID != ESituacaoCalendario.CANCELADO;
        }

        public bool EstaVigente()
        {
            return DataInicio <= Today && DataFim >= Today;
        }

        internal void VerificaSeEstaVigente()
        {
            if (EstaVigente()) return;

            AdicionarQuebraDeRegra($"O Calendário {Descricao} não está vigente!");
        }

        internal void VerificaSeEstaComASituacao(ESituacaoCalendario situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O Calendário não está {situacao.Descricao()}!");
        }

        internal void VerificaSeNaoEstaComASituacao(ESituacaoCalendario situacao)
        {
            if (SituacaoValorID != situacao) return;

            AdicionarQuebraDeRegra($"O Calendário está {situacao.Descricao()}!");
        }

        internal void VerificaSeEhDoTipo(ETipoCalendario[] tiposCalendario)
        {
            if (tiposCalendario.Contains(TipoCalendarioValorID)) return;

            AdicionarQuebraDeRegra($"O Calendário não é do tipo {string.Join(",  ",tiposCalendario.Select(x=>x.Descricao()))}!");
        }

        internal void VerificaSeEhDoTipo(ETipoCalendario tipoCalendario)
        {
            if (TipoCalendarioValorID == tipoCalendario) return;

            AdicionarQuebraDeRegra($"O Calendário não é do tipo {tipoCalendario.Descricao()}!");
        }

        internal void VerificaSePerfilJaFoiAdicionado(int perfilID)
        {
            if(PerfisComSituacao(ESituacaoCalendario.ATIVO).Any(x=>x.PerfilID == perfilID))
                AdicionarQuebraDeRegra("O perfil já foi adicionado!");
        }

        internal void AdicionarPerfil(int perfilID, int metodoID, int usuarioID)
        {
            VerificaSePerfilJaFoiAdicionado(perfilID);

            if(!EhValido) return;

            var perfil = new CalendarioPerfil(perfilID,metodoID,usuarioID);
            if (perfil.EstadoValido())
                Perfis.Add(perfil);
            else
                AdicionarQuebrasDeRegra(perfil.ObterMensagens());
        }

        internal void VerificaSePodeEditar()
        {
            VerificaSeEstaVigente();

            VerificaSeNaoEstaComASituacao(ESituacaoCalendario.CANCELADO);

            if(EstruturasBasicasBasicas.Any(x=>x.SituacaoValorID == ESituacaoEstruturaBasica.ATIVO))
                AdicionarQuebraDeRegra($"O Calendário {Descricao} não pode ser editado pois está sendo utilizado na Estrutura Básica!");

            if (AtualizacoesCadastrais.Any(x => x.SituacaoValorID == ESituacaoAtualizacaoCadastral.ATIVO))
                AdicionarQuebraDeRegra($"O Calendário {Descricao} não pode ser editado pois já foi utilizado na atualização cadastral!");

        }

        internal void VerificaSePodeCancelar()
        {
            VerificaSeEstaVigente();

            VerificaSeNaoEstaComASituacao(ESituacaoCalendario.CANCELADO);

            if (EstruturasBasicasBasicas.Any(x => x.SituacaoValorID == ESituacaoEstruturaBasica.ATIVO))
                AdicionarQuebraDeRegra($"O Calendário {Descricao} não pode ser cancelado pois está sendo utilizado na Estrutura Básica, caso deseje cancelar é necessário efetuar primeiramente o cancelamento da estrutura básica!");
        }

        internal void Editar(Calendario calendario, int usuarioID)
        {
            VerificaSePodeEditar();

            if (!EhValido) return;

            DataInicio = calendario.DataInicio;
            DataFim = calendario.DataFim;
            TipoCalendarioValorID = calendario.TipoCalendarioValorID;
            Descricao = calendario.Descricao;

            EditarPerfis(calendario, usuarioID);
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void Cancelar( int usuarioID)
        {
            VerificaSePodeCancelar();

            if (!EhValido) return;

            SituacaoValorID = ESituacaoCalendario.CANCELADO;
            foreach (var perfil in ObterPerfisAtivos())
                perfil.Cancelar(usuarioID);

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a Descrição!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Início!");

            if (DataFim == MinValue)
                AdicionarQuebraDeRegra("Informe a Data Final!");

            if (DataInicio > DataFim)
                AdicionarQuebraDeRegra("A Data de Início deve ser menor ou igual a Final!");

            if (TipoCalendarioValorID <= 0)
                AdicionarQuebraDeRegra("Informe o Tipo do Calendário!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (TipoCalendarioValorID ==ETipoCalendario.Atualização_Cadastral && !PerfisComSituacao(ESituacaoCalendario.ATIVO).Any())
                AdicionarQuebraDeRegra("Informe ao menos um perfil!");

            return EhValido;
        }

        public override string ToString()
        {
            return $"{TipoCalendarioValorID.Descricao()} {DataInicio.ToShortDateString()} a {DataFim.ToShortDateString()}.";
        }

        private void EditarPerfis(Calendario calendario, int usuarioID)
        {
            foreach (var perfil in calendario.Perfis)
            {
                var perfilBD = PerfisComSituacao(ESituacaoCalendario.ATIVO)
                    .FirstOrDefault(x => x.PerfilID == perfil.PerfilID);

                if (perfilBD?.MetodoID == perfil.MetodoID) continue;

                perfilBD?.Cancelar(usuarioID);

                AdicionarPerfil(perfil.PerfilID, perfil.MetodoID, usuarioID);
            }

            foreach (var perfilBD in PerfisComSituacao(ESituacaoCalendario.ATIVO)
                .Where(x => calendario.Perfis.All(t => t.PerfilID != x.PerfilID)))
                perfilBD.Cancelar(usuarioID);
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}