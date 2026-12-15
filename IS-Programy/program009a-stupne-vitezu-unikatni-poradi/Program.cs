using System.Diagnostics;

Console.Clear();
string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("**********************************************************");
    Console.WriteLine("****** Stupně vítězů - určení unikátních pořadí **********");
    Console.WriteLine("**********************************************************");
    Console.WriteLine("********************** Jan Vébr **************************");
    Console.WriteLine("**********************************************************");
    Console.WriteLine();

    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě dolní meze): ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo větší nebo rovno hodnotě dolní meze. Zadejte horní mez znovu: ");
    }

    // Rekapitulace zadaných vstupních hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound};");
    Console.WriteLine("=============================");
    Console.WriteLine();

    // Deklarace a alokace pole v paměti
    int[] myRandNumbs = new int[n];
    Random myRandNumb = new Random();

    // Generování náhodných čísel
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla: ");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Sestupný Bubble sort
    long numberCompare = 0;
    long numberChange = 0;
    Stopwatch myStopwatch = new Stopwatch();
    myStopwatch.Start();

    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - 1 - i; j++)
        {
            numberCompare++;
            // Sestupné řazení: prohodíme, pokud je levý prvek MENŠÍ než pravý
            if (myRandNumbs[j] < myRandNumbs[j + 1])
            {
                int tmp = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
                numberChange++;
            }
        }
    }

    myStopwatch.Stop();

    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Seřazená čísla (sestupně): ");
    for (int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Získání unikátních hodnot ze seřazeného pole
    int[] uniqueNumbers = new int[n];
    int uniqueCount = 0;

    uniqueNumbers[0] = myRandNumbs[0];
    uniqueCount = 1;

    for (int i = 1; i < n; i++)
    {
        // Protože je pole seřazené, stačí porovnat s předchozím prvkem
        if (myRandNumbs[i] != myRandNumbs[i - 1])
        {
            uniqueNumbers[uniqueCount] = myRandNumbs[i];
            uniqueCount++;
        }
    }

    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine($"Počet unikátních hodnot: {uniqueCount}");
    Console.WriteLine();

    // Načtení 3 požadovaných míst od uživatele
    int[] wantedPlaces = new int[3];
    for (int i = 0; i < 3; i++)
    {
        Console.Write($"Zadejte {i + 1}. požadované místo: ");
        while (!int.TryParse(Console.ReadLine(), out wantedPlaces[i]) || wantedPlaces[i] < 1)
        {
            Console.Write($"Nezadali jste přirozené číslo (>= 1). Zadejte {i + 1}. místo znovu: ");
        }
    }

    // Výpis výsledků pro zvolená místa
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine("Stupně vítězů (unikátní pořadí):");
    for (int i = 0; i < 3; i++)
    {
        int place = wantedPlaces[i];
        if (place <= uniqueCount)
        {
            Console.WriteLine($"{place}. místo: {uniqueNumbers[place - 1]}");
        }
        else
        {
            Console.WriteLine($"{place}. místo: Nelze určit (v poli je pouze {uniqueCount} unikátních hodnot).");
        }
    }
    Console.WriteLine("=============================");

    Console.WriteLine();
    Console.WriteLine("=======================================================");
    Console.WriteLine("Analýza algoritmu Bubble sort:");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");
    Console.WriteLine($"Čas potřebný na seřazení: {myStopwatch.Elapsed}");
    Console.WriteLine("=======================================================");

    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}