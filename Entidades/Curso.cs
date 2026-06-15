using System;

namespace Atividade15do6.Entidades
{
    public class Curso
    {
        public string Nome { get; private set; }
        public int CargaHoraria { get; private set; }

        public Curso(string nome, int cargaHoraria)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do curso não pode ser nulo ou vazio.", nameof(nome));
            }
            if (cargaHoraria <= 0)
            {
                throw new ArgumentException("A carga horária deve ser maior que zero.", nameof(cargaHoraria));
            }

            Nome = nome;
            CargaHoraria = cargaHoraria;
        }
    }
}
