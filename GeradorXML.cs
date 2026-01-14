using System;
using System.IO;
using GravarBaseFixa;
using PreProcessar;
using TratarCampos;

namespace CSF.Carrefour.FacLote.Configuration
{
    internal class GeradorXML
    {
        public void GerarConfigs()
        {
            CriarPasta();
            LayoutSaida().GravarXML(Path.Combine(Constantes.CAMINHO_CONFIG, "LayoutSaidaFac.xml"));
            MontaNomeArquivoLimpo().GravarXML(Path.Combine(Constantes.CAMINHO_CONFIG, "MontaNomeArquivoLimpoFac.xml"));
            MontaNomeArquivoSaida().GravarXML(Path.Combine(Constantes.CAMINHO_CONFIG, "MontaNomeArquivoSaidaFac.xml"));
            Processamento().GravarXML(Path.Combine(Constantes.CAMINHO_CONFIG, "ProcessamentoFac.xml"));
        }

        private void CriarPasta()
        {
            if (!Directory.Exists(Constantes.CAMINHO_CONFIG))
                Directory.CreateDirectory(Constantes.CAMINHO_CONFIG);
        }

        public GravarBaseFixa.Layout LayoutSaida()
        {
            var layout = new GravarBaseFixa.Layout
            {
                ProcessamentoMultiThread = false,
                LimparDocumentoAposGravar = true,
                CampoSegmentacao = Constantes.CAMPO_NOME_ARQUIVO_SAIDA
            };

            var tipoRegistro = new TipoRegistro
            {
                TextoTiporegistro = "DOC"
            };

            tipoRegistro.Campos.Add(new Campo(
                "InnerDoc",
                1,
                0,
                Campo.TipoDadosCampo.Texto,
                "Documento"
            ));

            layout.TiposRegistro.Add(tipoRegistro);
            return layout;
        }

        public JuntarCampos MontaNomeArquivoLimpo()
        {
            var juntar = new JuntarCampos
            {
                CampoDestino = "NOME_ARQUIVO_LIMPO",
                TipoCampoDestino = CoreDigitalpost.TipoCampo.Identificador
            };

            var campoOrigem = new CampoOrigem
            {
                Nome = "InnerFile",
                TipoCampo = CampoOrigem.EnumTipoCampo.Dinamico,
                ComandoArmazenado = new ComandosArmazenado
                {
                    ClasseComando =
                        ComandosArmazenado.EnumClassesComandos.ComandoPath
                }
            };

            campoOrigem.ComandoArmazenado.Parametros.Add(
                new ComandosArmazenado.Parametro
                {
                    Nome = "NomeMetodo",
                    Valor = "GetFileNameWithoutExtension"
                }
            );

            juntar.CamposOrigem.Add(campoOrigem);
            return juntar;
        }

        public JuntarCampos MontaNomeArquivoSaida()
        {
            var juntar = new JuntarCampos
            {
                CampoDestino = Constantes.CAMPO_NOME_ARQUIVO_SAIDA,
                TipoCampoDestino = CoreDigitalpost.TipoCampo.Identificador
            };

            juntar.CamposOrigem.Add(new CampoOrigem
            {
                Nome = "NOME_ARQUIVO_LIMPO",
                TipoCampo = CampoOrigem.EnumTipoCampo.Dinamico
            });

            juntar.CamposOrigem.Add(new CampoOrigem
            {
                Nome = "_",
                TipoCampo = CampoOrigem.EnumTipoCampo.Fixos
            });

            juntar.CamposOrigem.Add(new CampoOrigem
            {
                Nome = "LOTE_FAC",
                TipoCampo = CampoOrigem.EnumTipoCampo.Dinamico
            });

            var campoExtensao = new CampoOrigem
            {
                Nome = "InnerFile",
                TipoCampo = CampoOrigem.EnumTipoCampo.Dinamico,
                ComandoArmazenado = new ComandosArmazenado
                {
                    ClasseComando =
                        ComandosArmazenado.EnumClassesComandos.ComandoPath
                }
            };

            campoExtensao.ComandoArmazenado.Parametros.Add(
                new ComandosArmazenado.Parametro
                {
                    Nome = "NomeMetodo",
                    Valor = "GetExtension"
                }
            );

            juntar.CamposOrigem.Add(campoExtensao);

            return juntar;
        }

        public PreProcessar.PreProcessar Processamento()
        {
            var pre = new PreProcessar.PreProcessar();

            pre.Entrada = new PreProcessar.Processamento
            {
                Nome = Constantes.METODO_TEXTO_FIXO,
                CaminhoXML = "~XMLPath\\LAYOUT_ENTRADA_CORE.xml",
                CaminhoBinario = "~APPPath\\TextoFixo.dll"
            };

            pre.Saidas.Add(new PreProcessar.Processamento
            {
                Nome = Constantes.METODO_GRAVAR_BASE_FIXA,
                CaminhoXML = "~XMLPath\\LayoutSaidaFac.xml",
                CaminhoBinario = "~APPPath\\GravarBaseFixa.dll"
            });

            pre.Processamentos.Add(new PreProcessar.Processamento
            {
                Nome = Constantes.METODO_TRATAR_CAMPOS,
                CaminhoXML = "~XMLPath\\MontaNomeArquivoLimpoFac.xml",
                CaminhoBinario = "~APPPath\\TratarCampos.dll"
            });

            pre.Processamentos.Add(new PreProcessar.Processamento
            {
                Nome = Constantes.METODO_TRATAR_CAMPOS,
                CaminhoXML = "~XMLPath\\MontaNomeArquivoSaidaFac.xml",
                CaminhoBinario = "~APPPath\\TratarCampos.dll"
            });

            return pre;
        }
    }
}
