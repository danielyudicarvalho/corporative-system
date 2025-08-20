namespace Application.Logic.Art.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using global::AutoMapper;
    using Interfaces.Modules.Art;
    using System.Collections.Generic;
    using ViewModel.Art;

    public class ConsultaArtApplication : BasePaginacaoSqlQueryApplication<PesquisaArtViewModel, Art>, IConsultaArtApplication
    {
        private readonly IArtRepository _repository;
        private readonly ITipoObraServicoArtRepository _tipoObraServicoArtRepository;

        public ConsultaArtApplication(IArtRepository repository, ITipoObraServicoArtRepository tipoObraServicoArtRepository)
        {
            _repository = repository;
            _tipoObraServicoArtRepository = tipoObraServicoArtRepository;
        }

        public new PesquisaArtViewModel ConsultarPaginacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoSql(viewModel, "art.ArtID", _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Arts = Mapper.Map<List<ResultadoPesquisaARTViewModel>>(_repository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "art.ArtID DESC", viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            SqlQuery.Append(@" FROM dbo.Art art ");

            if (usuarioLogado == null || usuarioLogado.GrupoAcessoID != (int)EGrupoAcesso.EXTERNO
                && (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional) || !string.IsNullOrWhiteSpace(viewModel.NomeProfissional) || !string.IsNullOrWhiteSpace(viewModel.NumeroRegistroVistoProfissional)))
            {
                if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional)
                    || !string.IsNullOrWhiteSpace(viewModel.NomeProfissional)
                    || !string.IsNullOrWhiteSpace(viewModel.NumeroRegistroVistoProfissional))
                    SqlQuery.Append(@" JOIN dbo.ProfissionalSistema profissional ON profissional.PessoaID = art.ProfissionalID
                    JOIN dbo.PessoaFisica pessoafisica ON pessoafisica.PessoaID = profissional.PessoaID
                    JOIN dbo.Pessoa pessoaprof ON pessoaprof.PessoaID = pessoafisica.PessoaID");
            }

            var informouPesquisaEndereco = !string.IsNullOrEmpty(viewModel.Logradouro) || viewModel.UFID.HasValue || viewModel.MunicipioID.HasValue || !string.IsNullOrEmpty(viewModel.Cep) || !string.IsNullOrEmpty(viewModel.Bairro);

            if (!string.IsNullOrWhiteSpace(viewModel.NomeContratante)
                || !string.IsNullOrWhiteSpace(viewModel.CpfCnpjContratante)
                || !string.IsNullOrEmpty(viewModel.NumeroConvenio)
                || informouPesquisaEndereco || viewModel.TipoArtValorID.HasValue)
            {
                SqlQuery.Append(" JOIN dbo.ContratanteArt contratante ON contratante.ArtID = art.ArtID");


                if (!string.IsNullOrEmpty(viewModel.NumeroConvenio) || informouPesquisaEndereco ||
                    viewModel.TipoArtValorID.HasValue)
                {
                    switch (viewModel.TipoArtValorID)
                    {
                        case ETipoArt.OBRA_SERVIÇO:
                            SqlQuery.Append(
                                @" JOIN dbo.ObraServicoArt obraservico ON obraservico.ContratanteArtID = contratante.ContratanteArtID");

                            if (informouPesquisaEndereco)
                            {
                                SqlQuery.Append(
                                    @" JOIN dbo.EnderecoArtObraServico endobraservico ON endobraservico.ObraServicoArtID = obraservico.ContratanteArtID
	                            JOIN dbo.EnderecoArt enderecoobraservico ON enderecoobraservico.EnderecoArtID = endobraservico.EnderecoArtID");

                                if (viewModel.UFID.HasValue)
                                    SqlQuery.Append(
                                        " JOIN dbo.Municipio municipioobraservico ON municipioobraservico.MunicipioID = enderecoobraservico.MunicipioID");
                            }

                            break;
                        case ETipoArt.MULTIPLA_MENSAL:
                            SqlQuery.Append(
                                @" JOIN dbo.ObraServicoArtMultiplaMensal multiplamensal ON multiplamensal.ContratanteArtID = contratante.ContratanteArtID");

                            if (informouPesquisaEndereco)
                            {
                                SqlQuery.Append(
                                    @" JOIN dbo.EnderecoArt enderecocontratante ON enderecocontratante.EnderecoArtID = contratante.EnderecoArtID ");

                                if (viewModel.UFID.HasValue)
                                    SqlQuery.Append(
                                        " JOIN dbo.Municipio municipiocontratante ON municipiocontratante.MunicipioID = enderecocontratante.MunicipioID");
                            }

                            break;
                        case ETipoArt.CARGO__FUNÇÃO:
                            SqlQuery.Append(
                                @" JOIN dbo.VinculoContratual cargofuncao ON cargofuncao.ContratanteArtID = contratante.ContratanteArtID
	                        JOIN dbo.EnderecoArt enderecocargofuncao ON enderecocargofuncao.EnderecoArtID = cargofuncao.EnderecoArtID");

                            if (viewModel.UFID.HasValue)
                                SqlQuery.Append(
                                    " JOIN dbo.Municipio municipioargofuncao ON municipioargofuncao.MunicipioID = enderecocargofuncao.MunicipioID");
                            break;
                    }
                }
            }


            if (viewModel.AtividadeArtID.HasValue || viewModel.TipoObraServicoArtID.HasValue)
                SqlQuery.Append(" JOIN dbo.AtividadeTecnicaArt atividade ON atividade.ArtID = art.ArtID");

            if (!string.IsNullOrWhiteSpace(viewModel.CnpjContratada) || !string.IsNullOrWhiteSpace(viewModel.NomeContratada))
            {
                SqlQuery.Append(@" JOIN dbo.EmpresaSistema empresasistema ON empresasistema.PessoaID = art.EmpresaContratadaID
                    JOIN dbo.PessoaJuridica pessoajuridica ON pessoajuridica.PessoaID = empresasistema.PessoaID
                    JOIN dbo.Pessoa contratada ON contratada.PessoaID = pessoajuridica.PessoaID");
            }

            if (!string.IsNullOrEmpty(viewModel.NossoNumero))
            {
                SqlQuery.Append(@" JOIN dbo.Titulo titulofin ON titulofin.TituloID = art.TituloID
	                JOIN dbo.Guia guia ON guia.TituloID = titulofin.TituloID
	                JOIN dbo.Boleto boleto ON boleto.BoletoID = guia.BoletoID");
            }

            SqlQuery.Append(" WHERE art.Excluido = 0");


            if (usuarioLogado != null && usuarioLogado.EhEmpresaSistema)
            {
                SqlQuery.Append($" AND art.EmpresaContratadaID = {usuarioLogado.PessoaJuridicaID}");
                SqlQuery.Append($" AND art.SituacaoValorID IN ({ESituacaoART.ATIVA.ToInt32()},{ESituacaoART.BAIXADA.ToInt32()})");
            }
            else if (usuarioLogado != null && usuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO)
                SqlQuery.Append($" AND art.ProfissionalID = {usuarioLogado.PessoaID}");
            else
            {
                viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
                if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional))
                    SqlQuery.Append($" AND (pessoaprof.CpfCnpj = '{viewModel.CpfProfissional}' OR art.CpfProfissional = '{viewModel.CpfProfissional}')");

                if (!string.IsNullOrWhiteSpace(viewModel.NomeProfissional))
                    SqlQuery.Append($" AND (pessoaprof.Nome LIKE '%{viewModel.NomeProfissional}%' OR art.NomeProfissional LIKE '%{viewModel.NomeProfissional}%')");

                if (!string.IsNullOrWhiteSpace(viewModel.NumeroRegistroVistoProfissional))
                {
                    SqlQuery.Append($@" AND (profissional.NumeroRegistro LIKE '%{viewModel.NumeroRegistroVistoProfissional}%' OR profissional.NumeroVisto LIKE '%{viewModel.NumeroRegistroVistoProfissional}%'
                        OR art.NumeroRegistroProfissional LIKE '%{viewModel.NumeroRegistroVistoProfissional}%' OR art.NumeroVistoProfissional LIKE '%{viewModel.NumeroRegistroVistoProfissional}%')");
                }
            }

            if (!string.IsNullOrWhiteSpace(viewModel.Numero) && viewModel.Numero.Length > 2)
                SqlQuery.Append($" AND art.Numero LIKE '{viewModel.Numero}%'");

            if (!string.IsNullOrWhiteSpace(viewModel.NomeContratante))
                SqlQuery.Append($" AND contratante.NomeContratante LIKE '%{viewModel.NomeContratante}%'");

            viewModel.CpfCnpjContratante = viewModel.CpfCnpjContratante.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjContratante))
                SqlQuery.Append($" AND contratante.CpfCnpjContratante = '{viewModel.CpfCnpjContratante}'");

            if (!string.IsNullOrWhiteSpace(viewModel.NomeProprietario))
                SqlQuery.Append($" AND obraservico.NomeProprietario LIKE '%{viewModel.NomeProprietario}%'");

            viewModel.CpfCnpjProprietario = viewModel.CpfCnpjProprietario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjProprietario))
                SqlQuery.Append($" AND obraservico.CpfCnpjProprietario = '{viewModel.CpfCnpjProprietario}'");

            viewModel.CnpjContratada = viewModel.CnpjContratada.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CnpjContratada))
                SqlQuery.Append($" AND (contratada.CpfCnpj = '{viewModel.CnpjContratada}' OR art.CnpjEmpresaContratada = '{viewModel.CnpjContratada}')");

            if (!string.IsNullOrWhiteSpace(viewModel.NomeContratada))
                SqlQuery.Append($" AND (contratada.Nome LIKE '%{viewModel.NomeContratada}%' OR art.NomeEmpresaContratada LIKE '%{viewModel.NomeContratada}%')");

            if (viewModel.DataConclusaoInicial.HasValue && viewModel.DataConclusaoFinal.HasValue)
            {
                viewModel.DataConclusaoFinal = viewModel.DataConclusaoFinal.Value.AddDays(1);
                SqlQuery.Append($" AND art.DataConclusao BETWEEN '{viewModel.DataConclusaoInicial.Value:yyyy-MM-dd}' AND '{viewModel.DataConclusaoFinal:yyyy-MM-dd}'");
            }
            else if (viewModel.DataConclusaoInicial.HasValue)
                SqlQuery.Append($" AND art.DataConclusao >= '{viewModel.DataConclusaoInicial.Value:yyyy-MM-dd}'");
            else if (viewModel.DataConclusaoFinal.HasValue)
            {
                viewModel.DataConclusaoFinal = viewModel.DataConclusaoFinal.Value.AddDays(1);
                SqlQuery.Append($" AND art.DataConclusao < '{viewModel.DataConclusaoFinal.Value:yyyy-MM-dd}'");
            }

            if (viewModel.SituacaoValorID.HasValue)
                SqlQuery.Append($" AND art.SituacaoValorID = {(int)viewModel.SituacaoValorID}");

            if (viewModel.TipoArtValorID.HasValue)
                SqlQuery.Append($" AND art.TipoArtValorID = {(int)viewModel.TipoArtValorID}");

            if (viewModel.EhAposteriori)
                SqlQuery.Append(" AND art.EhAposteriori = 1");

            if (!string.IsNullOrEmpty(viewModel.NossoNumero))
                SqlQuery.Append($" AND boleto.NossoNumero = '{viewModel.NossoNumero}'");

            if (viewModel.ArtID.HasValue)
                SqlQuery.Append($" AND art.ArtID = {viewModel.ArtID}");

            if (!string.IsNullOrEmpty(viewModel.NumeroConvenio))
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        SqlQuery.Append($" AND obraservico.NumeroConvenio = '{viewModel.NumeroConvenio}'");
                        break;
                    case ETipoArt.MULTIPLA_MENSAL:
                        SqlQuery.Append($" AND multiplamensal.NumeroConvenio = '{viewModel.NumeroConvenio}'");
                        break;
                }
            }

            if (!string.IsNullOrEmpty(viewModel.Logradouro))
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        SqlQuery.Append($" AND enderecoobraservico.Logradouro LIKE '%{viewModel.Logradouro}%'");
                        break;
                    case ETipoArt.MULTIPLA_MENSAL:
                        SqlQuery.Append($" AND enderecocontratante.Logradouro LIKE '%{viewModel.Logradouro}%'");
                        break;
                    case ETipoArt.CARGO__FUNÇÃO:
                        SqlQuery.Append($" AND enderecocargofuncao.Logradouro LIKE '%{viewModel.Logradouro}%'");
                        break;
                }
            }

            if (!string.IsNullOrEmpty(viewModel.Bairro))
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        SqlQuery.Append($" AND enderecoobraservico.Bairro LIKE '%{viewModel.Bairro}%'");
                        break;
                    case ETipoArt.MULTIPLA_MENSAL:
                        SqlQuery.Append($" AND enderecocontratante.Bairro LIKE '%{viewModel.Bairro}%'");
                        break;
                    case ETipoArt.CARGO__FUNÇÃO:
                        SqlQuery.Append($" AND enderecocargofuncao.Bairro LIKE '%{viewModel.Bairro}%'");
                        break;
                }
            }

            if (!string.IsNullOrEmpty(viewModel.NumeroLogradouro))
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        SqlQuery.Append($" AND enderecoobraservico.Numero LIKE '%{viewModel.NumeroLogradouro}%'");
                        break;
                    case ETipoArt.MULTIPLA_MENSAL:
                        SqlQuery.Append($" AND enderecocontratante.Numero LIKE '%{viewModel.NumeroLogradouro}%'");
                        break;
                    case ETipoArt.CARGO__FUNÇÃO:
                        SqlQuery.Append($" AND enderecocargofuncao.Numero LIKE '%{viewModel.NumeroLogradouro}%'");
                        break;
                }
            }

            if (viewModel.UFID.HasValue)
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        SqlQuery.Append($" AND municipioobraservico.UnidadeFederativaID = {(int)viewModel.UFID}");
                        break;
                    case ETipoArt.MULTIPLA_MENSAL:
                        SqlQuery.Append($" AND municipiocontratante.UnidadeFederativaID = {(int)viewModel.UFID}");
                        break;
                    case ETipoArt.CARGO__FUNÇÃO:
                        SqlQuery.Append($" AND municipioargofuncao.UnidadeFederativaID = {(int)viewModel.UFID}");
                        break;
                }
            }

            if (viewModel.MunicipioID.HasValue)
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        SqlQuery.Append($" AND enderecoobraservico.MunicipioID = {viewModel.MunicipioID}");
                        break;
                    case ETipoArt.MULTIPLA_MENSAL:
                        SqlQuery.Append($" AND enderecocontratante.MunicipioID = {viewModel.MunicipioID}");
                        break;
                    case ETipoArt.CARGO__FUNÇÃO:
                        SqlQuery.Append($" AND enderecocargofuncao.MunicipioID = {viewModel.MunicipioID}");
                        break;
                }
            }

            viewModel.Cep = viewModel.Cep.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.Cep))
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        SqlQuery.Append($" AND enderecoobraservico.Cep = '{viewModel.Cep}'");
                        break;
                    case ETipoArt.MULTIPLA_MENSAL:
                        SqlQuery.Append($" AND enderecocontratante.Cep = '{viewModel.Cep}'");
                        break;
                    case ETipoArt.CARGO__FUNÇÃO:
                        SqlQuery.Append($" AND enderecocargofuncao.Cep = '{viewModel.Cep}'");
                        break;
                }
            }

            if (viewModel.AtividadeArtID.HasValue)
                SqlQuery.Append($" AND atividade.AtividadeArtID = {viewModel.AtividadeArtID}");

            if (!viewModel.TipoObraServicoArtID.HasValue) return;

            var tipoObraServico = _tipoObraServicoArtRepository.ObterPorID(viewModel.TipoObraServicoArtID.Value);
            SqlQuery.Append(tipoObraServico.TipoObraServicoArtPaiID.HasValue
                ? $" AND atividade.TipoObraServicoArtID = {tipoObraServico.TipoObraServicoArtPaiID} AND atividade.TipoObraServicoComplementoArtID = {tipoObraServico.TipoObraServicoArtID}"
                : $" AND atividade.TipoObraServicoArtID = {tipoObraServico.TipoObraServicoArtID}");
        }

        protected override string ColunasSelecionadas()
        {
            return @"art.ArtID,
                art.TipoArtValorID,
                art.Numero,
                art.ArtComplementarID,
                art.ArtSubstituidaID,
                art.ArtVinculadaID,
                art.NumeroArtVinculada,
                art.TipoVinculoParticipacaoTecnicaValorID,
                art.TipoParticipacaoTecnicaValorID,
                art.EmpresaContratadaID,
                art.ProfissionalID,
                art.Observacao,
                art.EntidadeClasseID,
                art.Lei9307,
                art.Decreto5296,
                art.PossuiContratosSubEmpreitada,
                TituloFinanceiroID = art.TituloID,
                art.DataConclusao,
                art.DataCadastro,
                art.DataAtualizacao,
                art.SituacaoValorID,
                art.DataBaixa,
                art.DataCancelamento,
                art.EhAposteriori,
                art.NumeroArtSubstituida,
                art.UsuarioAprovouDeferiuSubID,
                art.Excluido,
                art.DataExclusao,
                art.MotivoIndeferimentoSubstituicao,
                art.ValorPrimeiraSubstituicaoLegado,
                art.MotivoCancelamentoValorID,
                art.UsuarioCancelamentoID,
                art.FaixaContrato,
                art.FaixaCriterioCobrancaID,
                art.NumeroSubstituicoes,
                art.FaixaPagamento,
                art.DataTransmissao,
                art.DataTransmissaoAnulacao,
                art.DataTransmissaoBaixa,
                art.DataTransmissaoCancelamento,
                art.UsuarioAtualizacaoID,
                art.CpfProfissional,
                art.RnpProfissional,
                art.NomeProfissional,
                art.NumeroRegistroProfissional,
                art.NumeroVistoProfissional,
                art.CnpjEmpresaContratada,
                art.NomeEmpresaContratada,
                art.RazaoSocialEmpresaContratada,
                art.NumeroRegistroEmpresaContratada,
                art.NumeroVistoEmpresaContratada,
                art.CnpjEntidadeClasse,
                art.NomeEntidadeClasse,
                art.RazaoSocialEntidadeClasse,
                art.PassoAtual,
                art.PassoAtualDescricao, 
                art.MaiorPasso, 
                art.MaiorPassoDescricao,
                art.SubstituicaoDoSistemaLegado,
                art.QtdMaximaRA,
                art.SaldoRA,
                art.DataValidadeSaldoRA,
                art.DataBaixaSaldoRA,
                art.UsuarioBaixaSaldoRAID";
        }

        protected override string SelectComParametrosDaConsulta()
        {
            var sqlSelect = $@"SELECT DISTINCT {ColunasSelecionadas()} {SqlQuery}";
            return sqlSelect;
        }
    }
}