using System;
using System.Collections.Generic;
using System.Linq;
using Business.Architecture;
using Business.Logic.Cadastro;
using Business.Logic.Cadastro.ProfissionalSistema;
using Business.Logic.Galera.Financeiro.Business.Logic.Galera.Financeiro;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Galera;
using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Entities.Galera;
using Domain.Logic.Entities.Galera.Financeiro;
using Repository.Logic.Modules.Galera.Financeiro;
using Repository.Logic.Modules.IGalera.IFinanceiro;

namespace Business.Logic.Galera.Financeiro
{
    public class AnuidadeProfissionalGaleraBusiness : BaseBusiness<AnuidadeProfissionalGaleraPoco>, IDisposable
    {
        private readonly FeriadoBusiness feriadoBusiness;
        private readonly ProfissionalSistemaBusiness profissionalSistemaBusiness;
        private readonly RetnSegtuGaleraBussines retnSegtuGaleraBussines;
        private readonly AnuidadeParcelasGaleraBussines anuidadeParcelasGaleraBussines;

        private IAnuidadeProfissionalGaleraRepository _repository;
        private IAnuidadeProfissionalGaleraRepository repository => _repository ?? (_repository = new AnuidadeProfissionalGaleraRepository());

        private BoletoGaleraBusiness _boletoBusiness;
        private BoletoGaleraBusiness boletoBusiness => _boletoBusiness ?? (_boletoBusiness = new BoletoGaleraBusiness());

        private ProfissionalGaleraBusiness _profissinalBusiness;
        private ProfissionalGaleraBusiness profissinalBusiness => _profissinalBusiness ?? (_profissinalBusiness = new ProfissionalGaleraBusiness());

        private readonly DateTime DataInicioAnuidade = new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, 0);
        private readonly DateTime DataFimAnuidade = new DateTime(DateTime.Now.Year, 3, 31, 23, 59, 59, 59);
        private readonly DateTime Now = DateTime.Now;
        public List<BoletoGaleraPoco> Boletos { get; set; }
        public ProfissionalSistemaLegado Profissional { get; set; }

        public AnuidadeProfissionalGaleraBusiness()
        {
            feriadoBusiness = new FeriadoBusiness();
            profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
            retnSegtuGaleraBussines = new RetnSegtuGaleraBussines();
            anuidadeParcelasGaleraBussines = new AnuidadeParcelasGaleraBussines();
        }

        public int Exercicio { get; set; }

        public string NumerosBoletos
        {
            get
            {
                return Boletos.Any() ? string.Join(",", Boletos.Select(b => b.Numero)) : string.Empty;
            }
        }

        public AnuidadeProfissionalGaleraPoco ObterAnuidade(int sequencial)
        {
            return repository.Obter(x => x.Sequencial == sequencial);
        }

        public List<AnuidadeProfissionalGaleraPoco> ObterTodosProfissional()
        {
            return repository.ObterTodos().ToList();
        }

        public List<AnuidadeProfissionalGaleraPoco> ObterAnuidades(string cpf)
        {
            return repository.ObterSomente(a => a.Profissional.CPF == cpf).ToList();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        public void ValidarAnuidade(string cpf)
        {
            //if (new AnuidadeProfissionalBusiness().ExisteRenegociacaoAnuidade(cpf))
              //  return;

            if (!profissinalBusiness.Existe(cpf))
                return;

            Profissional = profissinalBusiness.ObterPorCpf(cpf) ?? profissinalBusiness.ObterPorCpfIndependenteDeSituacao(cpf);

            if (Profissional == null)
            {
                EhValido = false;
                AdicionarMensagem("Profissional está inativo no sistema legado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (Exercicio == 0)
            {
                EhValido = false;
                AdicionarMensagem("Inform o exercício!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (VerificarAnuidade())
                return;

            BuscarParcelamento();
            if (ExisteBoletos)
            {
                if (ParcelamentoEmDia)
                    return;

                AdicionarMensagem(string.Format("O Profissional {0} - {1} está com Débito de Anuidade!", Profissional.CPF.FormatarCPF(), Profissional.Nome), ETipoMensagem.AVISO);
                EhValido = false;
            }
            else
            {
                Exercicio--;
                if (!VerificarAnuidade())
                {
                    if (Now < DataFimAnuidade)
                    {
                        BuscarParcelamento();

                        if (ExisteBoletos)
                        {
                            if (!ParcelamentoEmDia)
                            {
                                AdicionarMensagem(string.Format("O Profissional {0} - {1} está com Débito de Anuidade!", Profissional.CPF.FormatarCPF(), Profissional.Nome), ETipoMensagem.AVISO);
                                EhValido = false;
                                return;
                            }
                        }
                        else
                        {
                            AdicionarMensagem(string.Format("O Profissional {0} - {1} está com Débito de Anuidade!", Profissional.CPF.FormatarCPF(), Profissional.Nome), ETipoMensagem.AVISO);
                            EhValido = false;
                            return;
                        }
                    }
                    else
                    {
                        AdicionarMensagem(string.Format("O Profissional {0} - {1} está com Débito de Anuidade!", Profissional.CPF.FormatarCPF(), Profissional.Nome), ETipoMensagem.AVISO);
                        EhValido = false;
                        return;
                    }
                }

                if (Now <= DataFimAnuidade)
                    return;

                AdicionarMensagem(string.Format("O Profissional {0} - {1} está com Débito de Anuidade!", Profissional.CPF.FormatarCPF(), Profissional.Nome), ETipoMensagem.AVISO);
                EhValido = false;
            }
        }

        public bool VerificarAnuidade()
        {
            return repository.Existe(a => a.ExercicioAnuidade == Exercicio && a.Profissional.CPF == Profissional.CPF);
        }

        public bool ExisteAnuidade(int exercicio, string cpf)
        {
            return repository.Existe(a => a.ExercicioAnuidade == exercicio && a.Profissional.CPF == cpf);
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public void ObtemAnuidadesEmAberto(string cpf)
        {
            Boletos = boletoBusiness.ObterTodosAnuidadesEmAberto(cpf, ETipoEmissaoBoletoGalera.PROFISSIONAL).ToList();
        }

        public void BuscarParcelamento()
        {

            if (Profissional == null) return;

            Boletos = boletoBusiness.ObterTodosParcelamento(Profissional.CPF, Exercicio.ToString(), ETipoEmissaoBoletoGalera.PROFISSIONAL).ToList();
            ObterRetornosBancarios();
        }

        public bool ParcelamentoEmDia
        {
            get
            {
                bool emdia = ExisteBoletos;
                foreach (var boleto in Boletos.Where(b => b.Vencimento < Now.Date))
                    if (!boleto.Baixado.HasValue || boleto.Baixado.Value == DateTime.MinValue)
                    {
                        emdia = false;
                        break;
                    }

                return emdia;
            }
        }

        public bool ExisteBoletos => Boletos != null && Boletos.Any();

        public void ObterRetornosBancarios()
        {
            using (BoletoRetornoGaleraBusiness boletoRetornoGaleraBusiness = new BoletoRetornoGaleraBusiness())
            {
                foreach (var item in Boletos)
                    item.Retorno = item.NumeroRetorno != 0 ? boletoRetornoGaleraBusiness.ObterPorRetornoBancario(item.NumeroRetorno) : item.Retorno;
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public bool ExistePagamentoParcial(string cpf, int ano)
        {
            // existem casos que tem parcelas de boleto lançada, mas ele já tem registro de anuidade. // ai descarta as parcelas.
            if (ExisteAnuidade(ano, cpf))
                return false;

            Profissional = new ProfissionalSistemaLegado { CPF = cpf };
            Exercicio = ano;
            BuscarParcelamento();

            if (Boletos == null || !Boletos.Any())
                return false;

            int total = Boletos.Count();
            int pagos = Boletos.Where(x => x.Retorno != null).Count();

            return pagos != total && (total - pagos) != 0;
        }

        public bool PagouAnuidadeAte31DeDezembroParaRenovacaoDoTerco(string cpf, int exercicio)
        {
            ProfissionalSistema profissionalSistema = profissionalSistemaBusiness.Obter(cpf);
            DateTime dataLimite = feriadoBusiness.ObterDiaUtilMaisProximo(new DateTime(exercicio, 12, 31).AddDays(1));

            if (profissionalSistema != null)
            {
                if (profissionalSistema.UFRegistroID == EUF.MS)
                {
                    Entidade = ObterAnuidades(cpf).FirstOrDefault(x => x.ExercicioAnuidade == exercicio);
                    return Entidade != null && Entidade.DataPagamento != DateTime.MinValue && Entidade?.DataPagamento <= dataLimite;
                }

                BuscarBoletosDeAnuidadePagosComArquivoDeRetorno(cpf, exercicio);

                if (Boletos.Any())
                    return Boletos.OrderBy(b => b.Parcela).Last().Retorno.DataPagamento <= dataLimite;

                List<AnuidadeParcelasGalera> anuidadesPagas = BuscarAnuidadeParcelas(profissionalSistema.NumeroRegistroSistemaLegado, exercicio);

                if (!anuidadesPagas.Any())
                    return false;

                return anuidadesPagas.OrderBy(b => b.NumeroParcela).Last().DataPagamento <= dataLimite;
            }

            return false;
        }

        public DateTime ObterDataDePagamentoParaRenovacaoDoTerco(string cpf, int exercicio)
        {
            ProfissionalSistema profissionalSistema = profissionalSistemaBusiness.Obter(cpf);

            if (profissionalSistema.UFRegistroID == EUF.MS)
            {
                Entidade = ObterAnuidades(cpf).FirstOrDefault(x => x.ExercicioAnuidade == exercicio);
                return Entidade.DataPagamento.Value;
            }

            BuscarBoletosDeAnuidadePagosComArquivoDeRetorno(cpf, exercicio);
            if (Boletos.Any())
                return Boletos.OrderBy(b => b.Parcela).Last().Retorno.DataPagamento.Value;

            List<AnuidadeParcelasGalera> anuidadesPagas = BuscarAnuidadeParcelas(profissionalSistema.NumeroRegistroSistemaLegado, exercicio);
            return anuidadesPagas.OrderBy(b => b.NumeroParcela).Last().DataPagamento.Value;
        }

        public void BuscarBoletosDeAnuidadePagosComArquivoDeRetorno(string cpf, int? exercicio = null)
        {
            string exerciciostr = exercicio.HasValue ? exercicio.ToString() : string.Empty;
            string tipoServico = ((int)ETipoEmissaoBoletoGalera.PROFISSIONAL).ToString();

            Boletos = boletoBusiness.ObterTodos().Where(b =>
            new[]
            {
                (int)EServicoBoletoGalera.PESSOA_FISICA,
                (int)EServicoBoletoGalera.PESSOA_FISICA_EXERCICIO_ANTERIOR
            }.Contains(b.Servico)
            && b.TipoEmissao == tipoServico
            && b.Cpf == cpf
            && (!exercicio.HasValue || (b.Anuidade1 == exerciciostr || b.Anuidade2 == exerciciostr || b.Anuidade3 == exerciciostr || b.Anuidade4 == exerciciostr || b.Anuidade5 == exerciciostr))).ToList();

            if (Boletos.Any())
            {
                ObterRetornosBancarios();
                Boletos = Boletos.Where(b => b.Retorno != null).ToList();
            }
        }

        public List<AnuidadeParcelasGalera> BuscarAnuidadeParcelas(string numeroRegistro, int? exercicio = null)
        {
            List<RetnSegtuGalera> retornos = retnSegtuGaleraBussines.RetornosDeAnuidade(numeroRegistro).ToList();
            List<AnuidadeParcelasGalera> anuidadeParcelas = new List<AnuidadeParcelasGalera>();

            retornos.ForEach(x =>
            {
                AnuidadeParcelasGalera anuidadeParcelasGalera = exercicio.HasValue ? anuidadeParcelasGaleraBussines.Obter(x.NossoNumero, exercicio.Value)
                    : anuidadeParcelasGaleraBussines.Obter(x.NossoNumero);

                if (anuidadeParcelasGalera != null)
                    anuidadeParcelas.Add(anuidadeParcelasGalera);
            });

            return anuidadeParcelas;
        }
    }
}
