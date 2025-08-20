namespace Data.Logic.Modules.GestaoPessoal
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using System.Linq;

    public class ColaboradorRepository : BaseRepositorio<Colaborador, ECreaContext>, IColaboradorRepository
    {
        public bool ColaboradorJaFoiCadastrado(int pessoaFisicaID, int colaboradorID)
        {
            return Existe(x => x.PessoaFisicaID == pessoaFisicaID && x.ColaboradorID != colaboradorID);
        }

        public bool MatriculaJaFoiUtilizada(int matricula, int colaboradorID)
        {
            return Existe(x => x.Matricula == matricula && x.ColaboradorID != colaboradorID);
        }

        public IQueryable<Colaborador> ObterColaboradoresAtivosQuePossuamUsuarioPorNomeCpfEmail(string nomeCpfEmail)
        {
            nomeCpfEmail = nomeCpfEmail.RemoveMascara();
            return ObterSomente(x => x.SituacaoValorID == ESituacaoColaborador.ATIVO
                && x.PessoaFisica.Usuarios.Any()
                && (x.PessoaFisica.Nome.Contains(nomeCpfEmail) || x.PessoaFisica.Email.Contains(nomeCpfEmail) || x.PessoaFisica.CpfCnpj == nomeCpfEmail));
        }

        public bool ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(int ramal)
        {
            return Existe(x => x.SituacaoValorID == ESituacaoColaborador.ATIVO && x.PessoaFisica.PessoasAreas.Any(l => l.DataFinal == null && l.Ramais.Any(r => r.SituacaoValorID == ESituacaoColaboradorAreaLotacaoRamal.ATIVO && r.Ramal == ramal)));
        }

        public IQueryable<Colaborador> ObterColaboradoresAtivosParaGeracaoDePeticionamentoDividaAtivaExecutiva()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoColaborador.ATIVO
                && x.PessoaFisica.PessoasAreas.Any(l => l.DataFinal == null && new[] { (int)EArea.DEPARTAMENTO_JURÍDICO, (int)EArea.ÁREA_DE_PROCURADORIA_JURÍDICA }.Contains(l.AreaID)));
        }
    }
}