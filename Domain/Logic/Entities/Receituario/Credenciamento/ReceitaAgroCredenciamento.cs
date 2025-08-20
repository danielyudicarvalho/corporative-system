namespace Domain.Logic.Entities.Receituario.Credenciamento
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ReceitaAgroCredenciamento : BaseEntity
    {
        public const string UrlWbsTransmitirReceitaAgronomica = "TransmitirReceitaAgronomica";
        public const string UrlWbsConsultarReceitaAgronomica = "ConsultarReceitaAgronomica";

        public ReceitaAgroCredenciamento() { }

        public ReceitaAgroCredenciamento(int usuarioID)
        {
            SituacaoValorID = ESituacaoReceitaAgroCredenciamento.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ReceitaAgroCredenciamentoID { get; set; }
        public int UsuarioWbsID { get; set; }
        public ESituacaoReceitaAgroCredenciamento SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual UsuarioWbs UsuarioWbs { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReceitaAgroCredenciamentoProfissional> Profissionais { get; set; } = new List<ReceitaAgroCredenciamentoProfissional>();

        public IEnumerable<ReceitaAgroCredenciamentoProfissional> ProfissionaisAtivos => Profissionais.Where(p => p.SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO);
        public IEnumerable<ReceitaAgroCredenciamentoProfissional> ProfissionaisAguardandoAprovacao => Profissionais.Where(p => p.SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO);

        public bool PodeSerCancelado => SituacaoValorID == ESituacaoReceitaAgroCredenciamento.ATIVO;
        public bool PodeSerAtivado => SituacaoValorID == ESituacaoReceitaAgroCredenciamento.CANCELADO;

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");
            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de Cadastro não informado!");
            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de Cadastro não informado!");
            if (UsuarioWbs == null)
                AdicionarQuebraDeRegra("Usuário Wbs não informado!");

            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReceitaAgroCredenciamento situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O credenciado está {SituacaoValorID.Descricao()}!");
        }

        internal bool ProfissionalPossuiSolicitacaoAguardandoAutorizacao(int profissionalID)
        {
            return Profissionais.Any(p => p.ProfissionalSistemaID == profissionalID && p.SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO);
        }

        internal void ValidarParaAutorizacaoProfissional(int profissionalID)
        {
            if (!ProfissionalPossuiSolicitacaoAguardandoAutorizacao(profissionalID))
                AdicionarQuebraDeRegra("Profissional não possui solicitação aguardando autorização!");

            VerificaSeEstaComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO);
        }

        internal void VerificaSePodeSerCancelado(UsuarioLogado usuarioLogado)
        {
            if (!PodeSerCancelado)
            {
                AdicionarQuebraDeRegra($"O credenciado {UsuarioWbs.Pessoa.Nome} já foi cancelado!");
                return;
            }

            if (usuarioLogado.EhFuncionarioDoCrea) return;

            AdicionarQuebraDeRegra("Somente os funcionários do CREA-MS podem realizar cancelamento!");
        }

        internal void Cancelar(int usuarioID)
        {
            if (!PodeSerCancelado) return;

            SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;

            foreach (var usuarioWbsUrl in UsuarioWbs.Urls.Where(u => new[] { UrlWbsConsultarReceitaAgronomica, UrlWbsTransmitirReceitaAgronomica }.Contains(u.Url))) usuarioWbsUrl.Cancelar(usuarioID);
            foreach (var profissional in Profissionais.Where(p => new[] { ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO, ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO }.Contains(p.SituacaoValorID))) profissional.Desvincular(usuarioID);
        }

        internal void VerificaSePodeSerAtivado(UsuarioLogado usuarioLogado)
        {
            if (!PodeSerAtivado)
            {
                AdicionarQuebraDeRegra($"O credenciado {UsuarioWbs.Pessoa.Nome} já foi ativado!");
                return;
            }

            if (usuarioLogado.EhFuncionarioDoCrea) return;

            AdicionarQuebraDeRegra("Somente os funcionários do CREA-MS podem realizar ativação!");
        }

        internal void Ativar(int usuarioID)
        {
            if (!PodeSerAtivado) return;

            SituacaoValorID = ESituacaoReceitaAgroCredenciamento.ATIVO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void VerificaSePodeSerVisualizado(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado.EhFuncionarioDoCrea || UsuarioWbs.PessoaID == (usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID)) return;

            AdicionarQuebraDeRegra($"O credenciado {UsuarioWbs.Pessoa.Nome} não pode ser visualizado pelo usuário {usuarioLogado.Nome}!");
        }

        internal void VerificaSePodeDesvincularProfissional(int receitaAgroCredenciamentoProfissionalID, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeDesvincularVincularProfissional(usuarioLogado, "desvincular profissionais do");
            if (!EhValido) return;

            var receitaAgroCredenciamentoProfissional = Profissionais.FirstOrDefault(p => p.ReceitaAgroCredenciamentoProfissionalID == receitaAgroCredenciamentoProfissionalID);
            if (receitaAgroCredenciamentoProfissional == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o profissional!");
                return;
            }

            receitaAgroCredenciamentoProfissional.VerificaSePodeSerDesviculado();
            if (receitaAgroCredenciamentoProfissional.EhValido) return;

            EhValido = false;
            AdicionarMensagens(receitaAgroCredenciamentoProfissional.ObterMensagens());
        }

        public ReceitaAgroCredenciamentoProfissional ObterProfissionalPorID(int receitaAgroCredenciamentoProfissionalID)
        {
            return Profissionais.FirstOrDefault(p => p.ReceitaAgroCredenciamentoProfissionalID == receitaAgroCredenciamentoProfissionalID);
        }

        public void Autorizar(int profissionalID, bool autoriza)
        {
            ValidarParaAutorizacaoProfissional(profissionalID);

            if (!EhValido) return;

            var solicitacao = Profissionais.First(p => p.ProfissionalSistemaID == profissionalID && p.SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO);

            solicitacao.Autorizar(autoriza);
            EhValido = solicitacao.EhValido;
            AdicionarMensagens(solicitacao.ObterMensagens());
        }

        internal void VerificaSePodeVincularProfissional(ReceitaAgroCredenciamentoProfissional receitaAgroCredenciamentoProfissional, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeDesvincularVincularProfissional(usuarioLogado, "vincular profissionais ao");
            if (!EhValido) return;

            if (receitaAgroCredenciamentoProfissional.ProfissionalSistema == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Profissional do Sistema!");
                return;
            }

            var profissionalVinculadoAtivoOuAguardandoAprovacao = Profissionais.FirstOrDefault(p => p.ProfissionalSistemaID == receitaAgroCredenciamentoProfissional.ProfissionalSistemaID && new[] { ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO, ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO }.Contains(p.SituacaoValorID));
            if (profissionalVinculadoAtivoOuAguardandoAprovacao != null)
            {
                AdicionarQuebraDeRegra($"O profissional {profissionalVinculadoAtivoOuAguardandoAprovacao.ProfissionalSistema.Nome} já foi vinculado e está {profissionalVinculadoAtivoOuAguardandoAprovacao.SituacaoValorID.Descricao()}!");
                return;
            }

            receitaAgroCredenciamentoProfissional.ProfissionalSistema.VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);
            if (!receitaAgroCredenciamentoProfissional.ProfissionalSistema.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(receitaAgroCredenciamentoProfissional.ProfissionalSistema.ObterMensagens());
                return;
            }

            receitaAgroCredenciamentoProfissional.ProfissionalSistema.VerificaSePossuiTitulosOuMandadoDeSegurancaValidosQueEmitemRA();
            if (!receitaAgroCredenciamentoProfissional.ProfissionalSistema.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(receitaAgroCredenciamentoProfissional.ProfissionalSistema.ObterMensagens());
                return;
            }

            receitaAgroCredenciamentoProfissional.ProfissionalSistema.VerificaSePossuiUsuarioAtivoDeProfissional();
            if (receitaAgroCredenciamentoProfissional.ProfissionalSistema.EhValido) return;

            EhValido = false;
            AdicionarMensagens(receitaAgroCredenciamentoProfissional.ProfissionalSistema.ObterMensagens());
        }

        internal void VincularProfissional(ReceitaAgroCredenciamentoProfissional receitaAgroCredenciamentoProfissional, int usuarioID)
        {
            receitaAgroCredenciamentoProfissional.ReceitaAgroCredenciamento = this;
            receitaAgroCredenciamentoProfissional.SituacaoValorID = ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO;
            receitaAgroCredenciamentoProfissional.DataCadastro = Now;
            receitaAgroCredenciamentoProfissional.UsuarioCadastroID = usuarioID;
            receitaAgroCredenciamentoProfissional.EstadoValido();

            if (receitaAgroCredenciamentoProfissional.EhValido)
                Profissionais.Add(receitaAgroCredenciamentoProfissional);
            else
            {
                EhValido = false;
                AdicionarMensagens(receitaAgroCredenciamentoProfissional.ObterMensagens());
            }
        }

        internal void VincularProfissionalQuandoEleMesmoEOCredenciado(ProfissionalSistema profissional, int usuarioID)
        {
            if (UsuarioWbs == null || UsuarioWbs.PessoaID != profissional.PessoaID) return;

            var profissionalCredenciamento = new ReceitaAgroCredenciamentoProfissional(profissional.PessoaID, usuarioID)
            {
                SituacaoValorID = ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO,
                DataAtivacaoRejeicao = Now
            };

            if (profissionalCredenciamento.EstadoValido())
                Profissionais = new List<ReceitaAgroCredenciamentoProfissional> { profissionalCredenciamento };
            else
            {
                AdicionarMensagens(profissionalCredenciamento.ObterMensagens());
                EhValido = false;
            }
        }

        private void VerificaSePodeDesvincularVincularProfissional(UsuarioLogado usuarioLogado, string desvincularVincular)
        {
            VerificaSeEstaComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO);
            if (!EhValido) return;

            if (usuarioLogado.EhFuncionarioDoCrea || (usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID) == UsuarioWbs.PessoaID) return;

            AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não pode {desvincularVincular} credenciado {UsuarioWbs.Pessoa.Nome}!");
        }

        internal ReceitaAgroCredenciamentoProfissional ObterProfissionalAtivoPorCpf(string cpf)
        {
            return ProfissionaisAtivos.FirstOrDefault(p => p.ProfissionalSistema.Cpf == cpf);
        }

        internal void VerificaSeProfissionalPodeTransmitirReceita(string cpfProfissional, string nomeProfissional)
        {
            var profissional = ObterProfissionalAtivoPorCpf(cpfProfissional);
            if (profissional != null) return;

            AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado);
        }
    }
}