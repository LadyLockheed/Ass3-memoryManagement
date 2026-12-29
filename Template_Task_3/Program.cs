using System.Collections;
using System.Reflection;
using System.Xml.Linq;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

//Fråga 1
// Stacken: en hög med tallrikar. Den sista in är den som hamnar på toppen. För att komma åt övriga tallrikar måste man lyfta bort den senaste/översta först.
// När tex en metod är körd kastas från stacken, den städar alltså sig själv
// Heapen: Är som en hög av nånting. Man kan ta vad som helst från högen så länge man vet vad man vill ha. Den städar inte sig själv dock. 

//Fråga 2
// Value types: Lagras där de deklareras, dvs på stacken eller heapen. Är typer från System.ValueType.
// Reference types: Lagras på heapen. Ärvs från System.Object

//Fråga 3
// I ReturnValue returneras 3 därför att x och y är två olika variabler. Y kopierar bara värdet från x. x fortsätter att vara 3 genom hela funktionen
// I RturnValue2 returneras 4 därför att MyInt är en klass. Det skapas upp tbå objekt där x och y pekar på varsinn. Därefter refereras y om till samma som x refererar till. Via y ändras sedan myValue i det första objektet. Därför blir det 4 även för x.MyValue


internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //DONE implementera 
        SeedProducts();

        bool running = true;

        do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while (running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        products["CACAO"] = new Product("CACAO", "Cacao", 24.00m, 45);
        products["BANAN"] = new Product("BANAN", "Banan", 10.00m, 70);
        products["SOCKER"] = new Product("SOCKER", "Socker", 15.00m, 40);
        products["PASTA"] = new Product("PASTA", "Pasta", 10.00m, 67);
        products["CHIPS"] = new Product("CHIPS", "Chips", 28.00m, 23);
        products["MJÖLK"] = new Product("MJÖLK", "Mjölk", 14.00m, 31);
        products["ÄGG"] = new Product("ÄGG", "Ägg", 48.00m, 56);
        products["BRÖD"] = new Product("BRÖD", "Bröd", 24.00m, 45);
        products["GURKA"] = new Product("GURKA", "Gurka", 19.00m, 55);
        //
        // DONE:
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.


    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");

        // DONE:
        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock

        foreach (Product product in products.Values)
        {
            Console.WriteLine($"Produkt: {product.Name} Lagervärde: {product.Price * product.Stock} ");
        }

        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("Svar: DONE - När du vill söka upp en specifik produkt slipper du med ett Dictionary gå igenom varje enskild produkt i listan, du hittar direkt den du vill ha med nyckeln.");
    }

    static void FindProduct()
    {
        Console.Write("Ange produktkod: ");
        string productCodeInput = Console.ReadLine().ToUpper();
        string productCode = InputHelpers.ReadString(productCodeInput);

        if (products.TryGetValue(productCode, out Product? product))
        {
            Console.WriteLine($"{product.Name} Pris: {product.Price} Lagersaldo: {product.Stock}");
        }
        else
        {
            Console.WriteLine("Produkten finns ej");
        }
        // DONE:
        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.

        //Console.WriteLine("DONE: Implementera FindProduct.");

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar: DONE - TryGetValue returnerar en bool, true, om nyckeln finns samt värdet. Annars en false. Om man hade användt products[code] och nyckeln inte finns kastas ett exception.");
    }

    static void AddProduct()
    {
        //Console.WriteLine("TODO: Implementera AddProduct.");
        //TODO lägg till do while loop

        string productCode = InputHelpers.ReadString("Ange produktkod för ny vara: ").ToUpper();

        if (!products.TryGetValue(productCode, out Product? product))
        {
            string name = InputHelpers.ReadString("Ange produktnamn: ");
            decimal price = InputHelpers.ReadDecimal("Ange pris: ");
            int stock = InputHelpers.ReadInt("Ange lagersaldo: ");

            products[productCode] = new Product(productCode, name, price, stock);

            logMessages.Add($"Ny produkt tillagd: {productCode}");
        }
        else
        {
            Console.WriteLine("Produkten finns redan");
        }

        // DONE:
        // Läs in produktkod.
        // Gör produktkoden till stora bokstäver med .ToUpper().
        // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
        // Läs in namn.
        // Läs in pris (använd InputHelpers.ReadDecimal).
        // Läs in lagersaldo (använd InputHelpers.ReadInt).
        // Skapa ett Product-objekt.
        // Lägg till produkten i products-dictionaryn.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("Svar: DONE - Nyckeln är den string som krävs för att hämta en specifik produkt i dictionary. Värdet är hela Product objektet.");
    }

    static void ChangeStock()
    {
        //Console.WriteLine("DONE: Implementera ChangeStock.");
        bool success = false;

        do
        {
            string productCode = InputHelpers.ReadString("Ange produktkod: ").ToUpper();

            // Check if produc exist
            if (products.TryGetValue(productCode, out Product? product))
            {
                int updatedStock = InputHelpers.ReadInt("Ange nytt lagersaldo: ");
                // check if new stock is a negative value
                if (updatedStock < 0)
                {
                    Console.WriteLine("Lagersaldo kan ej vara negativt");
                }
                // if positive value, add new stock value
                else
                {
                    product.Stock = updatedStock;
                    Console.WriteLine("Lagersaldo uppdaterat");
                    success = true;
                    logMessages.Add($"Lagersaldo uppdaterat för: {productCode}");
                }
            }
            // if product does not exist
            else
            {
                Console.WriteLine("Produkten hittades ej");
            }

        } while (!success);

        // DONE:
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Läs in nytt lagersaldo från användaren.
        // Validera
        // Ändra produktens Stock. Validera även i product
        // 
        // Logga ändringen.

    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        Dictionary<string, decimal> prices = new()
        {
            ["KAF"] = 15,
            ["TE"] = 12,
            ["BUL"] = 18,
            ["MCK"] = 35,
        };

        if (prices.TryGetValue(code, out decimal price))
        {
            Console.WriteLine($"Price: {price}");
            return price;
        }
        else
        {
            return -1;
        }

        // DONE:
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        Console.WriteLine("Svar: DONE - Med många produkter blir en switch svår att överblicka och underhålla. En Dictionary kommer dessuom med färdiga metoder för att lägga till nya värden och håller koll på om det finns dubletter (kastar undantag ifall man försöker lägga till en key som redan finns)");

    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        //Console.WriteLine("DONE: Implementera AddCustomerToQueue.");

        //Mock
        //Skapar två kunder och lägger till dom i listan
        Customer customer1 = new("Arwen");
        customerQueue.Enqueue(customer1);
        Customer customer2 = new("Frodo");
        customerQueue.Enqueue(customer2);

        string name = InputHelpers.ReadString("Ange ditt namn: ");
        Customer customer = new(name); //Skapa nytt customerobjekt
        customerQueue.Enqueue(customer); //lägg till kunden i kön

        //kopiera Queue-kön till en array för att kunna iterera över och plocka ut indexplats
        Customer[] customerArray = customerQueue.ToArray();

        for (int i = 0; i < customerArray.Length; i++)
        {
            if (customerArray[i].Name == name)
            {
                //lägg till 1 på indexplats eftersom index startar på 0 och det låter konstigt för en kund
                Console.WriteLine($"Kunden {name} har lagts till och har plats {i + 1} i kön");
            }
        }

        logMessages.Add("En ny kund har lagts till");

        // DONE:
        // Läs in kundens namn (använd InputHelpers.ReadString).
        // Skapa ett Customer-objekt med namnet.
        // Lägg kunden i customerQueue med Enqueue.
        // Skriv ut att kunden lagts till och vilken plats i kön de har.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar: DONE - First in, First Out");
    }

    static void ServeNextCustomer()
    {
        //Console.WriteLine("DONE: Implementera ServeNextCustomer.");

        if (customerQueue.Count() == 0)
        {
            Console.WriteLine("Kön är tom.");
            Console.WriteLine("Välj menyval 5 för att lägga till kunder (två mockade kunder läggs även till automatiskt)");
        }
        else
        {
            Customer latestServed = customerQueue.Dequeue(); //Skapa återanvändbar variabel för att bara använda dequeue en gång så man inte tar bort fler kunder än man ska
            Console.WriteLine($"{latestServed} blev precis betjänad");
            logMessages.Add($"{latestServed} blev precis betjänad");
        }

        // DONE:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.
        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar: DONE - En stack är en LIFO; Last In, First Out. Taskigt mot kunder. Används bara när man ska dra ner på personal :P ");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        if (customerQueue.Count() == 0)
        {
            Console.WriteLine("Kön är tom");

        }
        else
        {
            var i = 1;
            foreach (var item in customerQueue)
            {
                Console.WriteLine($"{i}. {item}");
                i++;
            }
        }

        // DONE:
        // Om customerQueue är tom, skriv att kön är tom.
        // Annars: loopa igenom customerQueue med en räknare.
        // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
        //
        // Exempel:
        // 1. Kalle (2026-05-26 10:01)
        // 2. Greta (2026-05-26 10:02)
        // 3. Stina (2026-05-26 10:03)
        //
        // Tips: foreach fungerar på Queue utan att ta bort elementen.

        //Console.WriteLine("DONE: Implementera PrintCustomerQueue.");
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {

        //Check if queue is empty
        if (customerQueue.Count() == 0)
        {
            Console.WriteLine("Kön är tom");
            return;
        }

        string productCode = InputHelpers.ReadString("Ange produktkod: ").ToUpper();

        //Check if product exists
        if (!products.TryGetValue(productCode, out Product? product))
        {

            Console.WriteLine("Produkten hittades ej");
            return;
        }

        //Check if product is in stock
        if (product.Stock == 0)
        {
            Console.WriteLine("Produkten är slut i lager");
            return;
        }


        Customer currentCustomer = customerQueue.Peek();

        //Make sale
        Sale newSale = new(productCode, product.Name, product.Price, currentCustomer.Name);
        saleHistory.Push(newSale);

        //Remove one from stock
        product.Stock--;

        //log message
        logMessages.Add($"Produkt {product.Name} är såld till {currentCustomer.Name}");
        Console.WriteLine($"Produkt {product.Name} är såld till {currentCustomer.Name}");

        //Remove customer from queue
        customerQueue.Dequeue();// Väljer att ta bort kunden  för att se vem som är näst att betjänas.

        // DONE:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        //Console.WriteLine("DONE: Implementera SellProduct.");

        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("Svar: Mer logiskt när man ska ångra försäljningar. Man tar från det sista som kom in i listan, dvs den färskaste försäljningen");
    }

    static void UndoLastSale()
    {
        //Console.WriteLine("DONE: Implementera UndoLastSale.");

        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Det finns inga försäljningar");
            return;
        }

        Sale latestSale = saleHistory.Pop();

        Product productToReturn = products[latestSale.ProductCode];

        productToReturn.Stock++;

        logMessages.Add($"Produkt {productToReturn.Name} returnerades");
        Console.WriteLine($"Produkt {productToReturn.Name} returnerades");

        // DONE:
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar: DONE - Last In First Out");
    }

    static void ReverseTextLab()
    {
        // Jag har två alternativ då jag var osäker på vad som menades med text; ord eller en mening

        Console.WriteLine("=== Stack-labb: vänd text ===");
        //Console.WriteLine("DONE: Implementera ReverseTextLab.");

        string inputWord = InputHelpers.ReadString("Skriv in valfritt ord: ");

        Stack<char> letters = new(inputWord);

        //Printa varje bokstav i stacken
        while (letters.Count > 0)
        {
            Console.WriteLine(letters.Pop());
        }

        //Alternativ där man skriver in en mening istället------------

        string inputSentence = InputHelpers.ReadString("Skriv in valfri mening: ");

        //Fyll på stacken med ord
        Stack<string> words = new(inputSentence.Split(' '));

        //Printa varje ord i stacken
        while (words.Count > 0)
        {
            Console.WriteLine(words.Pop());
        }

        // DONE:
        // Läs in en text från användaren.
        // Skriv ut texten bakofram använd en lämplig collektion.
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        if (logMessages.Count == 0)
        {
            Console.WriteLine("Det finns inga meddelanden i loggen");
            return;
        }

        foreach (string message in logMessages)
        {
            Console.WriteLine(message);
        }

        //Console.WriteLine("DONE: Implementera PrintLog.");

        // DONE:
        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar: DONE - Man får ut ärendena i den ordningen de lades in. Först in visas först i listan.");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        int stuffCount = 0;
        Console.WriteLine("Lägg till fyra nya stuffs");
        do
        {
            string stuffToBuy = InputHelpers.ReadString($"{stuffCount + 1}: ");
            shoppingList.Add(stuffToBuy);
            stuffCount++;

        } while (stuffCount < 4);

        PrintListInfo(shoppingList, "Efter 4 nya stuffs");

        // DONE:
        // Lägg till minst 4 egna varor med en loop.
        // Skriv ut hela listan.

        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("Svar 1: DONE - Hur många items som finns i listan");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Svar 2: DONE - Hur många items som totalt får plats i listan");

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Svar 3: DONE - Jävligt bra fråga. Vet bara att den sätts by default till 4 så fort man lagt till ett element i listan. Ökar sen till 8.");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Svar 4: DONE - Nope!");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        Console.WriteLine("Med for loop");
        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        Console.WriteLine("Med foreach");
        foreach (var day in weekdays)
        {
            Console.WriteLine(day);
        }

        // DONE:
        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.

        // DONE:
        // Skriv ut alla veckodagar med foreach.

        //Console.WriteLine("DONE: Implementera utskrifter i ArrayLab.");

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1: DONE - När man har ett bestämt antal element, listans längd kommer inte ändras");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2: DONE - Man får ett 'System.IndexOutOfRangeException: Index was outside the bounds of the array.' Dvs i det här fallet finns inte index 5 eftersom index i Arrays börjar på 0 ");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3: DONE - En Array har en bestämd storlek. Den kan inte växa eller krympa efter den har skapats");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        //DONE: Skriv koden för CountWords
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();


        string[] wordsArray = text.Split(new char[]{' ', '!', '?', ':', ';', '.' }, StringSplitOptions.RemoveEmptyEntries);
 
        for (int i = 0; i < wordsArray.Length; i++)
        {
           string key = wordsArray[i].ToLower();

            if (wordCounts.ContainsKey(key))
            {
                wordCounts[key]++;
            }
            else
            {
                wordCounts.Add(key, 1); 
            }
            
        }
        // DONE:
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                  StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar: DONE - Ordet är nyckeln som krävs för att hitta värdet/siffran/antalet ord");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        //Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = InputHelpers.ReadString("Skriv en kodrad eller parentessträng:");

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }


    }

    static bool CheckParentheses(string text)
    {
        Stack<char> openers= new();
        Dictionary<char, char> pairs = new()
        {
            [')'] = '(',
            [']'] = '[',
            ['}'] = '{'
        };

        foreach (char character in text)
        {
            //Kollar VÄRDET i Dictionary (dvs öppnorna)
            if (pairs.ContainsValue(character))
            {
                //Lägger till char i Stack
                openers.Push(character);
            }
            //Kollar NYCKLARNA i Dictionary (dvs slutorna)
            else if (pairs.TryGetValue(character, out char expectedOpener))
            {
                // Fel om inget är öppet, eller om fel sort öppnades sist
                if (!openers.TryPop(out char lastOpener) || lastOpener != expectedOpener)
                {
                    return false;
                }
            }
        }

        // Kvarvarande öppnare har aldrig stängts
        return openers.Count == 0;

        // DONE:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        //
        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar: DONE - man slipper en if else för varje tecken");

    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        //Value type aka stapel med tallrikar
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        //Struct, lurig jävel som ser ut som en tvätthög men är en stapel med tallrikar
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        // Reference type aka tvätthög
        Console.WriteLine("=== Reference type: class ===");

        //Här skapas bara en instans av objektet ScoreReference (10)
        ScoreReference refScore1 = new ScoreReference(10);
       // Console.WriteLine($"refScore1.Points FÖRE VÄRDET SÄTTS OM: {refScore1.Points}");

        //Den här pekar på det första objektet (10)
        ScoreReference refScore2 = refScore1;
        //Pekar fortfarnde på första objektet och ändrar till 99
        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        //Skapa ETT object
        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        //Peka variabel mot det första objektet
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: DONE - number2 kopierar bara värdet från number1, de är i övrigt helt separata och bryr sig inte om varandras skit ");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: DONE - struct ser ut som en klass men är en value type, dvs som en mall för ett värde. ");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: DONE - finns bara en instans och båda variablerna pekar mot samma objekt");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: DONE - reference type");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: DONE - Objektet man skapar med new()");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: DONE - De både pekar (refererar) till samma objekt på heapen");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: DONE - Stack<T> är en strukturur jag skapar upp själv, den ligger dock på heapen eftersom den är en klass. Stacken i minnet sköter inte jag. ");

        
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
