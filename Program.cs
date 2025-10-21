using System;

namespace _conceitos
{
    Class Progam
    {
        static void Main(string[] args)
        {
            // Instanciar um objeto
            Pessoa obj = new Pessoa{};
            obj.nome = "Vall";
            obj.idade = 36;
            obj.mensagem();
        }
    }
}