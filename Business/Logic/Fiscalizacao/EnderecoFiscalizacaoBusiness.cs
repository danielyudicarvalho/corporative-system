namespace Business.Logic.Fiscalizacao
{
    using System;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Fiscalizacao;
    using Repository.Logic.Modules.Fiscalizacao;
    using Repository.Logic.Modules.IFiscalizacao;
    using System.Collections.Generic;
    using System.Linq;
    using FichaVisita;

    public class EnderecoFiscalizacaoBusiness : BaseBusiness<EnderecoFiscalizacao>
    {
        private readonly IEnderecoFiscalizacaoRepository repository;
        private readonly FichaVisitaBusiness fichaVisitaBusiness;

        public EnderecoFiscalizacaoBusiness()
        {
            repository = new EnderecoFiscalizacaoRepository();
            fichaVisitaBusiness = new FichaVisitaBusiness();
        }

        public EnderecoFiscalizacao Obter(int enderecoFichaVisitaID)
        {
            return repository.Obter(x => x.EnderecoFiscalizacaoID == enderecoFichaVisitaID);
        }

        public void Remover()
        {
            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe o endereço!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade = repository.Obter(x => x.EnderecoFiscalizacaoID == Entidade.EnderecoFiscalizacaoID);

            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("O endereço não foi encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            //if (Entidade.CoordenadaGeograficaID.HasValue)
            //{
            //    coordenadaGeograficaBusiness.UsuarioLogado = UsuarioLogado;
            //    coordenadaGeograficaBusiness.Entidade = coordenadaGeograficaBusiness.Obter(Entidade.CoordenadaGeograficaID.Value);
            //    coordenadaGeograficaBusiness.Remover();
            //    EhValido = coordenadaGeograficaBusiness.EhValido;
            //}

            //if (EhValido)
                EhValido = repository.Remover(Entidade);

            if (EhValido)
                AdicionarMensagem("Endereço removido com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível remover o endereço!", ETipoMensagem.ERRO);
        }

        public void Validar()
        {
            EhValido = EstadoValido();
        }

        public void RemoverEnderecoFichaVisita(int fichaVisitaID, int enderecoFiscalizacaoID)
        {
            if (!fichaVisitaBusiness.PodeEditar(fichaVisitaID))
            {
                EhValido = false;
                AdicionarMensagens(fichaVisitaBusiness.ObterMensagens());
                return;
            }

            Entidade = new EnderecoFiscalizacao { EnderecoFiscalizacaoID = enderecoFiscalizacaoID };
            Remover();
        }

        public void InserirEnderecoFichaVisita(int fichaVisitaID)
        {
            if (!fichaVisitaBusiness.PodeEditar(fichaVisitaID))
            {
                EhValido = false;
                AdicionarMensagens(fichaVisitaBusiness.ObterMensagens());
                return;
            }

            Inserir();
        }

        public void Inserir()
        {
            if (!EstadoValido())
                return;

            EhValido = repository.Inserir(Entidade);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Informe o Endereço ou Caixa Postal!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            EhValido = Entidade.EstadoValido();

            if(!EhValido)
                AdicionarMensagens(Entidade.ObterMensagens());

            return EhValido;
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public List<EnderecoFiscalizacao> CopiarEnderecoProprietarioParaObraServico(int fichaVisitaID)
        {
            var enderecos = CopiarEnderecoProprietarioFichaVisita(fichaVisitaID);

            if (!EhValido)
                return new List<EnderecoFiscalizacao>();

            if (enderecos.All(e => fichaVisitaBusiness.Entidade.EnderecosObraServico.Any(eo => eo.Cep == e.Cep)))
            {
                AdicionarMensagem("Todos os endereços do proprietário já foram incluídos na obra serviço!", ETipoMensagem.INFORMATIVO);
                return new List<EnderecoFiscalizacao>();
            }

            return enderecos.Where(e => fichaVisitaBusiness.Entidade.EnderecosObraServico.All(eo => eo.Cep != e.Cep)).ToList();
        }

        public List<EnderecoFiscalizacao> CopiarEnderecoProprietarioParaContratante(int fichaVisitaID)
        {
            var enderecos = CopiarEnderecoProprietarioFichaVisita(fichaVisitaID);

            if (!EhValido)
                return new List<EnderecoFiscalizacao>();

            if (enderecos.All(e => fichaVisitaBusiness.Entidade.EnderecosContratante.Any(eo => eo.Cep == e.Cep)))
            {
                AdicionarMensagem("Todos os endereços do proprietário já foram incluídos no contratante!", ETipoMensagem.INFORMATIVO);
                return new List<EnderecoFiscalizacao>();
            }

            return enderecos.Where(e => fichaVisitaBusiness.Entidade.EnderecosContratante.All(eo => eo.Cep != e.Cep)).ToList();
        }

        public List<EnderecoFiscalizacao> CopiarEnderecoContratanteParaProprietario(int fichaVisitaID)
        {
            var enderecos = CopiarEnderecoContratanteFichaVisita(fichaVisitaID);

            if (!EhValido)
                return new List<EnderecoFiscalizacao>();

            if (enderecos.All(e => fichaVisitaBusiness.Entidade.EnderecosProprietario.Any(eo => eo.Cep == e.Cep)))
            {
                AdicionarMensagem("Todos os endereços do contratante já foram incluídos no proprietário!", ETipoMensagem.INFORMATIVO);
                return new List<EnderecoFiscalizacao>();
            }

            return enderecos.Where(e => fichaVisitaBusiness.Entidade.EnderecosProprietario.All(eo => eo.Cep != e.Cep)).ToList();
        }

        private List<EnderecoFiscalizacao> CopiarEnderecoProprietarioFichaVisita(int fichaVisitaID)
        {
            if (!fichaVisitaBusiness.PodeEditar(fichaVisitaID))
            {
                EhValido = false;
                AdicionarMensagens(fichaVisitaBusiness.ObterMensagens());
                return null;
            }

            if (!fichaVisitaBusiness.Entidade.EnderecosProprietario.Any())
            {
                AdicionarMensagem("O endereço do proprietário não foi informado na ficha!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
                return null;
            }

            return fichaVisitaBusiness.Entidade.EnderecosProprietario.Select(e => e.Clone()).ToList();
        }
        private List<EnderecoFiscalizacao> CopiarEnderecoContratanteFichaVisita(int fichaVisitaID)
        {
            if (!fichaVisitaBusiness.PodeEditar(fichaVisitaID))
            {
                EhValido = false;
                AdicionarMensagens(fichaVisitaBusiness.ObterMensagens());
                return null;
            }

            if (!fichaVisitaBusiness.Entidade.EnderecosContratante.Any())
            {
                AdicionarMensagem("O endereço do contratante não foi informado na ficha!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
                return null;
            }

            return fichaVisitaBusiness.Entidade.EnderecosContratante.Select(e => e.Clone()).ToList();
        }
    }
}
