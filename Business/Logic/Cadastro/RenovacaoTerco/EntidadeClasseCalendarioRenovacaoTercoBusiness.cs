namespace Business.Logic.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.Cadastro.RenovacaoTerco;
    using Repository.Logic.Modules.ICadastro;
    using Repository.Logic.Modules.ICadastro.RenovacaoTerco;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class EntidadeClasseCalendarioRenovacaoTercoBusiness : BaseBusiness<EntidadeClasseCalendarioRenovacaoTerco>
    {
        private readonly IEntidadeClasseCalendarioRenovacaoTercoRepository _repository;
        private readonly ICalendarioRenovacaoTercoRepository _calendarioRenovacaoTercoRepository;
        private readonly IPessoaJuridicaRepository _pessoaJuridicaRepository;

        public EntidadeClasseCalendarioRenovacaoTercoBusiness()
        {
            _repository = new EntidadeClasseCalendarioRenovacaoTercoRepository();
            _calendarioRenovacaoTercoRepository = new CalendarioRenovacaoTercoRepository();
            _pessoaJuridicaRepository = new PessoaJuridicaRepository();
        }

        public CalendarioRenovacaoTerco ObterCalendarioPorID(int calendarioRenovacaoTercoID)
        {
            return _calendarioRenovacaoTercoRepository.ObterPorID(calendarioRenovacaoTercoID);
        }

        public CalendarioRenovacaoTerco ObterCalendarioRenovacaoTerco(int calendarioRenovacaoTercoID)
        {
            var calendario = _calendarioRenovacaoTercoRepository.ObterPorID(calendarioRenovacaoTercoID);
            if (calendario == null)
            {
                AdicionarQuebraDeRegra("Calendário não encontrado!");
                return null;
            }

            calendario.VerificaSePodeAssociarEntidadesDeClasse();
            if (calendario.EhValido) return calendario;

            AdicionarQuebrasDeRegra(calendario.ObterMensagens());
            return null;
        }

        public List<PessoaJuridica> ObterEntidadesClasse()
        {
            return _pessoaJuridicaRepository.ObterTodasEntidadesClasse().ToList();
        }

        public IQueryable<EntidadeClasseCalendarioRenovacaoTerco> ObterEntidadesClasseCalendarioRenovacaoTerco(int calendarioRenovacaoTercoID, List<int> modalidades)
        {
            return _repository.ObterEntidadesClassePorCalendarioPorModalidadeTitulo(calendarioRenovacaoTercoID, modalidades);
        }

        public void Associar(List<int> entidadesSelecionadas, int calendarioRenovacaoTercoID)
        {
            var calendario = ObterCalendarioRenovacaoTerco(calendarioRenovacaoTercoID);
            if (!EhValido) return;

            entidadesSelecionadas = entidadesSelecionadas ?? new List<int>();

            calendario.AssociarEntidadesDeClasse(entidadesSelecionadas.Select(pessoaID => _pessoaJuridicaRepository.ObterPorID(pessoaID)).ToList(), UsuarioLogado);
            if (!calendario.EhValido)
            {
                AdicionarQuebrasDeRegra(calendario.ObterMensagens());
                return;
            }

            if (_calendarioRenovacaoTercoRepository.Atualizar(calendario))
                AdicionarMensagemDeSucesso("Entidade(s) de Classe associada(s) ao calendário com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível associar a(s) Entidade(s) de Classe ao calendário!");
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {

            if (Entidade.CalendarioRenovacaoTercoID == 0)
            {
                AdicionarMensagem("Informe o Calendário da renovação do terço.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.EntidadeClassePessoaID == 0)
            {
                AdicionarMensagem("Informe a Entidade de Classe", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}