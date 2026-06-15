namespace Atividade15do6.Entidades
{
    public class Aluno
    {
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public bool CursoConcluido { get; private set; }

        public Aluno(string nome, string email)
        {
            Nome = nome;
            Email = email;
            CursoConcluido = false;
        }

        public void MarcarCursoComoConcluido()
        {
            CursoConcluido = true;
        }
    }
}
