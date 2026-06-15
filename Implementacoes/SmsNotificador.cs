using System;
using Atividade15do6.Interfaces;

namespace Atividade15do6.Implementacoes
{
    public class SmsNotificador : INotificador
    {
        public void Enviar(string destinatario, string mensagem)
        {
            Console.WriteLine($"[SMS ENVIADO PARA: {destinatario}] Mensagem: {mensagem}");
        }
    }
}
