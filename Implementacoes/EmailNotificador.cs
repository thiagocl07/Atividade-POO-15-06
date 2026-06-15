using System;
using Atividade15do6.Interfaces;

namespace Atividade15do6.Implementacoes
{
    public class EmailNotificador : INotificador
    {
        public void Enviar(string destinatario, string mensagem)
        {
            Console.WriteLine($"[E-MAIL ENVIADO PARA: {destinatario}] Mensagem: {mensagem}");
        }
    }
}
