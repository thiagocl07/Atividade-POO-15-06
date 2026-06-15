using System;
using Atividade15do6.Entidades;
using Atividade15do6.Interfaces;

namespace Atividade15do6.Implementacoes
{
    public class RegistroCertificadoConsole : IRegistroDeCertificado
    {
        public void Registrar(Certificado certificado)
        {
            Console.WriteLine($"[REGISTRO] Certificado {certificado.CodigoVerificacao} registrado com sucesso no banco de dados (simulado).");
        }
    }
}
