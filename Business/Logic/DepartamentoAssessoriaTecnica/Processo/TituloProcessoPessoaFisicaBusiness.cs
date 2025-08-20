namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Architecture;
    using Atendimento.MontagemProcesso;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using static System.DateTime;

    public class TituloProcessoPessoaFisicaBusiness : BaseBusiness<TituloProcessoPessoaFisica>
    {
        private readonly ITituloProcessoPessoaFisicaRepository repository;

        public TituloProcessoPessoaFisicaBusiness()
        {
            repository = new TituloProcessoPessoaFisicaRepository();
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.TituloProcessoPessoaFisicaID == id);
        }

        public bool Excluir(int id)
        {
            var r = repository.Obter(x => x.TituloProcessoPessoaFisicaID == id);
            return repository.Remover(r);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        public bool Validar()
        {
            return EstadoValido();
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe o Título!");
                return EhValido;
            }

            if (Entidade.ProcessoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o Processo do Título!");
                return EhValido;
            }

            var processoBusiness = new MontagemProcessoBusiness();
            var p = processoBusiness.Obter(Entidade.ProcessoID);
            //if (new[] { (int)EServicoPF.Registro, (int)EServicoPF.Visto_Profissional_, (int)EServicoPF.Regularização }.Contains(p.Solicitacao.ServicoID))
            //{
            if (Entidade.TipoRegistroPessoaFisicaValorID == null || Entidade.TipoRegistroPessoaFisicaValorID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo de Registro do Título!");
            //}

            if ((int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior == p.Solicitacao.ServicoID && Entidade.TipoRegistroPessoaFisicaValorID != ETipoRegistroPessoaFisica.Definitivo)
                AdicionarQuebraDeRegra($"Para {EServicoPF.Registro_Definitivo__________Diplomados_no_exterior.Descricao()} o Tipo do Título deve ser Definitivo!");

            if (((int)EServicoPF.Regularização == p.Solicitacao.ServicoID || (int)EServicoPF.Visto_Profissional_ == p.Solicitacao.ServicoID)
                && Entidade.TipoRegistroPessoaFisicaValorID == ETipoRegistroPessoaFisica.Provisório
                && (!Entidade.DataFim.HasValue || Entidade.DataFim == MinValue))
                AdicionarQuebraDeRegra("Informe a Data Fim!");

            if (Entidade.TituloProfissionalID == null || Entidade.TituloProfissionalID <= 0)
                AdicionarQuebraDeRegra("Informe o Título!");

            if (Entidade.InstituicaoCursoID == null || Entidade.InstituicaoCursoID <= 0)
                AdicionarQuebraDeRegra("Informe a Instituição Curso do Título!");

            if (!Entidade.DataColacaoConclusao.HasValue || Entidade.DataColacaoConclusao == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Colação/Conclusão do Título!");
            else
            {
                if (Entidade.DataColacaoConclusao.Value.Date > Today)
                    AdicionarQuebraDeRegra("A Data de Colação/Conclusão do Título não pode ser uma data futura!");

                if (Entidade.DataColacaoConclusao.Value.Year < 1900)
                    AdicionarQuebraDeRegra("Ano da Data de Colação/Conclusão inválido!");

                if (Entidade.DataFim.HasValue && Entidade.DataFim < Entidade.DataColacaoConclusao)
                    AdicionarQuebraDeRegra("A Data Fim não pode ser menor que a Data de Colação/Conclusão do Título!");
            }

            if (string.IsNullOrEmpty(Entidade.Atribuicao))
                AdicionarQuebraDeRegra("Informe a Atribuição!");

            return EhValido;
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }
    }
}
