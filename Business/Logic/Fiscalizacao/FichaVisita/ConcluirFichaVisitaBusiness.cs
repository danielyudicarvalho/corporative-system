namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Linq;

    public class ConcluirFichaVisitaBusiness : BaseBusiness<FichaVisita>
    {
        private readonly IFichaVisitaRepository _repository;
        private readonly ProprietarioFichaVisitaBusiness _proprietarioFichaVisitaBusiness;
        private readonly ContratanteFichaVisitaBusiness _contratanteFichaVisitaBusiness;
        private readonly ResponsavelFichaVisitaBusiness _responsavelFichaVisitaBusiness;
        private readonly ObraServicoFichaVisitaBusiness _obraServicoFichaVisitaBusiness;

        public ConcluirFichaVisitaBusiness()
        {
            _repository = new FichaVisitaRepository();
            _proprietarioFichaVisitaBusiness = new ProprietarioFichaVisitaBusiness();
            _contratanteFichaVisitaBusiness = new ContratanteFichaVisitaBusiness();
            _responsavelFichaVisitaBusiness = new ResponsavelFichaVisitaBusiness();
            _obraServicoFichaVisitaBusiness = new ObraServicoFichaVisitaBusiness();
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
            throw new NotImplementedException();
        }

        public void EstadoValidoAbaFiscal()
        {
            if (!Entidade.FiscalPessoaID.HasValue)
            {
                AdicionarQuebraDeRegra("Aba Fiscal: Informe o fiscal responsável pela ficha de visita!");
                return;
            }

            if (!Entidade.Fiscal.EhAgenteFiscalDaFiscalizacao)
                AdicionarQuebraDeRegra($"Fiscal {Entidade.Fiscal.CpfCnpj.FormatarCPF()} - {Entidade.Fiscal.Nome.ToUpper()} não possui o cargo {ECargo.AGENTE_FISCAL.Descricao()} ativo!");
        }

        public void ValidarConcluir(int fichaVisitaID)
        {
            Entidade = _repository.Obter(x => x.FichaVisitaID == fichaVisitaID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Ficha de Visita não encontrada!");
                return;
            }

            if (!new[] { ESituacaoFichaVisita.PENDENTE, ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA }.Contains(Entidade.SituacaoValorID))
            {
                AdicionarQuebraDeRegra("A ficha de visita não pode ser concluída, pois não está pendente ou aguardando decisão da câmara!");
                return;
            }

            // contratante
            _contratanteFichaVisitaBusiness.EstadoValidoContratante(Entidade);
            AdicionarMensagens(_contratanteFichaVisitaBusiness.ObterMensagens());

            // proprietário
            _proprietarioFichaVisitaBusiness.EstadoValidoProprietario(Entidade);
            AdicionarMensagens(_proprietarioFichaVisitaBusiness.ObterMensagens());

            // responsavel
            _responsavelFichaVisitaBusiness.EstadoValidoAbaResponsavel(Entidade);
            AdicionarMensagens(_responsavelFichaVisitaBusiness.ObterMensagens());

            // obra serviço
            _obraServicoFichaVisitaBusiness.EstadoValidoObraServico(Entidade);
            AdicionarMensagens(_obraServicoFichaVisitaBusiness.ObterMensagens());

            EstadoValidoAbaFiscal();

            Entidade.ValidaSeNomesDoMesmoCpfCnpjSaoIguais();
            if (!Entidade.EhValido)
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());


            EhValido = EhValido && _proprietarioFichaVisitaBusiness.EhValido && _contratanteFichaVisitaBusiness.EhValido && _responsavelFichaVisitaBusiness.EhValido && _obraServicoFichaVisitaBusiness.EhValido;
            if (!EhValido) LimparMensagem(ETipoMensagem.SUCESSO);
        }

        public void Concluir(int fichaVisitaID)
        {
            ValidarConcluir(fichaVisitaID);
            if (!EhValido) return;

            ConfigurarEmailResponsavel();
            ConfigurarEnderecoResponsavel();

            Entidade.Concluir(UsuarioLogado.UsuarioID);
            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            if (_repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso($"Ficha de visita Nº {Entidade.FichaVisitaID} concluída com sucesso!");
            else
                AdicionarQuebraDeRegra($"Não foi possível concluir a ficha de visita Nº {Entidade.FichaVisitaID}!");
        }

        private void ConfigurarEmailResponsavel()
        {
            foreach (var responsavel in Entidade.Responsaveis.Where(x => x.PessoaID.HasValue && x.Email == null && !string.IsNullOrEmpty(x.Pessoa.Email)))
                responsavel.Email = responsavel.Pessoa.Email;
        }
        private void ConfigurarEnderecoResponsavel()
        {
            foreach (var responsavel in Entidade.Responsaveis.Where(x => x.PessoaID.HasValue && !x.EnderecoFiscalizacaoID.HasValue && x.Pessoa.PossuiEnderecoCorrespondenciaAtivo()))
                responsavel.Endereco = new EnderecoFiscalizacao(responsavel.Pessoa.ObterEnderecoCorrespondencia());
        }
    }
}