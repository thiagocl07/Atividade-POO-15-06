using System;
using Atividade15do6.Entidades;
using Atividade15do6.Implementacoes;
using Atividade15do6.Servicos;

namespace Atividade15do6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine(" SISTEMA DE EMISSÃO DE CERTIFICADOS");
            Console.WriteLine("=====================================\n");

            // Criando entidades de teste
            var alunoAprovado = new Aluno("João Silva", "joao.silva@email.com");
            alunoAprovado.MarcarCursoComoConcluido();
            
            var alunoPendente = new Aluno("Maria Souza", "maria.souza@email.com");
            
            var cursoValido = new Curso("C# Avançado: Padrões de Projeto", 40);
            var cursoInvalido = new Curso("Introdução Rápida ao C#", 10);

            Console.WriteLine(">>> CENÁRIO 1: Sucesso (PDF, Console, E-mail)\n");
            var servicoCenario1 = new CertificadoService(
                new EmissorCertificadoPdf(),
                new RegistroCertificadoConsole(),
                new EmailNotificador()
            );

            try
            {
                servicoCenario1.EmitirCertificado(alunoAprovado, cursoValido);
                Console.WriteLine("Cenário 1 executado com sucesso!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro no Cenário 1: {ex.Message}\n");
            }

            Console.WriteLine(">>> CENÁRIO 2: Troca de Dependências (HTML, Memória, SMS)\n");
            var servicoCenario2 = new CertificadoService(
                new EmissorCertificadoHtml(),
                new RegistroCertificadoMemoria(),
                new SmsNotificador()
            );

            try
            {
                servicoCenario2.EmitirCertificado(alunoAprovado, cursoValido);
                Console.WriteLine("Cenário 2 executado com sucesso!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro no Cenário 2: {ex.Message}\n");
            }

            Console.WriteLine(">>> CENÁRIO 3: Falha - Aluno não concluiu o curso\n");
            try
            {
                servicoCenario1.EmitirCertificado(alunoPendente, cursoValido);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exceção capturada com sucesso: {ex.Message}\n");
            }

            Console.WriteLine(">>> CENÁRIO 4: Falha - Curso com menos de 20 horas\n");
            try
            {
                servicoCenario1.EmitirCertificado(alunoAprovado, cursoInvalido);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exceção capturada com sucesso: {ex.Message}\n");
            }

            Console.WriteLine("=====================================");
            Console.WriteLine(" FIM DA EXECUÇÃO");
            Console.WriteLine("=====================================");
        }
    }
}
