namespace Business.Logic.Cadastro.EmpresaSistema
{
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Architecture;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Linq;

    public class EmpresaSistemaEspecialBusiness : BaseBusiness<EmpresaSistema>
    {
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

        public bool DeveValidarPorSomaDePontos(EServicoPessoaJuridica servicoPessoaJuridica, ProfissionalSistema profissionalSistema, PessoaJuridica pessoaJuridica)
        {
            var empresaSistema = pessoaJuridica as EmpresaSistema;
            return profissionalSistema.EstaEmAlgumQuadroTecnicoValidoDeEmpresaEspecial
            || new[]
            {
                EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial
            }.Contains(servicoPessoaJuridica)
            || servicoPessoaJuridica == EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico
            && (empresaSistema == null && pessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || empresaSistema != null && empresaSistema.EhEmpresaEspecial);
        }

        public void ValidarPorSomaDePontos(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, EGrauRisco grauRisco, ProfissionalSistema profissionalSistema, SolicitacaoPessoaJuridica solicitacaoPessoaJuridica)
        {
            ValidarPorSomaDePontos(faixaPontuacaoEmpresaEspecialApp, profissionalSistema, solicitacaoPessoaJuridica, grauRisco);
        }

        public void ValidarPorSomaDePontos(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, ProfissionalSistema profissionalSistema, SolicitacaoPessoaJuridica solicitacaoPessoaJuridica)
        {
            ValidarPorSomaDePontos(faixaPontuacaoEmpresaEspecialApp, profissionalSistema, solicitacaoPessoaJuridica, null);
        }

        private void ValidarPorSomaDePontos(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, ProfissionalSistema profissionalSistema, SolicitacaoPessoaJuridica solicitacaoPessoaJuridica, EGrauRisco? grauRisco)
        {
            var pessoaJuridica = (PessoaJuridica)solicitacaoPessoaJuridica.Solicitacao.Pessoa;
            var pontuacaoCalculadaEmpresa = grauRisco.HasValue ?
                faixaPontuacaoEmpresaEspecialApp.CalcularPontuacaoEmpresa(solicitacaoPessoaJuridica.NumeroEmpregados ?? 0, pessoaJuridica.CapitalSocial ?? 0, grauRisco.Value) :
                faixaPontuacaoEmpresaEspecialApp.CalcularPontuacaoEmpresa(solicitacaoPessoaJuridica.NumeroEmpregados ?? 0, pessoaJuridica.CapitalSocial ?? 0);

            if (pontuacaoCalculadaEmpresa.EhValido)
                ValidarPorSomaDePontos(profissionalSistema, pessoaJuridica, pontuacaoCalculadaEmpresa.Ponto);
            else
            {
                EhValido = false;
                AdicionarMensagens(pontuacaoCalculadaEmpresa.ObterMensagens());
            }
        }
        private void ValidarPorSomaDePontos(ProfissionalSistema profissionalSistema, PessoaJuridica pessoaJuridica, int pontuacaoCalculadaEmpresa)
        {
            var pontuacaoProfissional = profissionalSistema.ObterPontuacaoDeAcordoComQuadrosTecnicosValido(pessoaJuridica.PessoaID);
            var pontuacao = profissionalSistema.EhSocioEireliOuComponenteConsorcio(pessoaJuridica) ? pontuacaoProfissional : pontuacaoProfissional + pontuacaoCalculadaEmpresa;

            profissionalSistema.VerificaSeExcedeuPontuacaoMaxima(pontuacao);
            if (profissionalSistema.EhValido) return;

            EhValido = false;
            AdicionarMensagens(profissionalSistema.ObterMensagens());
        }
    }
}