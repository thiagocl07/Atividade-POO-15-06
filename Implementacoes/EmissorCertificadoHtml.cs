using System;
using Atividade15do6.Entidades;
using Atividade15do6.Interfaces;

namespace Atividade15do6.Implementacoes
{
    public class EmissorCertificadoHtml : IEmissorDeCertificado
    {
        public void Emitir(Certificado certificado)
        {
            Console.WriteLine("--- GERANDO CERTIFICADO EM HTML ---");
            Console.WriteLine($"<div>");
            Console.WriteLine($"  <h1>Certificado de Conclusão</h1>");
            Console.WriteLine($"  <p>Certificamos que <b>{certificado.Aluno.Nome}</b> concluiu o curso de <b>{certificado.Curso.Nome}</b> com carga horária de {certificado.Curso.CargaHoraria} horas.</p>");
            Console.WriteLine($"  <p>Data: {certificado.DataEmissao.ToShortDateString()}</p>");
            Console.WriteLine($"  <p><small>Código de Validação: {certificado.CodigoVerificacao}</small></p>");
            Console.WriteLine($"</div>");
            Console.WriteLine("-----------------------------------");
        }
    }
}
