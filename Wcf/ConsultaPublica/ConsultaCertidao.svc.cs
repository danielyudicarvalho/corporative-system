namespace Wcf.ConsultaPublica
{
    using System;
    using Commons.Util;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Business.Logic.Atendimento.Certidao.PF;
    using AutoMapper;
    using Business.Logic.Atendimento.Certidao.PJ;
    using Architecture;
    using DataContract.ConsultaPublica.Certidao;

    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "ConsultaCertidao" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select ConsultaCertidao.svc or ConsultaCertidao.svc.cs at the Solution Explorer and start debugging.
    public class ConsultaCertidao : ServicoBase, IConsultaCertidao
    {
        private const string tagServico = "ConsultaPublica";

        private CertidaoPessoaFisicaBusiness _certidaoPessoaFisicaBusiness;
        private CertidaoPessoaFisicaBusiness certidaoPessoaFisicaBusiness => _certidaoPessoaFisicaBusiness ?? (_certidaoPessoaFisicaBusiness = new CertidaoPessoaFisicaBusiness());

        private CertidaoPessoaJuridicaBusiness _certidaoPessoaJuridicaBusiness;
        private CertidaoPessoaJuridicaBusiness certidaoPessoaJuridicaBusiness => _certidaoPessoaJuridicaBusiness ?? (_certidaoPessoaJuridicaBusiness = new CertidaoPessoaJuridicaBusiness());
        public CertidaoPoco Obter(string sysKey, string id)
        {
            CertidaoPoco certidaoPoco = new CertidaoPoco { EhValido = true };

            if (!ValidarSysKey(tagServico, sysKey))
            {
                certidaoPoco.EhValido = false;
                certidaoPoco.Erros.Add(Mensagem);
                return certidaoPoco;
            }

            CertidaoPessoaJuridica certidaoPessoaJuridica = null;

            var certidaoPessoaFisica = certidaoPessoaFisicaBusiness.ObterPorChave(id);

            if (certidaoPessoaFisica == null)
                certidaoPessoaJuridica = certidaoPessoaJuridicaBusiness.ObterPorChave(id);

            if (certidaoPessoaFisica == null && certidaoPessoaJuridica == null)
            {
                certidaoPoco.EhValido = false;
                certidaoPoco.Erros.Add($"Não foi possível obter uma certidão com o cdodigo {id}");
            }
            else
            {
                certidaoPoco.TipoCertidao = certidaoPessoaFisica != null ? "F" : "J";

                if (certidaoPoco.TipoCertidao == "F")
                {
                    certidaoPoco.CertidaoPessoaFisica = Mapper.Map<CertidaoPessoaFisicaPoco>(certidaoPessoaFisica);

                    if (certidaoPoco.CertidaoPessoaFisica.SituacaoValorID != "ATIVO")
                    {
                        certidaoPoco.EhValido = false;
                        certidaoPoco.Erros.Add($"A certidão com o cdodigo {id} está inválida!");
                    }

                    DateTime? dataValidade = certidaoPoco.CertidaoPessoaFisica.DataValidade.StrToDateTimeNull();
                    if (dataValidade < DateTime.Today)
                    {
                        certidaoPoco.EhValido = false;
                        certidaoPoco.Erros.Add($"A certidão com o cdodigo {id} está vencida, pois a data de validade {dataValidade.DateToStr()} é menor que o dia de hoje!");
                    }
                }
                else
                {
                    certidaoPoco.CertidaoPessoaJuridica = Mapper.Map<CertidaoPessoaJuridicaPoco>(certidaoPessoaJuridica);

                    if (certidaoPoco.CertidaoPessoaJuridica.SituacaoValorID != "ATIVO")
                    {
                        certidaoPoco.EhValido = false;
                        certidaoPoco.Erros.Add($"A certidão com o cdodigo {id} está inválida!");
                    }

                    DateTime? dataValidade = certidaoPoco.CertidaoPessoaJuridica.DataValidade.StrToDateTimeNull();
                    if (dataValidade < DateTime.Today)
                    {
                        certidaoPoco.EhValido = false;
                        certidaoPoco.Erros.Add($"A certidão com o cdodigo {id} está vencida, pois a data de validade {dataValidade.DateToStr()} é menor que o dia de hoje!");
                    }
                }
            }

            if (!certidaoPoco.EhValido)
            {
                certidaoPoco.CertidaoPessoaJuridica = null;
                certidaoPoco.CertidaoPessoaFisica = null;
            }

            return certidaoPoco;
        }
    }
}
