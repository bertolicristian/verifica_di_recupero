namespace verifica_di_recupero
{
    internal class Program
    {
        static void esercizioA(int[] A)
        {
            int valore = 0;

            for (int i = 0; i < A.Length; i++)
            {
                valore = A[i];

                for (int j = 0; j < valore; j++)
                {
                    Console.Write(i);
                }
            }

        }

        static void esercizioC(string frase)
        {
            char[] div = frase.ToCharArray();

            char[] div2 = new char[div.Length];

            bool doppione;

            for (int i = 0; i<div.Length; i++)
            {
               for (int j = 0; j < div2.Length; j++)
                {
                    doppione = div.Contains(div[i]);

                    if (doppione != true)
                    {
                        div2[j] = div[i];
                    }
                }
            }

            string fr = string.Join("",div2);

            Console.WriteLine(fr);
            
        }


        

        
        static void Main(string[] args)
        {

            int esercizio1;
            int[] A = { 6, 4, 3, 2, 2, 3 };

            esercizioA(A);

            Console.WriteLine();

            Console.WriteLine("dimmi una frase");
            string frase = Console.ReadLine();

            esercizioC(frase);

        }
    }
}
