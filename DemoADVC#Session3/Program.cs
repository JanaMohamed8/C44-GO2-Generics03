using System.Collections;

namespace DemoADVC_Session3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region HashTable
            //#region Intro
            //Hashtable PhoneBook = new Hashtable(new StringEqualityComprarer())
            //{
            //    {"Mona" , 111 },
            //    {"Hoda", 222 }
            //};
            //PhoneBook.Add("Jana", 333);
            //PhoneBook.Add("Toka", 444);
            ////PhoneBook.Add("Mona", 111); exception. Item has already been added
            //foreach (DictionaryEntry item in PhoneBook)
            //{
            //    Console.WriteLine($"Name : {item.Key} => Number : {item.Value}");
            //} 
            //#endregion
            //#region Indexer
            //Console.WriteLine(PhoneBook["Jana"]); //Indexer to get
            //PhoneBook["Toka"] = 999;//Indexer to set
            //PhoneBook["Yara"] = 100;//Indexer to add

            //Console.WriteLine("-------------------------After Using Indexer-----------");
            //foreach (DictionaryEntry item in PhoneBook)
            //{
            //    Console.WriteLine($"Name : {item.Key} => Number : {item.Value}");
            //}
            //#endregion
            //#region IEqualityComparer
            //// PhoneBook.Add("yara", 1111); Key in dictionary: 'Yara'  Key being added: 'yara'
            //Console.WriteLine("-------------------------After Using IEqualityComparer-----------");
            //foreach (DictionaryEntry item in PhoneBook)
            //{
            //    Console.WriteLine($"Name : {item.Key} => Number : {item.Value}");
            //}


            //#endregion
            //#region Safe code For adding
            //if(!PhoneBook.ContainsKey("Rana"))
            //{
            //    PhoneBook.Add("Rana", 188888);
            //}
            //else
            //{
            //    Console.WriteLine("Contains");
            //}
            //Console.WriteLine("-------------------------After Using Safe code For adding-----------");
            //foreach (DictionaryEntry item in PhoneBook)
            //{
            //    Console.WriteLine($"Name : {item.Key} => Number : {item.Value}");
            //}
            //#endregion

            #endregion
            #region Dictionary -> Genaric
            //#region Intro

            //Dictionary<string,int> PhoneBook = new Dictionary<string, int>(new StringEqualityComprarer())
            //{
            //    {"Mona" , 111 },
            //    {"Hoda", 222 }
            //};
            //PhoneBook.Add("Jana", 333);
            //PhoneBook.Add("Toka", 444);
            //// PhoneBook.Add("Mona", 111); An item with the same key has already been added. Key: Mona 
            //foreach (KeyValuePair<string,int> item in PhoneBook)
            //{
            //    Console.WriteLine($"Name : {item.Key} => Number : {item.Value}");
            //}
            //#endregion
            //#region Safe Code For Adding Value
            //Console.WriteLine("-----------SAFE CODE------------");
            //bool result = PhoneBook.TryGetValue("Mona", out int MonaNumber);
            //Console.WriteLine(result);
            //Console.WriteLine(MonaNumber);
            //#endregion
            //#region Safe Code For Adding Key
            //Console.WriteLine("-----------SAFE CODE KEY------------");
            // if(PhoneBook.ContainsKey("Mona"))
            //{
            //    Console.WriteLine(PhoneBook["Mona"]);
            //}
            //else
            //{
            //    Console.WriteLine("Mona Is not Exist");
            //}

            //#endregion
            //#region Indexer
            //Console.WriteLine("-----------Indexer------------");
            //Console.WriteLine(PhoneBook["Jana"]); //Indexer to get
            //PhoneBook["Toka"] = 10110;//Indexer to set
            //PhoneBook["Yara"] = 100;//Indexer to add

            //Console.WriteLine("-------------------------After Using Indexer-----------");
            //foreach (KeyValuePair<string, int> item in PhoneBook)
            //{
            //    Console.WriteLine($"Name : {item.Key} => Number : {item.Value}");
            //}

            //#endregion
            //#region IEqualityComparer
            ////PhoneBook.Add("yara", 1111); An item with the same key has already been added. Key: yara
            //Console.WriteLine("-------------------------After Using IEqualityComparer-----------");
            //foreach (KeyValuePair<string, int> item in PhoneBook)
            //{
            //    Console.WriteLine($"Name : {item.Key} => Number : {item.Value}");
            //}
            //#endregion
            //#region User Define Emplyee Stored In Dictionary
            //Employee employee1 = new Employee(10, "Ali", 2_000);
            //Employee employee2 = new Employee(20, "dalia", 3_000);
            //Employee employee3 = new Employee(30, "rami", 4_000);
            //Employee employee4 = new Employee(10, "Ali", 2_000); //skiped
            //Dictionary<Employee,string> employees = new Dictionary<Employee, string>()
            //{
            //    [employee1] = "Frist",
            //    [employee2] = "Second",
            //    [employee3] = "Third",
            //    [employee4] = "Fourth",
            //};
            //foreach (KeyValuePair<Employee,string> item in employees)
            //{
            //    Console.WriteLine(item);
            //}
            //#endregion
            #endregion
            #region SortedDictionary -> Genaric
            //#region Built in

            //SortedDictionary<string, int> PhoneBook = new SortedDictionary<string, int>(new StringComparer())
            //{
            //    {"Omar" , 111 },
            //    {"Radi", 222 },
            //    {"Ahmed" , 333 },
            //};
            //PhoneBook.Add("Jana", 666);
            //PhoneBook.Add("Toka",999);

            //foreach (KeyValuePair<string, int> item in PhoneBook)
            //{
            //    Console.WriteLine($"Name : {item.Key} => Number : {item.Value}");
            //}
            //#endregion
            //#region User Defined Employee
            //Employee employee1 = new Employee(10, "yazan", 2_000);
            //Employee employee2 = new Employee(20, "dalia", 3_000);
            //Employee employee3 = new Employee(30, "rami", 4_000);

            //SortedDictionary<Employee, string> employees = new SortedDictionary<Employee, string>(new EmployeeSortedByName())
            //{
            //    [employee1] = "Frist",
            //    [employee2] = "Second",
            //    [employee3] = "Third",

            //};
            //foreach (KeyValuePair<Employee, string> item in employees)
            //{
            //    Console.WriteLine(item);
            //}
            //#endregion

            #endregion
            #region sortedList -> Genaric
            //SortedList<string, int> PhoneBook = new SortedList<string, int>()
            //{
            //    {"Omar" , 111 },
            //    {"Radi", 222 },
            //    {"Ahmed" , 333 },
            //};
            //Console.WriteLine(PhoneBook.GetValueAtIndex(0));
            //Console.WriteLine(PhoneBook.GetKeyAtIndex(0));

            //foreach (var item in PhoneBook)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region HashSet
            //#region Built in
            //HashSet<string> Names = new HashSet<string>();
            //Names.Add("Jana");
            //Names.Add("Ali");
            //Names.Add("Dalia");
            //Names.Add("Hoda");
            //Names.Add("Rana");
            //Names.Add("Rana");
            //Names.Add("Dalia");
            //Names.Add("Mariam");
          
            //foreach (var item in Names)
            //{
            //    Console.WriteLine(item);
            //}

            //#endregion
            //#region User Defined
            //Employee employee1 = new Employee(10, "yazan", 2_000);
            //Employee employee2 = new Employee(20, "dalia", 3_000);
            //Employee employee3 = new Employee(30, "rami", 4_000);
            //Employee employee4 = new Employee(30, "rami", 4_000);
            ////Override Equals to check on object not refrence
            //HashSet<Employee> employees = new HashSet<Employee>()
            //{
            //    employee1 ,
            //    employee2 ,
            //    employee3,
            //    employee4
            //};
            //foreach (var item in employees)
            //{
            //    Console.WriteLine(item);
            //}
            //#endregion
            #endregion

        }
    }
}
