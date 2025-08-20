namespace Business.Logic.Cadastro
{
    using Business.Architecture;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.ConstantTypes;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System.Collections.Generic;

    public class TituloProfissionalBusiness : BaseBusiness<TituloProfissional>
    {
        private readonly ITituloProfissionalRepository repository;

        public TituloProfissionalBusiness()
        {
            repository = new TituloProfissionalRepository();
        }

        public TituloProfissional Obter(int id)
        {
            return repository.Obter(x => x.TituloProfissionalID == id);
        }

        public IQueryable<TituloProfissional> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(u => u.TituloMasculino);
        }

        public IQueryable<TituloProfissional> ObterTitulosPorNome(string nome)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO
                && (x.TituloMasculino.Contains(nome) || x.TituloFeminino.Contains(nome))).OrderBy(u => u.TituloMasculino);
        }

        public bool PodeEmitirRA(int tituloProfissionalID)
        {
            var lista = Enum.GetValues(typeof(ETituloProfissionalEmiteRA))
                            .Cast<ETituloProfissionalEmiteRA>()
                            .Select(v => (int)v)
                            .ToList();
            return lista.Contains(tituloProfissionalID);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void VerificaSeTituloDeEspecializacaoPodeSerUtilizadoNaSolicitacaoMontagemOuProcesso(EServicoPF servicoPF, List<TituloProfissional> titulos, Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema profissionalSistema)
        {
            switch (servicoPF)
            {
                case EServicoPF.Registro:
                case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                    if (!titulos.Any() || titulos.All(x => x.NivelFormacaoID != ENivelFormacao.ESPECIALIZAÇÃO) || titulos.Any(x => new[] { ENivelFormacao.GRADUAÇÃO, ENivelFormacao.TECNÓLOGO }.Contains(x.NivelFormacaoID))) return;

                    AdicionarQuebraDeRegra("Para informar título de especialização é necessário informar ao menos um título de nível superior!");
                    break;
                case EServicoPF.Inclusão_de_Novo_Título:
                    foreach (var tituloProfissional in titulos)
                    {
                        tituloProfissional.VerificaSeProfissionalPodeIncluirTituloDeEspecializacao(profissionalSistema.TipoSexoID, profissionalSistema.TitulosValidos);
                        if (tituloProfissional.EhValido) continue;

                        EhValido = false;
                        AdicionarMensagens(tituloProfissional.ObterMensagens());
                    }
                    break;
            }
        }
    }
}