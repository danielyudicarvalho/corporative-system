namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using PJ;
    using RenovacaoTerco;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class ProfissionalSistemaConselheiro : BaseEntity
    {
        public ProfissionalSistemaConselheiro() { }

        public ProfissionalSistemaConselheiro(ProfissionalSistemaConselheiro conselheiro, ProfissionalSistema profissional, int usuarioID)
        {
            Profissional = profissional;
            ProfissionalSistemaID = profissional.PessoaID;

            CalendarioRenovacaoTerco = conselheiro.CalendarioRenovacaoTerco;
            CalendarioRenovacaoTercoID = conselheiro.CalendarioRenovacaoTerco.CalendarioRenovacaoTercoID;
            PessoaJuridica = conselheiro.PessoaJuridica;
            CNPJ = conselheiro.PessoaJuridica.CpfCnpj;
            TipoEmpresaValorID = conselheiro.PessoaJuridica.TipoEmpresaValorID;
            Nome = conselheiro.PessoaJuridica.Nome;
            RazaoSocial = conselheiro.PessoaJuridica.RazaoSocial;
            PessoaJuridicaID = conselheiro.PessoaJuridica.PessoaID;
            DataInicioMandato = conselheiro.DataInicioMandato;
            AreaID = conselheiro.AreaID;
            ModalidadeCursoValorID = conselheiro.ModalidadeCursoValorID;

            SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public ProfissionalSistemaConselheiro(ProfissionalSistemaConselheiro conselheiro, ProfissionalSistema profissional, DateTime dataInicioMandato, int usuarioID)
        {
            Profissional = profissional;
            ProfissionalSistemaID = profissional.PessoaID;
            DataInicioMandato = dataInicioMandato;

            ConselheiroOrigem = conselheiro;
            ProfissionalSistemaConselheiroOrigemID = conselheiro.ProfissionalSistemaConselheiroID;
            CalendarioRenovacaoTerco = conselheiro.CalendarioRenovacaoTerco;
            CalendarioRenovacaoTercoID = CalendarioRenovacaoTerco.CalendarioRenovacaoTercoID;
            PessoaJuridicaID = conselheiro.PessoaJuridicaID;
            PessoaJuridica = conselheiro.PessoaJuridica;
            CNPJ = conselheiro.CNPJ;
            TipoEmpresaValorID = conselheiro.TipoEmpresaValorID;
            Nome = conselheiro.Nome;
            RazaoSocial = conselheiro.RazaoSocial;
            AreaID = conselheiro.AreaID;
            ModalidadeCursoValorID = conselheiro.ModalidadeCursoValorID;
            SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ProfissionalSistemaConselheiroID { get; set; }
        public int? ProfissionalSistemaConselheiroOrigemID { get; set; }
        public int? ProfissionalSistemaConselheiroEfetivoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int CalendarioRenovacaoTercoID { get; set; }
        public int AreaID { get; set; }
        public EModalidadeCurso ModalidadeCursoValorID { get; set; }
        public ESituacaoProfissionalSistemaConselheiro SituacaoValorID { get; set; }
        public int PessoaJuridicaID { get; set; }
        public ETipoEmpresa TipoEmpresaValorID { get; set; }
        public string CNPJ { get; set; }
        public string Nome { get; set; }
        public string RazaoSocial { get; set; }
        public DateTime DataInicioMandato { get; set; }
        public DateTime? DataFinalMandato { get; set; }
        public int? MotivoID { get; set; }
        public string Justificativa { get; set; }
        public int? ProfissionalSistemaConselheiroLicenciamentoValidoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual Area Area { get; set; }
        public virtual PessoaJuridica PessoaJuridica { get; set; }
        public virtual ProfissionalSistemaConselheiro ConselheiroEfetivo { get; set; }
        public virtual ProfissionalSistemaConselheiro ConselheiroOrigem { get; set; }
        public virtual CalendarioRenovacaoTerco CalendarioRenovacaoTerco { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Motivo Motivo { get; set; }
        public virtual ProfissionalSistemaConselheiroLicenciamento LicenciamentoValido { get; set; }

        public virtual ICollection<ProfissionalSistemaConselheiro> SuplentesEfetivados { get; set; } = new List<ProfissionalSistemaConselheiro>();
        public virtual ICollection<ProfissionalSistemaConselheiro> Suplentes { get; set; } = new List<ProfissionalSistemaConselheiro>();
        public virtual ICollection<ProfissionalSistemaConselheiroLicenciamento> Licenciamentos { get; set; } = new List<ProfissionalSistemaConselheiroLicenciamento>();
        public virtual ICollection<HistoricoRelato> HistoricoRelatosAguardandoValidacao { get; set; } = new List<HistoricoRelato>();

        public IEnumerable<ProfissionalSistemaConselheiro> SuplentesAtivos => SuplentesComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO);

        public IEnumerable<ProfissionalSistemaConselheiro> SuplentesComSituacao(
            ESituacaoProfissionalSistemaConselheiro situacao) => Suplentes.Where(x => x.SituacaoValorID == situacao);

        public bool EhEfetivo => !ProfissionalSistemaConselheiroEfetivoID.HasValue;
        internal bool PossuiSuplenteAtivo()
        {
            return SuplentesAtivos.Any();
        }      

        internal bool PossuiSuplenteValido()
        {
            return SuplentesComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).Any() ||
                   SuplentesComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO).Any();
        }

        public bool PeriodoDoMandatoEstaValido()
        {
            return CalendarioRenovacaoTerco.DataFimMandato >= Today;
        }

        public bool PodeCadastrarSuplente()
        {
            return SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO
                   && PeriodoDoMandatoEstaValido()
                   && !PossuiSuplenteValido()
                   && !ProfissionalSistemaConselheiroEfetivoID.HasValue;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoProfissionalSistemaConselheiro situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O Conselheiro não está com a situação {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSePodeInformarConselheiroSuplente()
        {
            if (ProfissionalSistemaConselheiroEfetivoID.HasValue)
                AdicionarQuebraDeRegra("Conselheiro Suplente não pode ter suplente!");

            VerificaSeEstaComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO);

            if (!PeriodoDoMandatoEstaValido())
                AdicionarQuebraDeRegra($"O mandato do {Profissional?.Nome} encerrou em {CalendarioRenovacaoTerco.DataFimMandato.DateToStr()}!");

            if (PossuiSuplenteAtivo())
                AdicionarQuebraDeRegra($"O {Profissional?.Nome} já possui suplente ativo!");
        }

        public override bool EstadoValido()
        {
            if (ProfissionalSistemaID <= 0 || Profissional == null)
                AdicionarQuebraDeRegra("Informe o conselheiro!");

            if (CalendarioRenovacaoTercoID <= 0 || CalendarioRenovacaoTerco == null)
                AdicionarQuebraDeRegra("Informe o período do mandato!");

            if (DataInicioMandato == MinValue)
                AdicionarQuebraDeRegra("Informe a data de início efetivo do mandato!");

            if (DataInicioMandato < CalendarioRenovacaoTerco?.DataInicioMandato)
                AdicionarQuebraDeRegra("A data de início efetivo do mandato não pode ser menor que a data de início do calendário!");

            if (DataInicioMandato > CalendarioRenovacaoTerco?.DataFimMandato)
                AdicionarQuebraDeRegra("A data de início efetivo do mandato não pode ser maior que a data fim do calendário!");

            if (ModalidadeCursoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a modalidade ao qual o Conselheiro pertence!");

            if (Profissional != null && !Profissional.TitulosValidos.Any(x => x.TituloProfissional.ModalidadeCursoValorID == ModalidadeCursoValorID.ToInt32()))
                AdicionarQuebraDeRegra($"Profissional não possui título com a modalidade {ModalidadeCursoValorID.Descricao()} informada!");

            if (AreaID <= 0)
                AdicionarQuebraDeRegra("Informe a Câmara!");

            if (Profissional != null && !Profissional.TitulosValidos.Any(x => x.TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.Any(a => a.AreaID == AreaID)))
                AdicionarQuebraDeRegra("Profissional não possui título com a câmara informada!");

            ValidarPessoaJuridica();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        internal void VerificaSePodeSerVisualizado()
        {
            if (!ProfissionalSistemaConselheiroEfetivoID.HasValue) return;

            AdicionarQuebraDeRegra("Não é permitido visualizar conselheiro suplente!");
        }

        internal void InserirConselheiroSuplente(ProfissionalSistema profissionalSuplente, int usuarioID)
        {
            VerificaSePodeInformarConselheiroSuplente();
            if (!EhValido) return;

            if (profissionalSuplente == null)
            {
                AdicionarQuebraDeRegra("Informe o suplente!");
                return;
            }

            profissionalSuplente.VerificaSePodeSerConselheiro();
            if (!profissionalSuplente.EhValido)
            {
                AdicionarQuebrasDeRegra(profissionalSuplente.ObterMensagens());
                profissionalSuplente.LimparMensagem();
                return;
            }

            var suplente = new ProfissionalSistemaConselheiro(this, profissionalSuplente, usuarioID);
            if (suplente.EstadoValido())
            {
                suplente.AdicionarConselheiroNaCamaraEPlenario(ECargo.CONSELHEIRO_SUPLENTE, usuarioID);
                if (!suplente.EhValido)
                {
                    AdicionarQuebrasDeRegra(suplente.ObterMensagens());
                    return;
                }

                Suplentes.Add(suplente);
                return;
            }

            AdicionarQuebrasDeRegra(suplente.ObterMensagens());
        }

        internal void EstadoValidoPromoverSuplenteConselheiro()
        {
            EstadoValido();

            if (ConselheiroOrigem == null)
                AdicionarQuebraDeRegra("Obrigatório informar o conselheiro de origem!");
        }

        internal void AdicionarConselheiroNaCamaraEPlenario(ECargo cargo, int usuarioID)
        {
            Profissional.AdicionarNaArea(AreaID, (int)cargo, DataInicioMandato, CalendarioRenovacaoTerco.DataFimMandato ?? MinValue, usuarioID);
            if (!Profissional.EhValido)
            {
                AdicionarQuebrasDeRegra(Profissional.ObterMensagens());
                Profissional.LimparMensagem();
                return;
            }

            Profissional.AdicionarNaArea((int)EArea.PLENÁRIO, (int)cargo, DataInicioMandato, CalendarioRenovacaoTerco.DataFimMandato ?? MinValue, usuarioID);
            if (Profissional.EhValido) return;

            AdicionarQuebrasDeRegra(Profissional.ObterMensagens());
            Profissional.LimparMensagem();
        }

        private void ValidarPessoaJuridica()
        {
            if (PessoaJuridicaID <= 0 || PessoaJuridica == null)
                AdicionarQuebraDeRegra("Informe o Entidade de classe ou Instituição de ensino ao qual o conselheiro está vinculado!");

            if (!new[] { ETipoEmpresa.Instituição_de_Ensino, ETipoEmpresa.Entidade_de_Classe }.Contains(TipoEmpresaValorID))
                AdicionarQuebraDeRegra("Somente Entidade de classe ou Instituição de ensino pode ser vinculada  ao conselheiro!");

            if (string.IsNullOrEmpty(CNPJ) || !CNPJ.ValidarCnpj())
                AdicionarQuebraDeRegra($"Informe um CNPJ para {TipoEmpresaValorID.Descricao()}!");

            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra($"Informe um Nome para {TipoEmpresaValorID.Descricao()}!");

            if (string.IsNullOrEmpty(RazaoSocial))
                AdicionarQuebraDeRegra($"Informe um Razão social para {TipoEmpresaValorID.Descricao()}!");

            if (PessoaJuridica?.TipoEmpresaValorID == ETipoEmpresa.Entidade_de_Classe && PessoaJuridica.Modalidades.All(m => m.ModalidadeCursoValorID != ModalidadeCursoValorID))
                AdicionarQuebraDeRegra($"A {RazaoSocial} não possui a modalidade {ModalidadeCursoValorID.Descricao()}!");
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}