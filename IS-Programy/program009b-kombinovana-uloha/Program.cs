using System.Diagnostics;
Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("**********************************************");
    Console.WriteLine("****** Generátor Pseuodonáhodných čísel ******");
    Console.WriteLine("**********************************************");
    Console.WriteLine("************** Jan Vébr **********************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("**********************************************");

    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0) {
        Console.Write("Nezadali jste přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound)) {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě dolní meze): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound) {
        Console.Write("Nezadali jste celé číslo větší nebo rovno hodnotě dolní meze. Zadejte horní mez znovu: ");
    }

    // Rekapitulace zadaných vstupních hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound};");
    Console.WriteLine("=============================");
    Console.WriteLine();
    Console.WriteLine();


    // Deklarace a alokace pole v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru nahodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50); 

    // Generování náhodných čísel a jejich uložení do pole
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla: ");
    for(int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Jádro konkrétního algortimu 

    long numberCompare = 0; 
    long numberChange = 0; 
     

    // Stopky pro změření reálného času řazení   
    // musíme použít using System.Diagnostics;
    Stopwatch myStopwatch = new Stopwatch();
    myStopwatch.Start();

    // Vnější cyklus: určuje počet průchodů polem (pro n prvků stačí n-1 průchodů)
    for(int i = 0; i < n - 1; i++)
    {
        // Vnitřní cyklus: porovnává sousední prvky a "nejvetší/nejmenší" probublává na konec
        // Neprocházíme již seřazené prvky ("- i")
        for(int j = 0; j < n - 1 - i; j++)
        {
            numberCompare++;
            // Pokud je levý prvek větší/menší než pravý, prohodíme je
            if(myRandNumbs[j] < myRandNumbs[j+1])
            {
                
                // Prohození hodnot pomocí pomocné proměnné (tzv. trojúhelníková výměna)
                int tmp = myRandNumbs[j+1];
                myRandNumbs[j+1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
                numberChange ++;
            }
        }
    }

    myStopwatch.Stop();
    
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("=======================================================");
    Console.WriteLine("Seřazená čísla (sestupně): ");
    for(int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }

    int[] uniqueNumbers = new int[n];
    uniqueNumbers[0] = myRandNumbs[0];
    int uniqueCount = 1;

    for (int i = 1; i < n; i++)
    {
        if (myRandNumbs[i] != myRandNumbs[i - 1])
        {
            uniqueNumbers[uniqueCount] = myRandNumbs[i];
            uniqueCount++;
        }
    }

    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Unikátní hodnoty: ");
    for (int i = 0; i < uniqueCount; i++)
    {
        Console.Write($"{uniqueNumbers[i]}; ");
    }
    Console.WriteLine();
    Console.WriteLine();

    Console.WriteLine("=============================");
    Console.WriteLine("Analýza vybraných pořadí:");
    Console.WriteLine(uniqueCount >= 2
        ? $"2. unikátní pořadí (výška obrazce): {uniqueNumbers[1]}"
        : "2. unikátní pořadí: Nedostatek unikátních hodnot");
    Console.WriteLine(uniqueCount >= 3
        ? $"3. unikátní pořadí (číslo A): {uniqueNumbers[2]}"
        : "3. unikátní pořadí: Nedostatek unikátních hodnot");
    Console.WriteLine(uniqueCount >= 5
        ? $"5. unikátní pořadí (číslo B): {uniqueNumbers[4]}"
        : "5. unikátní pořadí: Nedostatek unikátních hodnot");
    Console.WriteLine("=============================");

    if (uniqueCount < 5)
    {
        Console.WriteLine("Výpočet NSD a NSN nelze provést: v poli není alespoň 5 unikátních hodnot.");
    }
    else
    {
        int numA = uniqueNumbers[2];
        int numB = uniqueNumbers[4];

        if (numA <= 0 || numB <= 0)
        {
            Console.WriteLine($"Výpočet NSD a NSN nelze provést: čísla ({numA} a {numB}) musí být kladná.");
        }
        else
        {
            int a = numA;
            int b = numB;
            while (b != 0)
            {
                int zbytek = a % b;
                a = b;
                b = zbytek;
            }
            int nsd = a;
            long nsn = ((long)numA * numB) / nsd;

            Console.WriteLine($"NSD({numA}, {numB}) = {nsd}");
            Console.WriteLine($"NSN({numA}, {numB}) = {nsn}");
        }
    }
    Console.WriteLine("=============================");
    Console.WriteLine();

    if (uniqueCount < 2)
    {
        Console.WriteLine("Obrazec nelze vykreslit: v poli nejsou alespoň 2 unikátní hodnoty.");
    }
    else
    {
        int height = uniqueNumbers[1];
        if (height < 3)
        {
            Console.WriteLine($"Obrazec nelze vykreslit: hodnota na 2. místě ({height}) je menší než 3.");
        }
        else
        {
            Console.WriteLine($"Obrazec (výška {height} - rovnoramenný trojúhelník):");
            for (int row = 1; row <= height; row++)
            {
                for (int space = 0; space < height - row; space++)
                {
                    Console.Write(" ");
                }
                for (int star = 0; star < 2 * row - 1; star++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }

     Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("=======================================================");
    Console.WriteLine("Analýza algoritmu Bubble sort:");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");
    Console.WriteLine($"Čas potřebný na seřazení: {myStopwatch.Elapsed}");
    Console.WriteLine("=======================================================");
    // Konec jádra konkrétního algoritmu

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";

}