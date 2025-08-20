namespace Wcf.Mobile
{
    using Architecture;
    using AutoMapper;
    using Business.Logic.Mobile;
    using DataContract.Mobile;
    using DataContract.Mobile.Poco;
    using System;

    public class PessoaService : ServicoBase, IPessoaService
    {
        private PessoaBusiness pessoaBusiness { get; set; }

        public PessoaService()
        {
            pessoaBusiness = new PessoaBusiness();
        }

        public Contratante GetPessoas(string id)
        {
            Contratante retorno = new Contratante();
            try
            {
                foreach (var item in pessoaBusiness.ObterTodos(id))
                    retorno.Contratantes.Add(Mapper.Map<PessoaPoco>(item));
            }
            catch (Exception ex)
            {
                retorno.EhValido = false;
                retorno.Mensagem = ex.Message;
            }

            return retorno;
        }
    }
}
