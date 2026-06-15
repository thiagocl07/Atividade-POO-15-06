using System;
using Atividade15do6.Entidades;
using Atividade15do6.Interfaces;

namespace Atividade15do6.Servicos
{
    public class CertificadoService
    {
        private readonly IEmissorDeCertificado _emissor;
        private readonly IRegistroDeCertificado _registro;
        private readonly INotificador _notificador;

        public CertificadoService(IEmissorDeCertificado emissor, IRegistroDeCertificado registro, INotificador notificador)
        {
            _emissor = emissor ?? throw new ArgumentNullException(nameof(emissor));
            _registro = registro ?? throw new ArgumentNullException(nameof(registro));
            _notificador = notificador ?? throw new ArgumentNullException(nameof(notificador));
        }

        public Certificado EmitirCertificado(Aluno aluno, Curso curso)
        {
            if (aluno == null) throw new ArgumentNullException(nameof(aluno));
            if (curso == null) throw new ArgumentNullException(nameof(curso));

            if (!aluno.CursoConcluido)
            {
                throw new InvalidOperationException("Não é possível emitir certificado: O aluno não concluiu o curso.");
            }

            if (curso.CargaHoraria < 20)
            {
                throw new InvalidOperationException("Não é possível emitir certificado: O curso deve ter uma carga horária mínima de 20 horas.");
            }

            var certificado = new Certificado(aluno, curso);

            _emissor.Emitir(certificado);
            _registro.Registrar(certificado);
            _notificador.Enviar(aluno.Email, $"Olá {aluno.Nome}, seu certificado do curso {curso.Nome} foi emitido com sucesso! Código: {certificado.CodigoVerificacao}");

            return certificado;
        }
    }
}
