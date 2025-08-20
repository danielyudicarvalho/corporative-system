using System;
using System.Collections.Generic;
using System.Linq;
using Business.Architecture;
using Business.Logic.Cadastro;
using Business.Logic.Cadastro.EmpresaSistema;
using Business.Logic.Galera.Financeiro.Business.Logic.Galera.Financeiro;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Galera;
using Domain.Logic.Entities.Cadastro.PJ.Empresa;
using Domain.Logic.Entities.Galera;
using Domain.Logic.Entities.Galera.Financeiro;
using Repository.Logic.Modules.Galera.Financeiro;
using Repository.Logic.Modules.IGalera.IFinanceiro;

namespace Business.Logic.Galera.Financeiro
{
    public class AnuidadeEmpresaGaleraBusiness : BaseBusiness<AnuidadeEmpresaGaleraPoco>, IDisposable
    {
        private readonly FeriadoBusiness feriadoBusiness;
        private readonly EmpresaSistemaBusiness empresaSistemaBusiness;

        private IAnuidadeEmpresaGaleraRepository _repository;
        private IAnuidadeEmpresaGaleraRepository repository { get { return _repository ?? (_repository = new AnuidadeEmpresaGaleraRepository()); } }

        private BoletoGaleraBusiness _boletoBusiness;
        private BoletoGaleraBusiness boletoBusiness { get { return _boletoBusiness ?? (_boletoBusiness = new BoletoGaleraBusiness()); } }

        private ProfissionalGaleraBusiness _profissinalBusiness;
        private ProfissionalGaleraBusiness profissinalBusiness { get { return _profissinalBusiness ?? (_profissinalBusiness = new ProfissionalGaleraBusiness()); } }

        private ProfissionalEmpresaGaleraBusiness _profissionalEmpresaBusiness;
        private ProfissionalEmpresaGaleraBusiness profissionalEmpresaBusiness { get { return _profissionalEmpresaBusiness ?? (_profissionalEmpresaBusiness = new ProfissionalEmpresaGaleraBusiness()); } }

        private EmpresaGaleraBusiness _empresaBusiness;
        private EmpresaGaleraBusiness empresaBusiness { get { return _empresaBusiness ?? (_empresaBusiness = new EmpresaGaleraBusiness()); } }

        private readonly DateTime DataInicioAnuidade = new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, 0);
        private readonly DateTime DataFimAnuidade = new DateTime(DateTime.Now.Year, 3, 31, 23, 59, 59, 59);
        private readonly DateTime Now = DateTime.Now;
        public List<BoletoGaleraPoco> Boletos { get; set; }
        public EmpresaSistemaLegado Empresa { get; set; }
        public int Exercicio { get; set; }
        public string NumerosBoletos
        {
            get
            {
                return Boletos.Any() ? string.Join(",", Boletos.Select(b => b.Numero)) : string.Empty;
            }
        }

        public AnuidadeEmpresaGaleraBusiness()
        {
            feriadoBusiness = new FeriadoBusiness();
            empresaSistemaBusiness = new EmpresaSistemaBusiness();
        }

        public AnuidadeEmpresaGaleraPoco ObterAnuidade(int sequencial)
        {
            return repository.Obter(x => x.Sequencial == sequencial);
        }

        public List<AnuidadeEmpresaGaleraPoco> ObterTodos()
        {
            return repository.ObterTodos().ToList();
        }

        public List<AnuidadeEmpresaGaleraPoco> ObterAnuidades(string cnpj)
        {
            return repository.ObterSomente(a => a.Empresa.CNPJ == cnpj).ToList();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        public void ValidarAnuidade(string cnpj, bool validarComProfissional = true)
        {
            //if (new AnuidadeEmpresaBusiness().ExisteRenegociacaoAnuidade(cnpj)) return;

            if (!empresaBusiness.Existe(cnpj))
                return;

            Empresa = empresaBusiness.ObterPorCnpj(cnpj);

            if (Exercicio == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe o exercício!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (VerificarAnuidade())
            {
                if (validarComProfissional)
                    ValidarProfissionaisEmpresa();

                return;
            }

            BuscarParcelamento();
            if (ExisteBoletos)
            {
                if (!ParcelamentoEmDia)
                {
                    AdicionarMensagem(string.Format("A Empresa {0} - {1} está com Débito de Anuidade!", Empresa.CNPJ.FormatarCNPJ(), Empresa.RazaoSocial), ETipoMensagem.AVISO);
                    EhValido = false;
                    return;
                }

                if (validarComProfissional)
                    ValidarProfissionaisEmpresa();

                return;
            }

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
                            AdicionarMensagem(string.Format("A Empresa {0} - {1} está com Débito de Anuidade!", Empresa.CNPJ.FormatarCNPJ(), Empresa.RazaoSocial), ETipoMensagem.AVISO);
                            EhValido = false;
                            return;
                        }
                        if (validarComProfissional)
                            ValidarProfissionaisEmpresa();
                    }
                    else
                    {
                        AdicionarMensagem(string.Format("A Empresa {0} - {1} está com Débito de Anuidade!", Empresa.CNPJ.FormatarCNPJ(), Empresa.RazaoSocial), ETipoMensagem.AVISO);
                        EhValido = false;
                        return;
                    }
                }
                else
                {
                    AdicionarMensagem(string.Format("A Empresa {0} - {1} está com Débito de Anuidade!", Empresa.CNPJ.FormatarCNPJ(), Empresa.RazaoSocial), ETipoMensagem.AVISO);
                    EhValido = false;
                    return;
                }
            }

            if (Now <= DataFimAnuidade) return;

            AdicionarMensagem(string.Format("A Empresa {0} - {1} está com Débito de Anuidade!", Empresa.CNPJ.FormatarCNPJ(), Empresa.RazaoSocial), ETipoMensagem.AVISO);
            EhValido = false;
        }

        private void ValidarProfissionaisEmpresa()
        {
            var empresaEcreaBusiness = new EmpresaSistemaBusiness();
            var emp = empresaEcreaBusiness.Obter(Empresa.CNPJ);

            foreach (var prof in emp.ProfissionaisQuadroTecnicoValidos)
            {
                AnuidadeProfissionalGaleraBusiness anuidadeProfissional = new AnuidadeProfissionalGaleraBusiness
                {
                    UsuarioLogado = UsuarioLogado,
                    Exercicio = Exercicio
                };

                anuidadeProfissional.ValidarAnuidade(prof.ProfissionalSistema.CpfCnpj);
                AdicionarMensagens(anuidadeProfissional.ObterMensagens());
                EhValido = EhValido ? anuidadeProfissional.EhValido : EhValido;
            }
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

        public bool VerificarAnuidade()
        {
            return repository.Existe(a => a.ExercicioAnuidade == Exercicio && a.Empresa.CNPJ == Empresa.CNPJ);
        }

        public bool ExisteAnuidade(int exercicio, string numeroRegistro)
        {
            return repository.Existe(a => a.ExercicioAnuidade == exercicio && (a.NumeroRegistroEmpresa == numeroRegistro || a.NumeroRegistroEmpresa == (numeroRegistro + "P") || a.NumeroRegistroEmpresa == (numeroRegistro + "D")));
        }

        public void BuscarParcelamento()
        {
            if (Empresa == null) return;

            Boletos = boletoBusiness.ObterTodosParcelamento(Empresa.CNPJ, Exercicio.ToString(), ETipoEmissaoBoletoGalera.EMPRESA).ToList();
            ObterRetornosBancarios();
        }

        public void ObtemAnuidadesEmAberto(string cnpj)
        {
            Boletos = boletoBusiness.ObterTodosAnuidadesEmAberto(cnpj, ETipoEmissaoBoletoGalera.EMPRESA).ToList();
        }

        private bool ParcelamentoEmDia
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

        public DateTime? DataVencimentoProximoBoleto
        {
            get
            {
                if (!ExisteBoletos || !ParcelamentoEmDia) return null;

                var bb =
                    Boletos.FirstOrDefault(
                        b => b.Vencimento >= DateTime.Today && (!b.Baixado.HasValue || b.Baixado == new DateTime()));

                return bb?.Vencimento;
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

        public bool PagouAnuidadeAte31DeDezembroParaRenovacaoDoTerco(string cnpj, int exercicio)
        {
            EmpresaSistema empresaSistema = empresaSistemaBusiness.Obter(cnpj);
            DateTime dataLimite = feriadoBusiness.ObterDiaUtilMaisProximo(new DateTime(exercicio, 12, 31).AddDays(1));

            if (empresaSistema != null)
            {
                if (string.IsNullOrWhiteSpace(empresaSistema.NumeroVisto))
                {
                    Entidade = ObterAnuidades(cnpj).FirstOrDefault(x => x.ExercicioAnuidade == exercicio);
                    return Entidade != null && Entidade.DataPagamento != DateTime.MinValue && Entidade?.DataPagamento <= dataLimite;
                }

                BuscarBoletosDeAnuidadePagosComArquivoDeRetorno(cnpj, exercicio);

                if (!Boletos.Any())
                    return false;

                return Boletos.OrderBy(b => b.Parcela).Last().Retorno.DataPagamento <= dataLimite;
            }

            return false;
        }

        public DateTime ObterDataDePagamentoParaRenovacaoDoTerco(string cnpj, int exercicio)
        {
            EmpresaSistema empresaSistema = empresaSistemaBusiness.Obter(cnpj);

            if (string.IsNullOrWhiteSpace(empresaSistema.NumeroVisto))
            {
                Entidade = ObterAnuidades(cnpj).FirstOrDefault(x => x.ExercicioAnuidade == exercicio);
                return Entidade.DataPagamento.Value;
            }

            BuscarBoletosDeAnuidadePagosComArquivoDeRetorno(cnpj, exercicio);
            return Boletos.OrderBy(b => b.Parcela).Last().Retorno.DataPagamento.Value;
        }

        public void BuscarBoletosDeAnuidadePagosComArquivoDeRetorno(string cnpj, int? exercicio = null)
        {
            string exerciciostr = exercicio.HasValue ? exercicio.ToString() : string.Empty;
            string tipoServico = ((int)ETipoEmissaoBoletoGalera.EMPRESA).ToString();

            Boletos = boletoBusiness.ObterTodos().Where(b => new[] { (int)EServicoBoletoGalera.PESSOA_JURIDICA, (int)EServicoBoletoGalera.PESSOA_JURIDICA_EXERCICIO_ANTERIOR }.Contains(b.Servico)
            && b.TipoEmissao == tipoServico
            && b.Cpf == cnpj
            && (!exercicio.HasValue || (b.Anuidade1 == exerciciostr || b.Anuidade2 == exerciciostr || b.Anuidade3 == exerciciostr || b.Anuidade4 == exerciciostr || b.Anuidade5 == exerciciostr))).ToList();

            ObterRetornosBancarios();

            Boletos = Boletos.Where(b => b.Retorno != null).ToList();
        }
    }
}
