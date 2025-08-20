namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class TipoBusiness : BaseBusiness<Tipo>
    {
        readonly ITipoRepository repository = new TipoRepository();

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
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public void Inserir()
        {
            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Tipo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            Entidade.TipoID = ObterUltimoTipo() + 1;

            if (!repository.Inserir(Entidade))
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível inserir o tipo!", ETipoMensagem.ERRO);
            }
            else
                AdicionarMensagem("Tipo inserido com sucesso!", ETipoMensagem.SUCESSO);
        }

        public IEnumerable<Tipo> ObterTodos()
        {
            return repository.ObterTodos().AsEnumerable();
        }

        public int ObterUltimoTipo()
        {
            return repository.ObterTodos().OrderByDescending(v => v.TipoID).First().TipoID;
        }
    }
}
