class Program 
{
    static void Main(string[] args)
    {

        int x = 0, y = 0;
        char direcaoApontada, comando;

        Console.WriteLine("Bem vindo ao sistema do Robô Tupiniquim!");

        Console.Write("\nDigite a posição inicial do eixo X: ");
        x = (int)char.GetNumericValue(Console.ReadKey(true).KeyChar);

        Console.Write("\nDigite a posição inicial do eixo Y: ");
        y = (int)char.GetNumericValue(Console.ReadKey(true).KeyChar);

        Console.WriteLine("\nDigite a posição em que o Robô Tupiniquim está apontado:");
        Console.WriteLine("N - Norte");
        Console.WriteLine("S - Sul");
        Console.WriteLine("L - Leste");
        Console.WriteLine("O - Oeste");
        Console.Write("\nPosição: ");
        do
        {
            direcaoApontada = char.ToUpper(Console.ReadKey(true).KeyChar);

        } while (direcaoApontada != 'N' && direcaoApontada != 'S' &&
         direcaoApontada != 'L' && direcaoApontada != 'O');

        bool verifica = true;

        while (verifica == true)
        {
            Console.Clear();
            Console.WriteLine("Sistema de Movimentação do Robô Tupiniquim");
            Console.WriteLine("Posição X = " + x);
            Console.WriteLine("Posição Y = " + y);
            Console.WriteLine("Direção Apontada = " + direcaoApontada);
            Console.WriteLine("\nE - Esquerda");
            Console.WriteLine("D - Direita");
            Console.WriteLine("M - Mover");
            Console.WriteLine("0 - Sair");
            Console.Write("\nDigite um Comando: ");
            do
            {
                comando = char.ToUpper(Console.ReadKey(true).KeyChar);

            } while (comando != 'E' && comando != 'D' &&
             comando != 'M' && comando != '0');

            if (comando == '0')
            {
                break;
            }

            switch (comando)
            {
                case 'E':
                    if (direcaoApontada == 'N') direcaoApontada = 'O';
                    else if (direcaoApontada == 'O') direcaoApontada = 'S';
                    else if (direcaoApontada == 'S') direcaoApontada = 'L';
                    else if (direcaoApontada == 'L') direcaoApontada = 'N';
                    break;

                case 'D':
                    if (direcaoApontada == 'N') direcaoApontada = 'L';
                    else if (direcaoApontada == 'L') direcaoApontada = 'S';
                    else if (direcaoApontada == 'S') direcaoApontada = 'O';
                    else if (direcaoApontada == 'O') direcaoApontada = 'N';
                    break;

                case 'M':
                    if (direcaoApontada == 'N') y++;
                    else if (direcaoApontada == 'S') y--;
                    else if (direcaoApontada == 'L') x++;
                    else if (direcaoApontada == 'O') x--;
                    break;
            }

        }

        Console.WriteLine("Saindo do Sistema Robô Tupiniquim!");

    }

}