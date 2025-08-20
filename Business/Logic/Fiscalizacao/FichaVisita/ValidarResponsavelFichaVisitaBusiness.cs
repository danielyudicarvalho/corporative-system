namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Cadastro.PJ;
    using System.Linq;
    using static System.String;

    public partial class ResponsavelFichaVisitaBusiness
    {
        private readonly ETipoResponsavelFiscalizacao[] tiposQuePodemAdicionarIrregularidadeQuandoNaoForDoSistema = { ETipoResponsavelFiscalizacao.EMPRESA, ETipoResponsavelFiscalizacao.PROFISSIONAL, ETipoResponsavelFiscalizacao.LEIGO };

        public void EstadoValidoAbaResponsavel(FichaVisita fichaVisita)
        {
            var responsaveis = fichaVisita.Responsaveis.ToList();
            if (!responsaveis.Any())
            {
                AdicionarQuebraDeRegra("Aba Responsável: A Ficha de Visita não pode ser concluída, pois não existem responsáveis cadastrados!");
                return;
            }

            if (responsaveis.Count > 1)
            {
                AdicionarQuebraDeRegra("Aba Responsável: A Ficha de Visita não pode ser concluída, pois possui mais de um responsável cadastrado!");
                return;
            }

            // profissionais/empresas com irregularidade
            var tiposResponsaveisQuePodemSerGeradosComunidados = new[] { ETipoResponsavelFiscalizacao.EMPRESA, ETipoResponsavelFiscalizacao.PROFISSIONAL };
            if (responsaveis.Any(r => r.TipoResponsavelValorID != null && tiposResponsaveisQuePodemSerGeradosComunidados.Contains(r.TipoResponsavelValorID.Value) && r.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any())))
            {
                // se existir profissionais/empresas com irregularidades, tem que ter pelo menos o NOME do contratante ou proprietário.
                if (IsNullOrEmpty(fichaVisita.NomeContratante) && IsNullOrEmpty(fichaVisita.NomeProprietario))
                {
                    AdicionarQuebraDeRegra("Existe um ou mais profissionais/empresas com irregularidade cadastrada, por isso é obrigatório ser preenchido pelo menos o NOME do Contratante ou do Proprietário!");
                    return;
                }
            }

            foreach (var responsavel in responsaveis)
            {
                if (!responsavel.Atividades.Any())
                {
                    responsavel.MensagemValidacao.Add("Responsável não possui atividade cadastrada!");
                    EhValido = false;
                }

                if (responsavel.Atividades.Any(x => !x.AtividadeFiscalizadaID.HasValue || !x.ModalidadeValorID.HasValue || x.FaseExecucaoFiscalizacao == null))
                {
                    responsavel.MensagemValidacao.Add("Existe atividade cadastrada com informação pendente a ser preenchida!");
                    EhValido = false;
                }

                //Luis pediu para retirar no dia 10/08/2017
                //if (responsavel.Atividades.Any(x => x.AtividadeFiscalizadaID.HasValue && (x.Area == null || x.Area <= 0)))
                //{
                //    responsavel.MensagemValidacao.Add("Existe atividade cadastrada com informação pendente sobre a área!");
                //    EhValido = false;
                //}

                if (responsavel.Atividades.Any(x => x.Area.HasValue && !x.UnidadeMedidaAreaID.HasValue))
                {
                    responsavel.MensagemValidacao.Add("Existe atividade cadastrada com a área informada e sem unidade de medida informada!");
                    EhValido = false;
                }

                if (responsavel.Atividades.Any(x => !x.Area.HasValue && x.UnidadeMedidaAreaID.HasValue))
                {
                    responsavel.MensagemValidacao.Add("Existe atividade cadastrada com a unidade de medida informada e sem a área informada!");
                    EhValido = false;
                }

                if (responsavel.Atividades.Any(x => x.TipoExecucaoValorID == ETipoExecucao.Obra && x.NumeroPavimentos <= 0))
                {
                    responsavel.MensagemValidacao.Add("Existe atividade cadastrada do tipo Obra e com informação pendente sobre o Número de Pavimentos!");
                    EhValido = false;
                }

                ValidarSeNomeResponsavelCorrespondeAoCadastradoNoEcrea(responsavel);
            }

            ValidarResponsaveisSistema(ref responsaveis);
            ValidarResponsaveisNaoSaoDoSistema(ref responsaveis);

            if (!EhValido && responsaveis.Any(r => r.MensagemValidacao.Any()))
                AdicionarQuebraDeRegra($"Aba Responsável: Existe inconsistência!");
        }

        private void ValidarResponsaveisSistema(ref List<ResponsavelFichaVisita> responsaveis)
        {
            var responsaveisSistema = responsaveis.Where(x => x.EhDoSistema).ToList();
            if (!responsaveisSistema.Any()) return;

            foreach (var responsavel in responsaveisSistema)
            {
                if (responsavel.Atividades.Any(x => (!x.AtividadeFiscalizadaID.HasValue || !x.TipoExecucaoValorID.HasValue || !x.FaseExecucaoFiscalizacaoID.HasValue) && x.ArtsRrtsAtividadeResponsavelFichaVisita.Any()))
                {
                    responsavel.MensagemValidacao.Add("Existe atividade cadastrada com ART lançada e com informação pendente a ser preenchida!");
                    EhValido = false;
                }

                if (responsavel.Atividades.Any(x => x.AtividadeFiscalizadaID.HasValue && x.ArtsRrtsAtividadeResponsavelFichaVisita.Any(y => y.ArtID.HasValue) && x.ArtsRrtsAtividadeResponsavelFichaVisita.Any(y => !new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA }.Contains(y.Art.SituacaoValorID))))
                {
                    responsavel.MensagemValidacao.Add("Existe ART com situação diferente de ativa ou baixada.");
                    EhValido = false;
                }

                var pessoa = pessoaBusiness.Obter(responsavel.PessoaID.Value);

                if (pessoa is ProfissionalSistema profissional)
                {
                    var responsavelParaReferencia = responsavel;
                    ValidarResponsavelProfissionalSistema(ref responsavelParaReferencia, profissional);
                }
                else if (!(pessoa is EmpresaSistema empresa))
                {
                    responsavel.MensagemValidacao.Add("Esse profissional não é profissional do sistema CREA-MS!");
                    EhValido = false;
                }
            }
        }
        private void ValidarResponsavelEmpresaSistema(ref List<ResponsavelFichaVisita> responsaveis, ref ResponsavelFichaVisita responsavel, EmpresaSistema empresa)
        {
            ValidarResponsavelEmpresaSistemaAnuidade(ref responsavel, empresa);

            //Removida pela tarefa 42996
            //ValidarResponsavelEmpresaSistemaQuadroTecnico(ref responsaveis, ref responsavel, empresa);
        }
        private void ValidarResponsavelEmpresaSistemaQuadroTecnico(ref List<ResponsavelFichaVisita> responsaveis, ref ResponsavelFichaVisita responsavel, EmpresaSistema empresa)
        {
            var profissionaisAnuidadeAtrasada = empresaSistemaBusiness.ObterQuadroTecnicoAtivoComAnuidadeAtrasada(empresa.PessoaID);
            if (profissionaisAnuidadeAtrasada == null && !profissionaisAnuidadeAtrasada.Any()) return;

            foreach (var quadroTecnico in profissionaisAnuidadeAtrasada)
            {
                var resp = responsaveis.FirstOrDefault(x => x.CpfCnpj == quadroTecnico.CpfCnpj);
                if (resp != null) continue;

                responsavel.MensagemValidacao.Add($@"Empresa possui um profissional no Quadro Técnico que não esta com a anuidade em dia! Profissional {quadroTecnico.CpfCnpj.FormatarIeCpfCnpj()} - {quadroTecnico.Nome} deve ser lançado como Responsável com irregularidade {EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO.Descricao()}!");
                EhValido = false;
            }
        }
        private void ValidarResponsavelEmpresaSistemaAnuidade(ref ResponsavelFichaVisita responsavel, EmpresaSistema empresa)
        {
            if (empresa.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.INATIVA)
            {
                if (!empresa.EhVisto && !responsavel.Atividades.Any(x => x.IrregularidadesFiscalizadas.Any(i => EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PESSOA_JURÍDICA_COM_REGISTRO_CANCELADO == (EIrregularidadeFiscalizada)i.IrregularidadeFiscalizadaID)))
                {
                    // esta inativo e  nao tem uma dessas irr cadastradas
                    responsavel.MensagemValidacao.Add($"Empresa está INATIVA e não tem irregularidade {EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PESSOA_JURÍDICA_COM_REGISTRO_CANCELADO.Descricao()} lançada!");
                    EhValido = false;
                }

                //Tarefa 85763 - Retirar a validacao para empresas que possuem VISTO INATIVO
                //if (empresa.EhVisto && !responsavel.Atividades.Any(x => x.IrregularidadesFiscalizadas.Any(i => EIrregularidadeFiscalizada.AUSÊNCIA_DE_VISTO_DE_REGISTRO_______DE_PROFISSIONAL_OU_DE_PESSOA_JURÍDICA == (EIrregularidadeFiscalizada)i.IrregularidadeFiscalizadaID)))
                //{
                //    // esta inativo e  nao tem uma dessas irr cadastradas
                //    responsavel.MensagemValidacao.Add($"Empresa {empresa.TipoEmpresaSistemaValorID.Descricao()} está INATIVA e não tem irregularidade {EIrregularidadeFiscalizada.AUSÊNCIA_DE_VISTO_DE_REGISTRO_______DE_PROFISSIONAL_OU_DE_PESSOA_JURÍDICA.Descricao()} lançada!");
                //    EhValido = false;
                //}

                if (responsavel.Atividades.Any(x => x.IrregularidadesFiscalizadas.Any())) return;

                responsavel.MensagemValidacao.Add("Empresa está inativa e não tem irregularidade cadastrada!");
                EhValido = false;
            }
            else // ESituacaoEmpresaSistema.ATIVA
            {
                //Removida pela tarefa 42996
                //var anuidadeEmpresa = new AnuidadeEmpresa();
                //anuidadeEmpresa.EstaEmDiaComAnuidade(empresa);

                // nao esta em dia
                //if (!anuidadeEmpresa.EhValido)
                //{
                //    if (!responsavel.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any(i => i.IrregularidadeFiscalizadaID == (int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO)))
                //    {
                //        responsavel.MensagemValidacao.Add($"Empresa NÃO esta com a ANUIDADE em dia e NÃO possui a irregularidade {EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO.Descricao()} cadastrada!");
                //        EhValido = false;
                //    }
                //}
            }
        }
        private void ValidarResponsavelProfissionalSistema(ref ResponsavelFichaVisita responsavel, ProfissionalSistema profissional)
        {
            //Removida pela tarefa nº: 42480
            //ValidarResponsavelProfissionalSistemaAnuidade(ref responsavel, profissional);
            //if (!responsavel.Atividades.Any()) return;

            // nao tem arts e nao tem irregularidade cadastrada       
            if (responsavel.Atividades.Any(x => !x.ArtsRrtsAtividadeResponsavelFichaVisita.Any() && !x.IrregularidadesFiscalizadas.Any()))
            {
                responsavel.MensagemValidacao.Add("Existe atividade sem ART e irregularidade cadastrada!");
                EhValido = false;
            }

            // tem irregularidade e nao tem end corresp
            if (responsavel.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any()) && !responsavel.EnderecoFiscalizacaoID.HasValue && !profissional.PossuiEnderecoCorrespondenciaAtivo())
            {
                if (IsNullOrEmpty(responsavel.ObservacaoEndereco))
                {
                    responsavel.MensagemValidacao.Add("Profissional tem irregularidades cadastradas, não tem endereço corresponência e não foi lançado uma observação sobre o endereço do responsável!");
                    EhValido = false;
                }
            }
        }
        private void ValidarResponsavelProfissionalSistemaAnuidade(ref ResponsavelFichaVisita responsavel, ProfissionalSistema profissional)
        {
            if (profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.INATIVO)
            {
                if (!responsavel.Atividades.Any(x => x.IrregularidadesFiscalizadas.Any(i => new[]
                {
                    (int) EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PROFISSIONAL_COM_REGISTRO_SUSPENSO,
                    (int) EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PROFISSIONAL_COM_REGISTRO_CANCELADO
                }.Contains(i.IrregularidadeFiscalizadaID))))
                {
                    responsavel.MensagemValidacao.Add($"Profissional está inativo e não tem irregularidade {EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PROFISSIONAL_COM_REGISTRO_SUSPENSO.Descricao()} ou {EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PROFISSIONAL_COM_REGISTRO_CANCELADO.Descricao()} cadastrada!");
                    EhValido = false;
                }

                if (!responsavel.Atividades.Any(x => x.IrregularidadesFiscalizadas.Any()))
                {
                    responsavel.MensagemValidacao.Add("Profissional está inativo e não tem irregularidade cadastrada!");
                    EhValido = false;
                }
            }
            else // ESituacaoProfissionalSistema.ATIVO
            {
                profissional.EstaEmDiaComAnuidade();
                if (!profissional.EhValido)
                {
                    if (!responsavel.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any(i => i.IrregularidadeFiscalizadaID == (int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO)))
                    {
                        responsavel.MensagemValidacao.Add($"Profissional não esta com a anuidade em dia e não possui a irregularidade {EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO.Descricao()} cadastrada!");
                        EhValido = false;
                    }
                }
            }
        }
        private void ValidarResponsaveisNaoSaoDoSistema(ref List<ResponsavelFichaVisita> responsaveis)
        {
            var responsaveisNaoSaoDoSistema = responsaveis.Where(x => x.EhDoSistema == false).ToList();

            foreach (var responsavel in responsaveisNaoSaoDoSistema.Where(x => !x.TipoResponsavelValorID.HasValue))
            {
                responsavel.MensagemValidacao.Add($"É necessario informar o tipo do responsável para o responsável {responsavel.Nome} quando o mesmo não for do sistema e-Crea!");
                EhValido = false;
            }

            if (!EhValido) return;

            if (!responsaveisNaoSaoDoSistema.Any()) return;

            ValidarResponsaveisNaoSaoDoSistemaLEIGO(ref responsaveis, ref responsaveisNaoSaoDoSistema);
            foreach (var responsavel in responsaveisNaoSaoDoSistema.Where(x => !tiposQuePodemAdicionarIrregularidadeQuandoNaoForDoSistema.Contains(x.TipoResponsavelValorID.Value) && x.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any())))
            {
                responsavel.MensagemValidacao.Add($"Não é permitido adicionar irregularidade quando o responsável for do tipo {responsavel.TipoResponsavelValorID.Descricao()}!");
                EhValido = false;
            }
        }


        private void ValidarSeNomeResponsavelCorrespondeAoCadastradoNoEcrea(ResponsavelFichaVisita responsavel)
        {
            var pessoBD = pessoaBusiness.ObterPorCpfCnpj(responsavel.CpfCnpj);

            if(pessoBD == null || IsNullOrEmpty(responsavel.Nome)) return;

            if(responsavel.Nome.EhIgual(pessoBD.Nome) || pessoBD is PessoaJuridica juridica && juridica.RazaoSocial.EhIgual(responsavel.Nome)) return;

            responsavel.MensagemValidacao.Add($"O nome ({responsavel.Nome}) informado para o responsável está divergente do cadastro do sistema e-crea pois já existe um registro com esse {(responsavel.CpfCnpj.ValidarCPF() ? "CPF " : "CNPJ ")}{responsavel.CpfCnpj.FormatarIeCpfCnpj()}, caso o nome correto for o da FV será necessário editar o cadastro, senão utilizar o nome ({pessoBD.Nome})!");
            EhValido = false;
        }

        private void ValidarResponsaveisNaoSaoDoSistemaLEIGO(ref List<ResponsavelFichaVisita> responsaveis, ref List<ResponsavelFichaVisita> responsaveisNaoDoSistema)
        {
            ///////////////////////////////////////////////////////////////////////////
            // existe leigo // tem que ter irregularidade lançada para o contratante //
            ///////////////////////////////////////////////////////////////////////////
            var leigos = responsaveisNaoDoSistema.Where(x => x.TipoResponsavelValorID == ETipoResponsavelFiscalizacao.LEIGO);

            if (!leigos.Any()) return;

            //Alterado conforme a tarefa 38643: o Sistema está permitindo concluir ficha ( 28285 - exemplo) sendo um leigo 
            //e não tendo sido lançado nenhuma irregularidade.
            //foreach (var leigo in leigos.Where(l => l.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any())))
            //{
            //    if (string.IsNullOrEmpty(leigo.CpfCnpj) || string.IsNullOrEmpty(leigo.Nome))
            //    {
            //        leigo.MensagemValidacao.Add("Responsável possui irregularidade, por isso deve ter CPF/CNPJ e Nome preenchidos!");
            //        EhValido = false;
            //    }
            //}
            // Alterado conforme a tarefa 38643: o Sistema está permitindo concluir ficha( 28285 - exemplo) sendo um leigo
            foreach (var leigo in leigos)
            {
                if (IsNullOrEmpty(leigo.CpfCnpj) || IsNullOrEmpty(leigo.Nome))
                {
                    leigo.MensagemValidacao.Add("Leigo deve ter CPF/CNPJ e Nome preenchidos!");
                    EhValido = false;
                }

                if (leigo.CpfCnpj.ValidarCPF() && !leigo.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any(i => i.IrregularidadeFiscalizadaID == (int)EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__LEIGOS)))
                {
                    leigo.MensagemValidacao.Add($"Existe LEIGO cadastrado como responsável e não possui a irregularidade {EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__LEIGOS.Descricao()} cadastrada!");
                    EhValido = false;
                }
                //Incluído pela Tarefa nº 38739 
                else if (leigo.CpfCnpj.ValidarCnpj() && !leigo.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any()))
                {
                    leigo.MensagemValidacao.Add("Existe LEIGO PJ cadastrado como responsável e não possui a irregularidade cadastrada!");
                    EhValido = false;
                }

               
            }

            //Removida pela tarefa nº: 29482
            //// valida irregularidade para contratante
            //var contratante = responsaveis.FirstOrDefault(x => x.EhContratante);
            //if (contratante == null)
            //{
            //    AdicionarMensagem("Existe LEIGO cadastrado como responsável e o CONTRATANTE não esta cadastrado como responsável para receber as irregularidades!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            //    EhValido = false;
            //}
            //else
            //{
            //    //somente validar quando for pessoa fisica
            //    if (contratante.CpfCnpj.ValidarCPF() && !contratante.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any(i => i.IrregularidadeFiscalizadaID == (int)EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__LEIGOS)))
            //    {
            //        contratante.MensagemValidacao.Add($"Existe LEIGO cadastrado como responsável e o CONTRATANTE não possui a irregularidade {EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__LEIGOS.Descricao()} cadastrada!");
            //        EhValido = false;
            //    }
            //}
        }
    }
}