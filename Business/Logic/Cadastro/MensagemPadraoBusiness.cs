using Commons.Log;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Business.Logic.Cadastro
{
    using System;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using Repository.Logic.Modules.Cadastro;

    public class MensagemPadraoBusiness : BaseBusiness<MensagemPadrao>
    {
        private readonly IMensagemPadraoRepository repository;

        public MensagemPadraoBusiness()
        {
            repository = new MensagemPadraoRepository();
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

        public MensagemPadrao ObterMensagemPadrao(ETipoMensagemPadrao tipoMensagemPadrao)
        {
            return MontarMensagemPadrao(tipoMensagemPadrao, null);
        }

        public MensagemPadrao ObterMensagemPadrao(ETipoMensagemPadrao tipoMensagemPadrao, object[] argmentos)
        {
            return MontarMensagemPadrao(tipoMensagemPadrao, argmentos);
        }

        private MensagemPadrao MontarMensagemPadrao(ETipoMensagemPadrao tipoMensagemPadrao, object[] argmentos)
        {
            Entidade = repository.Obter(x => x.TipoMensagemPadraoValorID == tipoMensagemPadrao && x.SituacaoValorID == ESituacao.ATIVO);

            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem($"Não foi possível obter a mensagem padrão como tipo {tipoMensagemPadrao.Descricao()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return null;
            }
            Entidade.MensagemFormatada = Entidade.Mensagem;

            if (argmentos != null)
            {
                try
                {
                    Entidade.MensagemFormatada = string.Format(Entidade.Mensagem, argmentos);
                }
                catch (Exception ex)
                {
                    AdicionarMensagem($"Não foi possível formatar a mensagem do tipo {tipoMensagemPadrao.Descricao()}, verifique o corpo da mensagem e a quantidade de argumentos necessários!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    new NLogLogger().Error(ex);
                    EhValido = false;
                    return null;
                }
            }

            return Entidade;
        }
        //public string ObterMensagemPadraoComunicado(string argmento1)
        //{
        //    Entidade = repository.Obter(x => x.TipoMensagemPadraoValorID == ETipoMensagemPadrao.Email_Comunicado);

        //    if (Entidade == null)
        //    {
        //        EhValido = false;
        //        AdicionarMensagem($"Não foi possível obter a mensagem padrão como tipo {ETipoMensagemPadrao.Email_Comunicado.Descricao()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
        //        return null;
        //    }

        //    return string.Format(Entidade.Mensagem, argmento1);
        //}

        //public string ObterComunicadoAvisoDefesaAnalisada()
        //{
        //    Entidade = repository.Obter(x => x.TipoMensagemPadraoValorID == ETipoMensagemPadrao.Email_Comunicado_Aviso_Defesa_Analisada);

        //    if (Entidade == null)
        //    {
        //        EhValido = false;
        //        AdicionarMensagem($"Não foi possível obter a mensagem padrão como tipo {ETipoMensagemPadrao.Email_Comunicado_Aviso_Defesa_Analisada.Descricao()}!",
        //                          ETipoMensagem.ERRO_DE_VALIDAÇÃO);
        //        return null;
        //    }

        //    return Entidade.Mensagem;
        //}

        //public string ObterComunicadoAvisoArquivado(int comunicadoFiscalizacaoID, string numeroProtocoloFormatado)
        //{
        //    Entidade = repository.Obter(x => x.TipoMensagemPadraoValorID == ETipoMensagemPadrao.Email_Comunicado_Aviso_Arquivado);

        //    if (Entidade == null)
        //    {
        //        EhValido = false;
        //        AdicionarMensagem($"Não foi possível obter a mensagem padrão do tipo {ETipoMensagemPadrao.Email_Comunicado_Aviso_Arquivado.Descricao()}!",
        //                          ETipoMensagem.ERRO_DE_VALIDAÇÃO);
        //        return null;
        //    }

        //    return string.Format(Entidade.Mensagem, comunicadoFiscalizacaoID, numeroProtocoloFormatado);
        //}

        //public string ObterMensagemPadraoDenuncia(string argmento1)
        //{
        //    Entidade = repository.Obter(x => x.TipoMensagemPadraoValorID == ETipoMensagemPadrao.Email_Denúncia_Fiscalização);

        //    if (Entidade == null)
        //    {
        //        EhValido = false;
        //        AdicionarMensagem($"Não foi possível obter a mensagem padrão como tipo {ETipoMensagemPadrao.Email_Denúncia_Fiscalização.Descricao()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
        //        return null;
        //    }

        //    return string.Format(Entidade.Mensagem, argmento1);
        //}

        //public string ObterDenunciaAnalisarDenuncia(string numeroProtocoloFormatado, bool deferiu)
        //{
        //    Entidade = repository.Obter(x => x.TipoMensagemPadraoValorID == ETipoMensagemPadrao.Email_Denúncia_AnalisarDenúncia);

        //    if (Entidade == null)
        //    {
        //        EhValido = false;
        //        AdicionarMensagem($"Não foi possível obter a mensagem padrão do tipo {ETipoMensagemPadrao.Email_Denúncia_AnalisarDenúncia.Descricao()}!",
        //                          ETipoMensagem.ERRO_DE_VALIDAÇÃO);
        //        return null;
        //    }

        //    var decisao = deferiu ? "deferida" : "indeferida";
        //    return string.Format(Entidade.Mensagem, numeroProtocoloFormatado, decisao);
        //}
    }
}
