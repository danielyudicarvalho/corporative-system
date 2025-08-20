namespace Business.Logic.Atendimento.PessoaJuridica
{
    using Cadastro;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Application.Interfaces.Modules.Anuidade.Profissional;

    public partial class SolicitacaoServicoPessoaJuridicaBusiness
    {
        private const int _valorLimiteCapitalSocialEmpresaEspecial = 200000;

        private void EstadoValidoRegistroPessoaJuridicaRegimeEmpresaEspecial(PessoaJuridica pessoaJuridica)
        {
            //Removido pela tarefa 47332
            //VerificaSeCapitalSocialEhMaiorQueDuzentosMilParaRegistroPessoaJuridicaRegimeEmpresaEspecial(pessoaJuridica);
            //if (!EhValido) return;

            VerificaSeTipoEmpresaPermitiSolicitarServico(pessoaJuridica, EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial);
        }
        private void EstadoValidoRenovacaoRegistroEmpresaEspecial(PessoaJuridica pessoaJuridica)
        {
            //Removido pela tarefa 47332
            //VerificaSeCapitalSocialEhMaiorQueDuzentosMilParaRegistroPessoaJuridicaRegimeEmpresaEspecial(pessoaJuridica);
        }
        private void EstadoValidoFinalizarRegistroPessoaJuridicaRegimeEmpresaEspecialOuRenovacaoRegistroEmpresaEspecial(Solicitacao solicitacao, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApplication)
        {
            //Removido pela tarefa 47332
            //VerificaSeCapitalSocialEhMaiorQueDuzentosMilParaRegistroPessoaJuridicaRegimeEmpresaEspecial(pessoaJuridica);
            //if (!EhValido) return;

            solicitacao.SolicitacaoPessoaJuridica.VerificaSePodeFinalizarRegistroPessoaJuridicaRegimeEmpresaEspecialOuRenovacaoRegistroEmpresaEspecial(new SalarioMinimoBusiness().ObterSalarioMinimo());
            if (!solicitacao.SolicitacaoPessoaJuridica.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(solicitacao.SolicitacaoPessoaJuridica.ObterMensagens());
                return;
            }

            //foreach (var quadro in solicitacao.SolicitacaoPessoaJuridica.ResponsaveisTecnicos)
            //{
            //    var anuidade = validaAnuidadeProfissionalApplication.Validar(quadro.ProfissionalSistemaID);
            //    if (anuidade.EhValido) continue;

            //    EhValido = false;
            //    AdicionarMensagens(anuidade.ObterMensagens());
            //}
        }
        private void VerificaSeCapitalSocialEhMaiorQueDuzentosMilParaRegistroPessoaJuridicaRegimeEmpresaEspecial(PessoaJuridica pessoaJuridica)
        {
            pessoaJuridica.VerificaSeCapitalSocialEhMaiorQue(_valorLimiteCapitalSocialEmpresaEspecial);
            if (pessoaJuridica.EhValido) return;

            EhValido = false;
            AdicionarMensagens(pessoaJuridica.ObterMensagens());
        }

       
    }
}