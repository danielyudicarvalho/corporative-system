namespace Business.Logic.Cadastro
{
    using System.Linq;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.ConstantTypes;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class RestricaoBusiness : BaseBusiness<Restricao>
    {
        private readonly IRestricaoRepository repository;
        public RestricaoBusiness()
        {
            repository = new RestricaoRepository();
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

        public bool TemRestricao(ETipoRestricao tipoRestricao, string cpfCnpj)
        {
            return TemRestricao(tipoRestricao.ToInt32(), cpfCnpj);
        }

        public bool TemRestricao(int tipoRestricaoValorID, string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();

            return repository.Existe(r => r.Tipos.Any(rt => rt.ValorID == tipoRestricaoValorID) &&
                                          r.SituacaoValorID == ESituacaoRestricao.ATIVO &&
                                          r.Pessoa.CpfCnpj == cpfCnpj);
        }

        public Restricao ObterAtiva(ETipoRestricao tipoRestricao, int pessoaID)
        {
            // var dataAtual = DateTime.Now;

            var tipo = tipoRestricao.ToInt32();

            return repository.Obter(r => r.Tipos.Any(rt => rt.ValorID == tipo) &&
                                         r.SituacaoValorID == ESituacaoRestricao.ATIVO &&
                                         //(r.DataInicio <= dataAtual && (r.DataFinal == null || dataAtual.Date <= ((DateTime)r.DataFinal).Date)) &&
                                         r.PessoaID == pessoaID);
        }
    }
}
