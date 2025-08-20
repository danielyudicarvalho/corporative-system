namespace Business.Logic.Cadastro.ProfissionalSistema
{
    public partial class ProfissionalSistemaBusiness
    {
        /*
         TFS  Task 3202:Item 2 - Excepcionalidade e Visto para Licitação

        public bool DeveRequererExcepcionalidade(ProfissionalSistema profissionalSistema, SolicitacaoPessoaJuridica solicitacaoPessoaJuridica, int cargaHorariaTrabalhada, int? solicitacaoExcepcionalidadeID)
        {
            return DeveRequererExcepcionalidadePorSomatoriaDeHorasArts(profissionalSistema, solicitacaoPessoaJuridica, cargaHorariaTrabalhada, solicitacaoExcepcionalidadeID);
        }

        private bool DeveRequererExcepcionalidadePorSomatoriaDeHorasArts(ProfissionalSistema profissionalSistema, SolicitacaoPessoaJuridica solicitacaoPessoaJuridica, int cargaHorariaTrabalhada, int? solicitacaoExcepcionalidadeID)
        {
            var pessoaJuridica = (PessoaJuridica)solicitacaoPessoaJuridica.Solicitacao.Pessoa;
            var empresaSistema = pessoaJuridica as EmpresaSistema;

            if (!profissionalSistema.EstaEmAlgumQuadroTecnicoValidoDeEmpresaEspecial
            && new[]
            {
                (int)EServicoPessoaJuridica.Regularização,
                (int)EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial
            }.Contains(solicitacaoPessoaJuridica.Solicitacao.ServicoID)
            || solicitacaoPessoaJuridica.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico && (empresaSistema == null && pessoaJuridica.TipoEmpresaValorID == (int)ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || empresaSistema != null && empresaSistema.EhEmpresaEspecial)) return false;

            var msgARTs = string.Empty;
            var totalHoras = new decimal(0);

            //ignora as horas da art se ele for sócio e a empresa for do tipo eireli ou se a pj for um consórcio e o contratante estiver nos componentes dela
            if (!profissionalSistema.EhSocioDeUmaEmpresaEireli(pessoaJuridica)) totalHoras += cargaHorariaTrabalhada;

            DeveRequererExcepcionalidadePorSomatoriaDeHorasArtsCrea(profissionalSistema, pessoaJuridica, ref msgARTs, ref totalHoras);
            if (!EhValido) return false;

            DeveRequererExcepcionalidadePorSomatoriaDeHorasArtsSistemaLegado(profissionalSistema, pessoaJuridica, ref msgARTs, ref totalHoras);
            if (!EhValido) return false;

            if (decimal.Round(totalHoras) > 10 && !solicitacaoExcepcionalidadeID.HasValue)
            {
                AdicionarMensagem($"A somatória das horas das ARTs é de {totalHoras} ultrapassando o limite de 10 horas por dia. Profissional deve requerer excepcionalidade ou rever as cargas horárias de todas as ARTs! <ul>{msgARTs}</ul>", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return true;
            }

            var temResponsabilidadeTecnicaNaoSocioEireli = profissionalSistema.EmpresasValidas.Any(item => !profissionalSistema.EhSocioDeUmaEmpresaEireli(item.EmpresaSistema) && !pessoaJuridica.EmpresaEhConsorcioEContemOProfissionalComoComponente(item.EmpresaSistema)) && !profissionalSistema.EhSocioDeUmaEmpresaEireli(pessoaJuridica);
            if (!temResponsabilidadeTecnicaNaoSocioEireli) return false;

            AdicionarMensagem("Profissional já é quadro técnico de outra empresa, deve requerer excepcionalidade!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            return true;
        }
        private void DeveRequererExcepcionalidadePorSomatoriaDeHorasArtsSistemaLegado(ProfissionalSistema profissionalSistema, PessoaJuridica pessoaJuridica, ref string msgARTs, ref decimal totalHoras)
        {
            using (var artGaleraBusiness = new ArtGaleraBusiness())
            {
                var artsGalera = artGaleraBusiness.ObterTodosCargoFuncaoOutrosContratantesNaoBaixadas(pessoaJuridica.CpfCnpj, profissionalSistema.CpfCnpj).GroupBy(x => x.NumeroArt);
                foreach (var art in artsGalera)
                {
                    art.First().CpfCnpjContratante = art.First().CpfCnpjContratante.RemoveMascara();
                    var contratante = pessoaJuridicaBusiness.ObterPorCNPJ(art.First().CpfCnpjContratante);

                    art.First().VerificaSePossuiAtividadeTecnicaComUnidadeDiferenteDe(EUnidadeAtividadeArt.HORA____________DIA);
                    if (!art.First().EhValido)
                    {
                        EhValido = false;
                        AdicionarMensagens(art.First().ObterMensagens());
                        continue;
                    }

                    var contratanteDescricao = art.First().CpfCnpjContratante.RemoveMascara().FormatarIeCpfCnpj() + " - " + art.First().Contratante;
                    msgARTs += $"<li>ART Nº {art.First().NumeroArt} / Contratante: {contratanteDescricao} / Horas: {(int)art.First().Atividades.Sum(a => a.Quantidade ?? 0)}</li>";

                    //ignora as horas da art se ele for sócio e a empresa for do tipo eireli ou se a pj for um consórcio e o contratante estiver nos componentes dela
                    if (!profissionalSistema.EhSocioDeUmaEmpresaEireli(contratante) && !pessoaJuridica.EmpresaEhConsorcioEContemOProfissionalComoComponente(contratante))
                        totalHoras += art.First().Atividades.Sum(a => a.Quantidade ?? 0);
                }
            }
        }
        private void DeveRequererExcepcionalidadePorSomatoriaDeHorasArtsCrea(ProfissionalSistema profissionalSistema, PessoaJuridica pessoaJuridica, ref string msgARTs, ref decimal totalHoras)
        {
            var artsECrea = artCargoFuncaoBusiness.ObterTodosOutrosContratantesNaoBaixadas(pessoaJuridica.CpfCnpj, profissionalSistema.CpfCnpj);
            foreach (var art in artsECrea)
            {
                var contratante = pessoaJuridicaBusiness.ObterPorCNPJ(art.Contratantes.First().CpfCnpjContratante);
                var vinculoContratual = art.Contratantes.First().VinculoContratual;
                if (vinculoContratual == null) continue;

                art.VerificaSePossuiAtividadeTecnicaComUnidadeDiferenteDe(EUnidadeAtividadeArt.HORA____________DIA);
                if (!art.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(art.ObterMensagens());
                    continue;
                }

                var contratanteDescricao = art.CpfCnpjContratante.RemoveMascara().FormatarIeCpfCnpj() + " - " + art.NomeContratante;
                msgARTs += $"<li>ART Nº {art.Numero} / Contratante: {contratanteDescricao } / Horas: {art.AtividadesTecnicas.First().Quantidade}</li>";

                //ignora as horas da art se ele for sócio e a empresa for do tipo eireli ou se a pj for um consórcio e o contratante estiver nos componentes dela
                if (profissionalSistema.EhSocioDeUmaEmpresaEireli(contratante)) continue;

                //Tarefa 40916 -Foi alterada a somatória das quantidades das atividades para pegar a penas a primeira.
                if (!(pessoaJuridica.TipoEmpresaValorID == (int)ETipoEmpresa.Consórcio && contratante != null && pessoaJuridica.Componentes.Any(c => c.CpfCnpj == contratante.CpfCnpj || c.EmpresaSistemaID.HasValue && c.EmpresaSistema?.CpfCnpj == contratante.CpfCnpj)))
                    totalHoras += art.AtividadesTecnicas.First().Quantidade ?? 0;
            }
           
        } */
    }
}