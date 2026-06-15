using System;
using Atividade15do6.Entidades;
using Atividade15do6.Interfaces;

namespace Atividade15do6.Implementacoes
{
    public class EmissorCertificadoPdf : IEmissorDeCertificado
    {
        public void Emitir(Certificado certificado)
        {
            Console.WriteLine("--- GERANDO CERTIFICADO EM PDF ---");
            Console.WriteLine(ObterResumo(certificado));
            Console.WriteLine("----------------------------------");
        }

        private string ObterResumo(Certificado c)
        {
            return $"Certificamos que {c.Aluno.Nome} concluiu o curso de {c.Curso.Nome} ({c.Curso.CargaHoraria}h) em {c.DataEmissao.ToShortDateString()}.\nCódigo: {c.CodigoVerificacao}";
        }
    }
}
