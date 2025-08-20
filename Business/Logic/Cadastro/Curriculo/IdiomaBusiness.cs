using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Cadastro.Curriculo;
using Domain.Logic.ConstantTypes;
using Repository.Logic.Modules.Cadastro;
using Repository.Logic.Modules.ICadastro;
using System;
using System.Linq;

namespace Business.Logic.Cadastro.Curriculo
{
    public class IdiomaBusiness : BaseBusiness<Idioma>
    {
        private IIdiomaRepository _repository;
        private IIdiomaRepository repository => _repository ?? (_repository = new IdiomaRepository());
        
        public Idioma Obter(int id)
        {            
            return repository.Obter(x => x.IdiomaID == id);
        }

        public IQueryable <Idioma> ObterAtivos()
        {
            return repository.ObterSomente(x=>x.SituacaoValorID == ESituacaoIdioma.ATIVO);
        }

        public bool ExisteAtivo(int id)
        {
            var idioma = Obter(id);

            if (idioma == null)
            {
                AdicionarMensagem("Idioma não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (idioma.SituacaoValorID != ESituacaoIdioma.ATIVO)
            {
                AdicionarMensagem($"Idioma {idioma.Nome} não está ativo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }
        
        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}