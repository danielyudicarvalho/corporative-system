namespace Wcf.Mobile
{
    using AutoMapper;
    using Business.Logic.Galera;
    using DataContract.Mobile;
    using System;
    using DataContract.Mobile.Poco;
    using Architecture;

    public class ResponsavelObraServico : ServicoBase, IResponsavelObraServico
    {
        private EmpresaGaleraBusiness empresaBusiness { get; set; }
        private ProfissionalGaleraBusiness profissionalBusiness { get; set; }

        public ResponsavelObraServico()
        {
            empresaBusiness = new EmpresaGaleraBusiness();
            profissionalBusiness = new ProfissionalGaleraBusiness();
        }

        public Responsavel GetProfissional(string id)
        {
            Responsavel retorno = new Responsavel();
            try
            {
                foreach (var item in profissionalBusiness.ObterTodos(id))
                    retorno.Profissionais.Add(Mapper.Map<ProfissionalPoco>(item));
            }
            catch (Exception ex)
            {
                retorno.Mensagem = ex.Message;
                retorno.EhValido = false;
            }
            return retorno;
        }

        public Responsavel GetEmpresa(string id)
        {
            Responsavel retorno = new Responsavel();
            try
            {
                foreach (var item in empresaBusiness.ObterTodos(id))
                    retorno.Empresas.Add(Mapper.Map<EmpresaPoco>(item));
            }
            catch (Exception ex)
            {
                retorno.Mensagem = ex.Message;
                retorno.EhValido = false;
            }
            return retorno;
        }
    }
}
