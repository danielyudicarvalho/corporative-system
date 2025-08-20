namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;

    public class ValorBusiness : BaseBusiness<Valor>
    {
        readonly IValorRepository repository = new ValorRepository();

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
                AdicionarMensagem("Informe o Valor!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            Entidade.ValorID = ObterUltimoValor() + 1;

            if (!repository.Inserir(Entidade))
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível inserir o valor!", ETipoMensagem.ERRO);
            }
            else
                AdicionarMensagem("Valor inserido com sucesso!", ETipoMensagem.SUCESSO);
        }

        public int ObterUltimoValor()
        {
            return repository.ObterTodos().OrderByDescending(v => v.ValorID).First().ValorID;
        }
    }
}
