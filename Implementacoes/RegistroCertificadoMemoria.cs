using System;
using System.Collections.Generic;
using Atividade15do6.Entidades;
using Atividade15do6.Interfaces;

namespace Atividade15do6.Implementacoes
{
    public class RegistroCertificadoMemoria : IRegistroDeCertificado
    {
        private readonly List<Certificado> _certificados = new List<Certificado>();
        
        public IReadOnlyList<Certificado> Certificados => _certificados.AsReadOnly();

        public void Registrar(Certificado certificado)
        {
            _certificados.Add(certificado);
            Console.WriteLine($"[REGISTRO MEMÓRIA] Certificado {certificado.CodigoVerificacao} salvo na lista em memória. Total de registros: {_certificados.Count}");
        }
    }
}
