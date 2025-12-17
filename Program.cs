// Oppgave 1

string navn = "Donald Duck";
string by = "Andeby";
Console.WriteLine(navn);
Console.WriteLine(by);

int etHeltall = 12;
int etNegativtHeltall = -12321;
Console.WriteLine(etHeltall);
Console.WriteLine(etNegativtHeltall);

double etFlyttall = 12.23;
double etAnnetFlytall = 23.1123;
Console.WriteLine(etFlyttall);
Console.WriteLine(etAnnetFlytall);

char etTegn = 'A';
char etAnnetTegn = 'u';
Console.WriteLine(etTegn);
Console.WriteLine(etAnnetTegn);

bool sant = true;
bool usant = false;
Console.WriteLine(sant);
Console.WriteLine(usant);

// Oppgave 2


// Oppgave 3

string[] greeting = ["Hei", "På", "Deg"];
List<string> pets = ["Katt","Hund","Gullfisk","Hamster","Kanin"];

foreach(var s in greeting)
{
    Console.Write(s + ' ');
}
Console.WriteLine();

foreach(string pet in pets)
{
    Console.WriteLine(pet);    
}

int[] primtall = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];
for(int i = 0; i < primtall.Length; i++)
    Console.Write($"{primtall[i]} ");
Console.WriteLine();

List<double> numbers = [11.2,23.1];
numbers.Add(12.4);
numbers.Add(124.4);
numbers.Add(125.2);
numbers.Add(11.4);
for(int i = 0; i < numbers.Count; i++)
{
    Console.Write(numbers[i]);
    if(i < numbers.Count - 1 )
    {
        Console.Write('|');
    } 
    else
    {
        Console.WriteLine();
    }
}
