namespace Business.Logic.Fiscalizacao.Auto
{
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.Fiscalizacao.Poco;
    using FichaVisita;
    using System;
    using System.Linq;
    using System.Transactions;
    public partial class AutoInfracaoBusiness
    {
        public void Gerar(IrregularidadeAtividadeResponsavelFichaVisita irregularidade, EnderecoFiscalizacao endereco)
        {
            if (!PodeGerarAuto(irregularidade, irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj))
            {
                var irregularidadeAtividadeResponsavelFichaVisitaBusiness = new IrregularidadeAtividadeResponsavelFichaVisitaBusiness { UsuarioLogado = UsuarioLogado };
                irregularidadeAtividadeResponsavelFichaVisitaBusiness.NaoDeveGerarComunicadoOuAuto(irregularidade);
                EhValido = irregularidadeAtividadeResponsavelFichaVisitaBusiness.EhValido;
                AdicionarMensagens(irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (irregularidade.Comunicados.Any())
            {
                AdicionarQuebraDeRegra("O auto de infração deve ser gerado pelo comunicado!");
                return;
            }

            try
            {
                Entidade = new AutoInfracao(irregularidade, endereco, UsuarioLogado.UsuarioID);
                Entidade.CriterioCobrancaID = ObterCriterio(Entidade.CpfCnpj, irregularidade.IrregularidadeFiscalizada.Penalidade, true);
                if (!EstadoValido()) return;

                using (var transacao = new TransactionScope())
                {
                    Inserir();
                    if (EhValido)
                    {
                        transacao.Complete();
                        Entidade.Protocolo = _protocoloBussines.Entidade;
                        AdicionarMensagemDeSucesso($"Auto de Infração gerado {Entidade.Protocolo.ProtocoloFormatado} com sucesso!");
                    }
                    else
                    {
                        transacao.Dispose();
                        AdicionarQuebraDeRegra("Não foi possível gerar o Auto de Infração!");
                    }
                }
            }
            catch (Exception ex)
            {
                AdicionarQuebraDeRegra("Não foi possível gerar o Auto de Infração!");
                new NLogLogger().Error(ex);
            }
        }

        public bool PodeGerarAuto(IrregularidadeAtividadeResponsavelFichaVisita irregularidade, string cpfCnpj)
        {
            if (!irregularidade.IrregularidadeFiscalizada.PodeGerarAutoInfracao)
            {
                AdicionarQuebraDeRegra($"Não é permitido gerar Auto de Infração para a irregularidade {irregularidade.IrregularidadeFiscalizada.Nome}!");
                return EhValido;
            }

            // Restrição

            ValidarRestricaoPorTipo(ETipoRestricao.Decisão_Judicial________Impede_Fiscalização, cpfCnpj);
            ValidarRestricaoPorTipo(ETipoRestricao.Decisão_de_Câmara________Impede_Fiscalização, cpfCnpj);
            ValidarRestricaoPorTipo(ETipoRestricao.Profissional_ou_Empresa_Registrada_em_Outro_Conselho________Impede_Fiscalização, cpfCnpj);

            if (!EhValido) return false;

            if (irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.LocalObraServicoMotivoFiscalizacao.TipoRestricaoValorID.HasValue
                && _restricaoBusiness.TemRestricao(irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.LocalObraServicoMotivoFiscalizacao.TipoRestricaoValorID.Value, cpfCnpj))
            {
                AdicionarQuebraDeRegra($"Existe uma restrição {irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.LocalObraServicoMotivoFiscalizacao.TipoRestricao.Descricao} para o CPF/CNPJ de nº: {cpfCnpj.FormatarIeCpfCnpj()}!");
                return EhValido;
            }

            //Não pode duplicar por cpf/cnpj
            if (_comunicadoFiscalizacaoBusiness.IrregularidadesQueNaoPodemDuplicarPorCpfCnpj.Contains((EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpj)irregularidade.IrregularidadeFiscalizadaID))
                EhValido = !ExisteAutoGeradoQueNaoPodeDuplicar(cpfCnpj, irregularidade);

            //Não pode duplicar por cpf/cnpj no exercício
            if (EhValido && _comunicadoFiscalizacaoBusiness.IrregularidadesQueNaoPodemDuplicarPorCpfCnpjNoExercicio.Contains((EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpjNoExercicio)irregularidade.IrregularidadeFiscalizadaID))
                EhValido = !ExisteAutoGeradoNoExercicio(cpfCnpj, (EIrregularidadeFiscalizada)irregularidade.IrregularidadeFiscalizadaID);

            //Não pode duplicar por endereço
            if (EhValido)
            {
                //Tarefa nº 43157
                if (!string.IsNullOrEmpty(irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CartorioNumeroCedulaRural))
                    EhValido = !ExisteAutoGeradoParaCedulaPropriedadeRual(cpfCnpj, irregularidade);
                else
                    EhValido = !ExisteAutoGeradoPorEndereco(cpfCnpj, irregularidade);
            }

            if (!EhValido)
            {
                AdicionarQuebraDeRegra($"Já existe auto gerado para o Responsável {irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj.FormatarIeCpfCnpj()} - {irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Nome} com a irregularidade {((EIrregularidadeFiscalizada)irregularidade.IrregularidadeFiscalizadaID).Descricao()}!");
                return EhValido;
            }

            //validação removida pela solicitação das tarefas 42480 e 42815;
            //if (EhValido && irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.PessoaID.HasValue && irregularidade.IrregularidadeFiscalizadaID == (int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO)
            //    comunicadoFiscalizacaoBusiness.ValidarAnuidadeParaIrregularidadeAnuidadeEmAtraso(irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita);

            return EhValido;
        }

        private void ValidarRestricaoPorTipo(ETipoRestricao tipoRestricao, string cpfCnpj)
        {
            if (_restricaoBusiness.TemRestricao(tipoRestricao, cpfCnpj))
                AdicionarQuebraDeRegra($"Existe uma restrição ativa - {tipoRestricao.Descricao()} para o CPF/CNPJ de nº: {cpfCnpj.FormatarIeCpfCnpj()}!");
        }


        public bool ExisteAutoGeradoQueNaoPodeDuplicar(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidadeAtividadeResponsavelFichaVisita)
        {
            return _repository.ExisteAutoGeradoQueNaoPodeDuplicar(cpfCnpj, irregularidadeAtividadeResponsavelFichaVisita);
        }

        public bool ExisteAutoGeradoNoExercicio(string cpfCnpj, EIrregularidadeFiscalizada irregularidade)
        {
            return _repository.ExisteAutoGeradoNoExercicio(cpfCnpj, irregularidade);
        }

        public bool ExisteAutoGeradoPorEndereco(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidade)
        {
            return irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecosObraServico.Any(endereco => _repository.ExisteAutoGeradoPorEndereco(cpfCnpj, irregularidade, endereco));
        }

        public bool ExisteAutoGeradoParaCedulaPropriedadeRual(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidade)
        {
            return _repository.ExisteAutoGeradoParaCedulaPropriedadeRural(cpfCnpj, irregularidade);
        }

        public void ValidarGeracaoAutoPorFicha(GerarComunicadoAutoPoco model)
        {
            if (model.FichaVisitaID == 0)
            {
                AdicionarQuebraDeRegra("Informe a ficha de visita!");
                return;
            }

            if (!model.EnderecosAuto.Any() || model.EnderecosAuto.All(e => e.EnderecoAuto == null))
            {
                AdicionarQuebraDeRegra("Informe ao menos um endereço para o(s) Responsável(eis)!");
                return;
            }

            if (!model.Irregularidades.Any())
            {
                AdicionarQuebraDeRegra("Selecione a(s) irregularidade(s) para a geração de auto de infração!");
                return;
            }

            foreach (var endereco in model.EnderecosAuto.Where(e => e.EnderecoAuto != null))
            {
                endereco.EnderecoAuto.EstadoValido();
                if (!endereco.EnderecoAuto.EhValido) AdicionarMensagens(endereco.EnderecoAuto.ObterMensagens());

                EhValido = EhValido ? endereco.EnderecoAuto.EhValido : EhValido;
            }
        }
    }
}