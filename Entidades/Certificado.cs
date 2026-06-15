using System;

namespace Atividade15do6.Entidades
{
    public class Certificado
    {
        public Aluno Aluno { get; private set; }
        public Curso Curso { get; private set; }
        public DateTime DataEmissao { get; private set; }
        public Guid CodigoVerificacao { get; private set; }

        public Certificado(Aluno aluno, Curso curso)
        {
            Aluno = aluno;
            Curso = curso;
            DataEmissao = DateTime.Now;
            CodigoVerificacao = Guid.NewGuid();
        }
    }
}
