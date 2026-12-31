namespace ConsoleApp10
{
    using System;
    using System.Collections.Generic;

    namespace GenericsAssignment
    {
        // Q1
        // What is a generic class? Why use generics?
        // A generic class is a class that is defined with one or more type parameters (written between < and >,
        // for example Container<T>) instead of a fixed data type. The real type is chosen when the object is
        // created, for example Container<int> or Container<string>.
        // Generics are used because they give type safety (errors are found at compile time instead of runtime),
        // code reuse (one class works with many types), better performance (no boxing/unboxing for value types
        // and no casting, compared with using object), and cleaner code.

        // Q2
        public class Container<T>
        {
            private readonly List<T> _items = new List<T>();

            public int Count
            {
                get { return _items.Count; }
            }

            public virtual void Add(T item)
            {
                _items.Add(item);
            }

            public T Get(int index)
            {
                return _items[index];
            }
        }

        // Q3
        public class Pair<TKey, TValue>
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }

            public Pair(TKey key, TValue value)
            {
                Key = key;
                Value = value;
            }

            public override string ToString()
            {
                return $"{Key} : {Value}";
            }
        }

        // Theoretical Q3
        // What are multiple type parameters?
        // A generic type (or method) can have more than one type parameter, separated by commas, such as
        // Pair<TKey, TValue>. Each type parameter can be replaced by a different type, for example
        // Pair<string, int>, or by the same type. A known example from .NET is Dictionary<TKey, TValue>.

        public static class GenericHelper
        {
            // Q4
            public static void Swap<T>(ref T first, ref T second)
            {
                T temp = first;
                first = second;
                second = temp;
            }

            // Theoretical Q4
            // What is a generic method?
            // A generic method is a method that has its own type parameters (like Swap<T>). It can be declared
            // inside a normal class or a generic class. The type is given when the method is called, or the
            // compiler infers it from the arguments, so the same logic works with any type.

            // Q5
            public static T FindMax<T>(T[] items) where T : IComparable<T>
            {
                if (items == null || items.Length == 0)
                    throw new ArgumentException("The array must contain at least one item.");

                T max = items[0];
                for (int i = 1; i < items.Length; i++)
                {
                    if (items[i].CompareTo(max) > 0)
                        max = items[i];
                }

                return max;
            }
        }

        // Q6
        public interface IRepository<T>
        {
            void Add(T item);
            bool Remove(T item);
            T Get(int index);
            IEnumerable<T> GetAll();
        }

        public class ListRepository<T> : IRepository<T>
        {
            private readonly List<T> _items = new List<T>();

            public void Add(T item)
            {
                _items.Add(item);
            }

            public bool Remove(T item)
            {
                return _items.Remove(item);
            }

            public T Get(int index)
            {
                return _items[index];
            }

            public IEnumerable<T> GetAll()
            {
                return _items;
            }
        }

        // Theoretical Q6
        // What is a generic interface?
        // A generic interface is an interface that is declared with one or more type parameters, such as
        // IRepository<T>. It defines a contract that can work with any type, and each class that implements
        // it decides the real type, for example ListRepository<string> implements IRepository<string>.
        // Examples from .NET are IEnumerable<T>, IComparable<T> and IList<T>.

        // Q7
        public class ValueBox<T> where T : struct
        {
            public T Value { get; set; }

            public ValueBox(T value)
            {
                Value = value;
            }

            public bool IsDefault()
            {
                return Value.Equals(default(T));
            }
        }

        // Theoretical Q7
        // What is the 'struct' constraint?
        // where T : struct means that T must be a non-nullable value type, such as int, double, bool, DateTime
        // or a custom struct. Reference types (like string) and Nullable<T> are not allowed and cause a
        // compile-time error. It is used when the generic code depends on value-type behavior.

        // Q8
        public class ReferenceHolder<T> where T : class
        {
            public T Item { get; set; }

            public ReferenceHolder(T item)
            {
                Item = item;
            }

            public bool HasValue()
            {
                return Item != null;
            }
        }

        // Theoretical Q8
        // What is the 'class' constraint?
        // where T : class means that T must be a reference type (a class, an interface, a delegate, an array,
        // or string). Value types like int are not allowed. It lets the generic code compare T with null
        // and use reference-type behavior.

        // Q9
        public class Product
        {
            public string Name { get; set; } = "New Product";
            public decimal Price { get; set; }
        }

        public static class Factory
        {
            public static T Create<T>() where T : new()
            {
                return new T();
            }
        }

        // Theoretical Q9
        // What is the 'new()' constraint?
        // where T : new() means that T must have a public parameterless constructor, so the generic code
        // can create an object using new T(). Abstract classes and types without a parameterless constructor
        // are not allowed. When it is used with other constraints, it must be written last.

        // Q10
        public interface IPrintable
        {
            void Print();
        }

        public class Book : IPrintable
        {
            public string Title { get; set; }

            public Book()
            {
                Title = "Untitled";
            }

            public Book(string title)
            {
                Title = title;
            }

            public void Print()
            {
                Console.WriteLine($"Book: {Title}");
            }
        }

        public class Printer<T> where T : IPrintable
        {
            public void PrintItem(T item)
            {
                item.Print();
            }
        }

        // Theoretical Q10
        // What is the interface constraint?
        // where T : IPrintable means that T must implement the specified interface. This allows the generic
        // code to call the members of that interface on objects of type T (for example item.Print()),
        // which wouldn't be possible for an unconstrained T.

        // Q11
        public class Employee
        {
            public string Name { get; set; }
            public decimal Salary { get; set; }

            public virtual decimal GetTotalPay()
            {
                return Salary;
            }
        }

        public class Manager : Employee
        {
            public decimal Bonus { get; set; }

            public override decimal GetTotalPay()
            {
                return Salary + Bonus;
            }
        }

        public class EmployeeReport<T> where T : Employee
        {
            public void PrintEmployee(T employee)
            {
                Console.WriteLine($"{employee.Name} : {employee.GetTotalPay()} EGP");
            }
        }

        // Theoretical Q11
        // What is the base class constraint?
        // where T : Employee means that T must be the Employee class itself or a class that inherits from it.
        // This allows the generic code to use the members of the base class (Name, Salary, GetTotalPay).
        // Only one base class can be used in the constraints of a type parameter.

        // Q12
        public class Processor<T> where T : class, IPrintable, new()
        {
            public T CreateAndPrint()
            {
                T item = new T();
                item.Print();
                return item;
            }
        }

        // Theoretical Q12
        // How do you apply multiple constraints?
        // The constraints are written after the where keyword, separated by commas, for example
        // where T : class, IPrintable, new(). The order matters: class or struct (or a base class) comes first,
        // then the interfaces, and new() comes last. When there is more than one type parameter, each one
        // has its own where clause, for example where TKey : class where TValue : new().

        // Q13
        public static class DefaultValues
        {
            public static T GetDefault<T>()
            {
                return default(T);
            }
        }

        // Theoretical Q13
        // What does the 'default' keyword do in generics?
        // default(T) returns the default value of type T. The real type is not known when the generic code is
        // written, so default is used to get a suitable value: 0 for numeric types, false for bool, null for
        // reference types and nullable types, and a struct with all its fields set to their default values.
        // It is useful when a generic method needs to return "nothing", for example when an item is not found.

        // Q14
        public class SafeList<T>
        {
            private readonly List<T> _items = new List<T>();

            public int Count
            {
                get { return _items.Count; }
            }

            public T this[int index]
            {
                get { return Get(index); }
            }

            public void Add(T item)
            {
                _items.Add(item);
            }

            public T Get(int index)
            {
                if (index < 0 || index >= _items.Count)
                    return default(T);

                return _items[index];
            }
        }

        // Q18
        public class Counter<T>
        {
            public static int Count;

            public Counter()
            {
                Count++;
            }
        }

        // Theoretical Q18
        // How do static members work in generic types?
        // Each constructed type (for example Counter<int> and Counter<string>) has its own separate copy of the
        // static members, so they are not shared between different type arguments. All the objects of the same
        // constructed type share the same static members. A static constructor is also executed once for each
        // constructed type. The static members are accessed through a constructed type, like Counter<int>.Count.

        // Q19
        public class StringContainer : Container<string>
        {
            public string Join(string separator)
            {
                string result = string.Empty;

                for (int i = 0; i < Count; i++)
                {
                    if (i > 0)
                        result += separator;

                    result += Get(i);
                }

                return result;
            }
        }

        public class LoggingContainer<T> : Container<T>
        {
            public override void Add(T item)
            {
                Console.WriteLine($"Adding item: {item}");
                base.Add(item);
            }
        }

        // Theoretical Q19
        // How can you inherit from a generic class?
        // There are three common ways:
        // 1. Give a real type for the type parameter, so the derived class is not generic:
        //    class StringContainer : Container<string>
        // 2. Keep the derived class generic and pass its type parameter to the base class:
        //    class LoggingContainer<T> : Container<T>
        // 3. Add more type parameters to the derived class: class Example<T, U> : Container<T>
        // A non-generic class can't inherit from an open generic type like Container<T> without specifying the type.

        // Q20
        public class Cache<TKey, TValue>
        {
            private class CacheEntry
            {
                public TValue Value;
                public DateTime ExpiresAt;
            }

            private readonly Dictionary<TKey, CacheEntry> _entries = new Dictionary<TKey, CacheEntry>();
            private readonly TimeSpan _defaultExpiration;

            public Cache(TimeSpan defaultExpiration)
            {
                _defaultExpiration = defaultExpiration;
            }

            public int Count
            {
                get
                {
                    RemoveExpired();
                    return _entries.Count;
                }
            }

            public void Add(TKey key, TValue value)
            {
                Add(key, value, _defaultExpiration);
            }

            public void Add(TKey key, TValue value, TimeSpan expiration)
            {
                CacheEntry entry = new CacheEntry();
                entry.Value = value;
                entry.ExpiresAt = DateTime.UtcNow.Add(expiration);

                _entries[key] = entry;
            }

            public TValue Get(TKey key)
            {
                if (!Contains(key))
                    return default(TValue);

                return _entries[key].Value;
            }

            public bool Remove(TKey key)
            {
                return _entries.Remove(key);
            }

            public bool Contains(TKey key)
            {
                CacheEntry entry;
                if (!_entries.TryGetValue(key, out entry))
                    return false;

                if (IsExpired(entry))
                {
                    _entries.Remove(key);
                    return false;
                }

                return true;
            }

            public void RemoveExpired()
            {
                List<TKey> expiredKeys = new List<TKey>();

                foreach (KeyValuePair<TKey, CacheEntry> item in _entries)
                {
                    if (IsExpired(item.Value))
                        expiredKeys.Add(item.Key);
                }

                foreach (TKey key in expiredKeys)
                {
                    _entries.Remove(key);
                }
            }

            private bool IsExpired(CacheEntry entry)
            {
                return entry.ExpiresAt <= DateTime.UtcNow;
            }
        }

        internal class Program
        {
            static void Main(string[] args)
            {
                PrintTitle("Q2 - Container<T>");
                Container<int> numbers = new Container<int>();
                numbers.Add(10);
                numbers.Add(20);
                Console.WriteLine($"First item  : {numbers.Get(0)}");
                Console.WriteLine($"Second item : {numbers.Get(1)}");
                Console.WriteLine($"Count       : {numbers.Count}");

                PrintTitle("Q3 - Pair<TKey, TValue>");
                Pair<string, int> pair = new Pair<string, int>("Age", 25);
                Console.WriteLine(pair);

                PrintTitle("Q4 - Swap<T>");
                int a = 5;
                int b = 10;
                GenericHelper.Swap(ref a, ref b);
                Console.WriteLine($"Integers after swap : a = {a}, b = {b}");

                string first = "Hello";
                string second = "World";
                GenericHelper.Swap(ref first, ref second);
                Console.WriteLine($"Strings after swap  : first = {first}, second = {second}");

                PrintTitle("Q5 - FindMax<T>");
                int maxNumber = GenericHelper.FindMax(new[] { 3, 9, 4 });
                double maxDouble = GenericHelper.FindMax(new[] { 2.5, 1.5, 7.25 });
                string maxText = GenericHelper.FindMax(new[] { "apple", "pear", "banana" });
                Console.WriteLine($"Max of ints    : {maxNumber}");
                Console.WriteLine($"Max of doubles : {maxDouble}");
                Console.WriteLine($"Max of strings : {maxText}");

                PrintTitle("Q6 - IRepository<T>");
                IRepository<string> repository = new ListRepository<string>();
                repository.Add("Cairo");
                repository.Add("Giza");
                repository.Add("Alexandria");
                repository.Remove("Giza");
                foreach (string city in repository.GetAll())
                {
                    Console.WriteLine(city);
                }

                PrintTitle("Q7 - struct constraint");
                ValueBox<int> intBox = new ValueBox<int>(5);
                ValueBox<double> zeroBox = new ValueBox<double>(0);
                bool intBoxIsDefault = intBox.IsDefault();
                bool zeroBoxIsDefault = zeroBox.IsDefault();
                Console.WriteLine($"ValueBox<int> value 5   - IsDefault : {intBoxIsDefault}");
                Console.WriteLine($"ValueBox<double> value 0 - IsDefault : {zeroBoxIsDefault}");

                PrintTitle("Q8 - class constraint");
                ReferenceHolder<string> filled = new ReferenceHolder<string>("text");
                ReferenceHolder<string> empty = new ReferenceHolder<string>(null);
                bool filledHasValue = filled.HasValue();
                bool emptyHasValue = empty.HasValue();
                Console.WriteLine($"Holder with text - HasValue : {filledHasValue}");
                Console.WriteLine($"Holder with null - HasValue : {emptyHasValue}");

                PrintTitle("Q9 - new() constraint");
                Product product = Factory.Create<Product>();
                Console.WriteLine($"Created product : {product.Name}");

                PrintTitle("Q10 - interface constraint");
                Printer<Book> bookPrinter = new Printer<Book>();
                bookPrinter.PrintItem(new Book("C# Generics"));

                PrintTitle("Q11 - base class constraint");
                EmployeeReport<Manager> managerReport = new EmployeeReport<Manager>();
                Manager manager = new Manager();
                manager.Name = "Sara";
                manager.Salary = 8000;
                manager.Bonus = 1500;
                managerReport.PrintEmployee(manager);

                PrintTitle("Q12 - multiple constraints");
                Processor<Book> processor = new Processor<Book>();
                Book createdBook = processor.CreateAndPrint();
                Console.WriteLine($"Created book title : {createdBook.Title}");

                PrintTitle("Q13 - default");
                int defaultInt = DefaultValues.GetDefault<int>();
                bool defaultBool = DefaultValues.GetDefault<bool>();
                string defaultString = DefaultValues.GetDefault<string>();
                string defaultStringText = defaultString == null ? "null" : defaultString;
                Console.WriteLine($"default(int)    : {defaultInt}");
                Console.WriteLine($"default(bool)   : {defaultBool}");
                Console.WriteLine($"default(string) : {defaultStringText}");

                PrintTitle("Q14 - SafeList<T>");
                SafeList<string> names = new SafeList<string>();
                names.Add("Ali");
                names.Add("Sara");
                string validName = names[1];
                string invalidName = names[10];
                string invalidNameText = invalidName == null ? "null" : invalidName;
                Console.WriteLine($"Index 1  : {validName}");
                Console.WriteLine($"Index 10 : {invalidNameText}");

                SafeList<int> scores = new SafeList<int>();
                scores.Add(90);
                int validScore = scores.Get(0);
                int invalidScore = scores.Get(5);
                Console.WriteLine($"Score at index 0 : {validScore}");
                Console.WriteLine($"Score at index 5 : {invalidScore}");

                PrintTitle("Q18 - static members in generic types");
                Counter<int> intCounter1 = new Counter<int>();
                Counter<int> intCounter2 = new Counter<int>();
                Counter<string> stringCounter = new Counter<string>();
                int intCount = Counter<int>.Count;
                int stringCount = Counter<string>.Count;
                Console.WriteLine($"Counter<int>.Count    : {intCount}");
                Console.WriteLine($"Counter<string>.Count : {stringCount}");

                PrintTitle("Q19 - inheriting from a generic class");
                StringContainer words = new StringContainer();
                words.Add("Hello");
                words.Add("Generic");
                words.Add("World");
                string joined = words.Join(" ");
                Console.WriteLine($"StringContainer joined : {joined}");

                LoggingContainer<int> loggingContainer = new LoggingContainer<int>();
                loggingContainer.Add(7);
                loggingContainer.Add(8);
                Console.WriteLine($"LoggingContainer count : {loggingContainer.Count}");

                PrintTitle("Q20 - Cache<TKey, TValue>");
                Cache<string, int> cache = new Cache<string, int>(TimeSpan.FromSeconds(10));
                cache.Add("permanent", 100);
                cache.Add("temporary", 200, TimeSpan.FromMilliseconds(300));

                bool hasPermanent = cache.Contains("permanent");
                bool hasTemporary = cache.Contains("temporary");
                int permanentValue = cache.Get("permanent");
                Console.WriteLine($"Contains permanent : {hasPermanent}");
                Console.WriteLine($"Contains temporary : {hasTemporary}");
                Console.WriteLine($"Value of permanent : {permanentValue}");

                Console.WriteLine("Waiting for the temporary item to expire...");
                System.Threading.Thread.Sleep(500);

                hasTemporary = cache.Contains("temporary");
                int temporaryValue = cache.Get("temporary");
                Console.WriteLine($"Contains temporary : {hasTemporary}");
                Console.WriteLine($"Value of temporary : {temporaryValue}");

                bool removed = cache.Remove("permanent");
                bool stillHasPermanent = cache.Contains("permanent");
                int remainingCount = cache.Count;
                Console.WriteLine($"Removed permanent  : {removed}");
                Console.WriteLine($"Contains permanent : {stillHasPermanent}");
                Console.WriteLine($"Items left         : {remainingCount}");
            }

            static void PrintTitle(string title)
            {
                Console.WriteLine();
                Console.WriteLine("--- " + title + " ---");
            }
        }
    }
}
