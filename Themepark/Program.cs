using System.Collections;
using System.Linq.Expressions;

namespace Themepark;

public class Program
{
    public static void Main()
    {
        int a = -1;
        Queue<Visitor> visitors = new Queue<Visitor>();
        Stack tasks = new Stack();
        Dictionary<String, int> attractions = new Dictionary<String, int>();

        try
        {
            while (a != 0)
            {
                Console.WriteLine("");
                Console.WriteLine("1. Bezoeker toevoegen aan wachtrij");
                Console.WriteLine("2. Bezoeker binnenlaten");
                Console.WriteLine("3. Wachtrij tonen");
                Console.WriteLine("");
                Console.WriteLine("4. Technische taak toevoegen");
                Console.WriteLine("5. Technische taak uitvoeren");
                Console.WriteLine("6. Technische taken tonen");
                Console.WriteLine("");
                Console.WriteLine("7. Attractie toevoegen");
                Console.WriteLine("8. Wachttijd aanpassen");
                Console.WriteLine("9. Attractie verwijderen");
                Console.WriteLine("10. Attracties en wachttijden tonen");
                Console.WriteLine("");
                Console.WriteLine("0. Stoppen");
                Console.WriteLine("");
                Console.WriteLine("Voer keuze in: ");

                a = Convert.ToInt32(Console.ReadLine());

                switch (a)
                {
                    case 1: // Bezoeker toevoegen aan wachtrij
                        Console.Write("Naam: ");
                        String name = Console.ReadLine();
                        Console.Write("Leeftijd: ");
                        int age = Convert.ToInt32(Console.ReadLine());
                        visitors.Enqueue(new Visitor(name, age));
                        break;

                    case 2: // Bezoeker binnenlaten
                        if (visitors.Count > 0)
                        {
                            Visitor visitor = visitors.Dequeue();
                            Console.WriteLine(visitor.name + " mag binnen.");
                        }
                        else
                        {
                            Console.WriteLine("Wachtrij is leeg.");
                        }

                        break;

                    case 3: // Wachtrij tonen
                        Console.WriteLine("Aantal bezoekers: " + visitors.Count);
                        foreach (Visitor v in visitors)
                        {
                            Console.WriteLine(v.name + " - " + v.age + " jaar.");
                        }

                        break;

                    case 4: // Technische taak toevoegen
                        Console.Write("Nieuwe technische taak: ");
                        String task = Console.ReadLine();
                        tasks.Push(task);
                        break;

                    case 5: // Technische taak uitvoeren
                        if (tasks.Count > 0)
                        {
                            Console.WriteLine("Uitgevoerde taak: " + tasks.Pop());
                        }
                        else
                        {
                            Console.WriteLine("Geen openstaande taken.");
                        }

                        break;

                    case 6: // Technische taken tonen
                        foreach (string t in tasks)
                        {
                            Console.WriteLine("- " + t);
                        }

                        break;

                    case 7: // Attractie toevoegen
                        Console.Write("Naam attractie: ");
                        String attraction = Console.ReadLine();
                        Console.Write("Wachttijd in minuten: ");
                        int waitingTime = Convert.ToInt32(Console.ReadLine());

                        attractions.Add(attraction, waitingTime);
                        break;

                    case 8: // Wachttijd aanpassen
                        Console.Write("Naam attractie: ");
                        string update = Console.ReadLine();

                        if (attractions.ContainsKey(update))
                        {
                            Console.Write("Nieuwe wachttijd in minuten: ");
                            attractions[update] = Convert.ToInt32(Console.ReadLine()); // danku internet
                        }
                        else
                        {
                            Console.WriteLine("Attractie niet gevonden.");
                        }

                        break;

                    case 9: // Attractie verwijderen
                        Console.Write("Naam attractie: ");
                        String delete = Console.ReadLine();

                        attractions.Remove(delete);
                        break;

                    case 10: // Attracties en wachttijden tonen
                        foreach (KeyValuePair<String, int> item in attractions)
                        {
                            Console.WriteLine(item.Key + " - " + item.Value + " minuten");
                        }

                        break;

                    case 0: // Stoppen
                        Console.WriteLine("Programma afgesloten.");
                        break;

                    default: // Ongeldig
                        Console.WriteLine("Ongeldige keuze.");
                        break;
                }

            }
        }
        catch  (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
