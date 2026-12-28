using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Channels;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace HelloWorld
{
    public record Employee(int Id, string Name, string Department, decimal Salary, int DepartmentId = 0);
    public record Department(int Id, string Name);
    public static class InterviewPrograms
    {
        // STRINGS 1-20
        public static string P01_Reverse(string s) 
        { var a = s.ToCharArray(); 
            for (int i = 0, j = a.Length - 1; i < j; i++, j--) 
                (a[i], a[j]) = (a[j], a[i]); 
            return new string(a); 
        }
        public static bool P02_Palindrome(string s) => 
            string.Equals(s, P01_Reverse(s), StringComparison.OrdinalIgnoreCase);

        public static char[] P03_DuplicateCharacters(string s) 
            => s.GroupBy(c => c).Where(g => g.Count() > 1).
            Select(g => g.Key).ToArray();
        public static Dictionary<char, int> P04_CharacterCounts(string s) 
            => s.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        public static char? P05_FirstNonRepeating(string s) 
        { var counts = P04_CharacterCounts(s); 
            foreach (char c in s) 
                if (counts[c] == 1) 
                    return c; 
            return null; }
        public static string P06_RemoveDuplicateCharacters(string s) 
            => new string(s.Distinct().ToArray());

        public static string P07_ReverseEachWord(string s) => 
            Regex.Replace(s, @"\S+", m => P01_Reverse(m.Value));
        public static string P08_ReverseWordOrder(string s) => 
            string.Join(" ", s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Reverse());
        public static bool P09_Anagrams(string a, string b) => 
            a.OrderBy(c => c).SequenceEqual(b.OrderBy(c => c));
        public static (int Vowels, int Consonants) P10_VowelsConsonants(string s) 
        { int v = 0, c = 0; foreach (char x in s.ToLowerInvariant()) 
                if (char.IsLetter(x)) { if ("aeiou".Contains(x)) v++; 
                    else c++; 
                } return (v, c); 
        }
        public static string P11_LongestWord(string s) => Regex.Matches(s, @"\b\w+\b")
            .Select(m => m.Value).OrderByDescending(w => w.Length).FirstOrDefault() ?? "";
        public static string P12_ShortestWord(string s) => Regex.Matches(s, @"\b\w+\b")
            .Select(m => m.Value).OrderBy(w => w.Length).FirstOrDefault() ?? "";
        public static int P13_WordCount(string s) => Regex.Matches(s, @"\b\w+\b").Count;
        public static char? P14_MostFrequentCharacter(string s) 
            => s.Length == 0 ? null : s.GroupBy(c => c).OrderByDescending(g => g.Count()).First().Key;
        public static string P15_LongestUniqueSubstring(string s) 
        { 
            var last = new Dictionary<char, int>(); 
            int start = 0, best = 0, pos = 0; 
            for (int i = 0; i < s.Length; i++) 
            { 
                if (last.TryGetValue(s[i], out int k) && k >= start) 
                    start = k + 1; last[s[i]] = i; 
                if (i - start + 1 > best) 
                { best = i - start + 1; pos = start; 
                } 
            }
            return s.Substring(pos, best); 
        }
        public static bool P16_IsRotation(string a, string b)
            => a.Length == b.Length && (a + a).Contains(b, StringComparison.Ordinal);
        public static string P17_RemoveSpecialCharacters(string s) => 
            Regex.Replace(s, @"[^a-zA-Z0-9\s]", "");
        public static string P18_TitleCase(string s) => 
            Regex.Replace(s, @"\b\w", m => m.Value.ToUpperInvariant());
        public static string P19_Compress(string s) 
        { 
            var b = new StringBuilder(); 
            for (int i = 0; i < s.Length;) 
            { int j = i + 1; 
                while (j < s.Length && s[j] == s[i]) 
                    j++; 
                    b.Append(s[i]).Append(j - i); i = j; 
            } return b.ToString(); }
        public static List<string> P20_AllSubstrings(string s) 
        { var a = new List<string>(); 
            for (int i = 0; i < s.Length; i++)
                for (int n = 1; i + n <= s.Length; n++) 
                    a.Add(s.Substring(i, n)); 
            return a; }
        // NUMBERS 21-35
        public static bool P21_IsPrime(int n) 
        { 
            if (n < 2) return false; 
            for (int i = 2; (long)i * i <= n; i++)
                if (n % i == 0) return false; 
            return true; }
        public static List<long> P22_Fibonacci(int count) 
        { if (count < 0 || count > 93) throw new ArgumentOutOfRangeException(nameof(count)); 
            var a = new List<long>(); long x = 0, y = 1; 
            for (int i = 0; i < count; i++) 
            { a.Add(x); 
                if (i < count - 1) 
                { checked { long next = x + y; x = y; y = next; } } } 
            return a; }
        public static long P23_Factorial(int n) { if (n < 0 || n > 20) throw new ArgumentOutOfRangeException(nameof(n)); long r = 1; for (int i = 2; i <= n; i++) r *= i; return r; }
        public static bool P24_NumberPalindrome(int n) 
            => n >= 0 && n.ToString() == P01_Reverse(n.ToString());
        public static bool P25_Armstrong(int n) 
        { if (n < 0) return false; 
            var digits = n.ToString().Select(c => c - '0').ToArray(); 
            return digits.Sum(d => Math.Pow(d, digits.Length)) == n; 
        }
        public static long P26_ReverseInteger(int n) 
        { long r = 0; long x = Math.Abs((long)n); 
            while (x > 0) { r = r * 10 + x % 10; x /= 10; } 
            return n < 0 ? -r : r; }
        public static int P27_SumDigits(int n) 
        { long x = Math.Abs((long)n);
            int r = 0; 
            while (x > 0) 
            { 
                r += (int)(x % 10); 
                x /= 10; } 
            return r; 
        }
        public static int P28_LargestOfThree(int a, int b, int c) 
            => Math.Max(a, Math.Max(b, c));
        public static (int, int) P29_Swap(int a, int b) 
        {
          a ^= b; 
          b ^= a; 
          a ^= b; 
          return (a, b); 
        }
        public static long P30_Gcd(long a, long b) 
        { 
            a = Math.Abs(a); 
            b = Math.Abs(b); 
            while (b != 0) 
                (a, b) = (b, a % b); 
            return a; 
        }
        public static long P31_Lcm(int a, int b) 
            => a == 0 || b == 0 ? 0 : Math.Abs((long)a / P30_Gcd(a, b) * b);
        public static bool P32_PerfectNumber(int n) 
        { 
            if (n <= 1) 
                return false; 
        
            int sum = 1; 
            for (int i = 2; (long)i * i <= n; i++) 
                if (n % i == 0) 
                { sum += i; 
                    if (i != n / i) 
                        sum += n / i; 
                } return sum == n; 
        }
        public static int[] P33_PrimesTo100() => 
            Enumerable.Range(1, 100).Where(P21_IsPrime).ToArray();
        public static double P34_Power(double x, int exponent) 
        { 
            long e = exponent; 
            bool negative = e < 0; if (negative) e = -e; 
            double result = 1; 
            while (e > 0) { if ((e & 1) != 0) 
                    result *= x; x *= x; e >>= 1; 
            } 
            return negative ? 1 / result : result; 
        }
        public static string P35_DecimalToBinary(int n)
            => Convert.ToString(n, 2);
        // ARRAYS 36-55
        public static (int Min, int Max) P36_MinMax(int[] a) 
        { 
            if (a.Length == 0) throw new ArgumentException("Empty array"); 
            return (a.Min(), a.Max()); 
        }
        public static int? P37_SecondLargest(int[] a) => 
            a.Distinct().OrderByDescending(x => x).Skip(1).Select(x => (int?)x).FirstOrDefault();
        public static int[] P38_ArrayDuplicates(int[] a) => 
            a.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToArray();
        public static int[] P39_ArrayDistinct(int[] a) => a.Distinct().ToArray();
        public static int P40_MissingOne(int[] a, int n) 
        { 
            if (n < 1 || a.Length != n - 1 || a.Any(x => x < 1 || x > n) 
                || a.Distinct().Count() != a.Length) throw new ArgumentException("Expected distinct 1..N with one missing"); 
            return (int)((long)n * (n + 1) / 2 - a.Sum(x => (long)x)); 
        }
        public static List<(int, int)> P41_TwoSumPairs(int[] a, int target) 
        { 
            var seen = new HashSet<int>(); 
            var pairs = new HashSet<(int, int)>(); 
            foreach (int x in a) 
            { 
                long y = (long)target - x; 
                if (y >= int.MinValue && y <= int.MaxValue && seen.Contains((int)y)) 
                    pairs.Add((Math.Min(x, (int)y), Math.Max(x, (int)y))); 
                seen.Add(x); } 
            return pairs.ToList(); 
        }
        public static int[] P42_BubbleSort(int[] input) 
        { 
            var a = (int[])input.Clone(); 
            for (int i = 0; i < a.Length; i++) 
                for (int j = 0; j < a.Length - i - 1; j++) 
                    if (a[j] > a[j + 1]) (a[j], a[j + 1]) = 
                            (a[j + 1], a[j]); 
            return a; 
        }
        public static int[] P43_ReverseArray(int[] input) 
        { 
            var a = (int[])input.Clone(); 
            for (int i = 0, j = a.Length - 1; i < j; i++, j--) 
                (a[i], a[j]) = (a[j], a[i]);
            return a; }
        public static int[] P44_MergeSorted(int[] a, int[] b) { var r = new int[a.Length + b.Length]; int i = 0, j = 0, k = 0; while (i < a.Length && j < b.Length) r[k++] = a[i] <= b[j] ? a[i++] : b[j++]; while (i < a.Length) r[k++] = a[i++]; while (j < b.Length) r[k++] = b[j++]; return r; }
        public static int[] P45_Common(int[] a, int[] b) => a.Intersect(b).ToArray();
        public static int[] P46_Union(int[] a, int[] b) => a.Union(b).ToArray();
        public static int[] P47_Intersection(int[] a, int[] b) => a.Intersect(b).ToArray();
        public static int[] P48_MoveZeros(int[] a) => a.Where(x => x != 0).Concat(a.Where(x => x == 0)).ToArray();
        public static int[] P49_RotateRight(int[] a, int k) 
        { 
            if (a.Length == 0) return []; 
            k = ((k % a.Length) + a.Length) % a.Length; 
            return a.Skip(a.Length - k).Concat(a.Take(a.Length - k)).ToArray(); 
        }
        public static int P50_MaxSubarraySum(int[] a) { if (a.Length == 0) throw new ArgumentException("Empty array"); int best = a[0], current = a[0]; foreach (int x in a.Skip(1)) { current = Math.Max(x, current + x); best = Math.Max(best, current); } return best; }
        public static Dictionary<int, int> P51_Frequencies(int[] a) => a.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
        public static (int[] Even, int[] Odd) P52_SeparateEvenOdd(int[] a) => (a.Where(x => x % 2 == 0).ToArray(), a.Where(x => x % 2 != 0).ToArray());
        public static int? P53_ThirdLargest(int[] a) => a.Distinct().OrderByDescending(x => x).Skip(2).Select(x => (int?)x).FirstOrDefault();
        public static int P54_BinarySearch(int[] sorted, int target) 
        {
            int l = 0, r = sorted.Length - 1; while (l <= r) 
            { int m = l + (r - l) / 2; 
                if (sorted[m] == target) return m; if (sorted[m] < target) l = m + 1; else r = m - 1; } return -1; }
        public static int P55_LinearSearch(int[] a, int target) { for (int i = 0; i < a.Length; i++) if (a[i] == target) return i; return -1; }
        // LINQ 56-70
        public static int[] P56_LinqDuplicates(int[] a) => a.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToArray();
        public static decimal? P57_SecondHighestSalary(IEnumerable<Employee> e)
            => e.Select(x => x.Salary).Distinct().OrderByDescending(x => x).Skip(1).Select(x => (decimal?)x).FirstOrDefault();
        public static Dictionary<string, List<Employee>> P58_GroupByDepartment(IEnumerable<Employee> e) => e.GroupBy(x => x.Department).ToDictionary(g => g.Key, g => g.ToList());
        public static Dictionary<string, Employee> P59_HighestPaidByDepartment(IEnumerable<Employee> e) => e.GroupBy(x => x.Department).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Salary).First());
        public static List<Employee> P60_SalaryAbove50000(IEnumerable<Employee> e) => e.Where(x => x.Salary > 50000m).ToList();
        public static List<Employee> P61_SortBySalaryDescending(IEnumerable<Employee> e) => e.OrderByDescending(x => x.Salary).ToList();
        public static List<(Employee Employee, Department Department)> P62_InnerJoin(IEnumerable<Employee> e, IEnumerable<Department> d) => e.Join(d, x => x.DepartmentId, x => x.Id, (x, y) => (x, y)).ToList();
        public static List<(Employee Employee, Department? Department)> P63_LeftJoin(IEnumerable<Employee> e, IEnumerable<Department> d) => e.GroupJoin(d, x => x.DepartmentId, x => x.Id, (x, ds) => new { x, ds }).SelectMany(t => t.ds.DefaultIfEmpty(), (t, y) => (t.x, y)).ToList();
        public static List<Employee> P64_TopThreePaid(IEnumerable<Employee> e) => e.OrderByDescending(x => x.Salary).Take(3).ToList();
        public static Dictionary<string, int> P65_EmployeeCounts(IEnumerable<Employee> e) 
            => e.GroupBy(x => x.Department).ToDictionary(g => g.Key, g => g.Count());
        public static List<int> P66_LinqDistinct(IEnumerable<int> a) => a.Distinct().ToList();
        public static Dictionary<int, Employee> P67_ToDictionary(IEnumerable<Employee> e) => e.ToDictionary(x => x.Id);
        public static char? P68_LinqFirstUnique(string s) => s.GroupBy(c => c).Where(g => g.Count() == 1).OrderBy(g => s.IndexOf(g.Key)).Select(g => (char?)g.Key).FirstOrDefault();
        public static (List<int[]> Nested, List<int> Flattened) P69_SelectVsSelectMany(IEnumerable<int[]> arrays) { var a = arrays.ToList(); return (a.Select(x => x).ToList(), a.SelectMany(x => x).ToList()); }
        public static (int Before, int After, int Snapshot) P70_DeferredVsImmediate() { var a = new List<int> { 1, 2 }; var deferred = a.Where(x => x > 1); var snapshot = deferred.ToList(); int before = deferred.Count(); a.Add(3); return (before, deferred.Count(), snapshot.Count); }
        // COLLECTIONS 71-80
        public static Dictionary<string, int> P71_WordFrequencies(string s) => Regex.Matches(s, @"\b\w+\b").Select(m => m.Value.ToLowerInvariant()).GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
        public static List<int> P72_ListDuplicates(List<int> a) => a.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        public static List<int> P73_HashSetDistinct(IEnumerable<int> a) { var set = new HashSet<int>(); return a.Where(set.Add).ToList(); }
        public static List<KeyValuePair<string, int>> P74_SortDictionaryByValue(Dictionary<string, int> d) => d.OrderBy(kv => kv.Value).ToList();
        public static int? P75_FirstUniqueNumber(IEnumerable<int> numbers) { var a = numbers.ToList(); var d = a.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count()); foreach (int x in a) if (d[x] == 1) return x; return null; }
        public static Dictionary<string, int> P76_MergeDictionaries(Dictionary<string, int> a, Dictionary<string, int> b) { var r = new Dictionary<string, int>(a); foreach (var kv in b) r[kv.Key] = kv.Value; return r; }
        public sealed class P77_ArrayStack<T> { private T[] data = new T[4]; private int count; public int Count => count; public void Push(T x) { if (count == data.Length) Array.Resize(ref data, data.Length * 2); data[count++] = x; } public T Pop() { if (count == 0) throw new InvalidOperationException("Empty stack"); T x = data[--count]; data[count] = default!; return x; } }
        public sealed class P78_ArrayQueue<T> { private T[] data = new T[4]; private int head, count; public int Count => count; public void Enqueue(T x) { if (count == data.Length) { var next = new T[data.Length * 2]; for (int i = 0; i < count; i++) next[i] = data[(head + i) % data.Length]; data = next; head = 0; } data[(head + count) % data.Length] = x; count++; } public T Dequeue() { if (count == 0) throw new InvalidOperationException("Empty queue"); T x = data[head]; data[head] = default!; head = (head + 1) % data.Length; count--; return x; } }
        public static bool P79_BalancedBrackets(string s) { var stack = new Stack<char>(); foreach (char c in s) { if ("([{ ".Contains(c) && c != ' ') stack.Push(c); else if (")] }".Contains(c) && c != ' ') { if (stack.Count == 0) return false; char x = stack.Pop(); if ((x, c) is not (('(', ')') or ('[', ']') or ('{', '}'))) return false; } } return stack.Count == 0; }
        public sealed class P80_LruCache<K, V> where K : notnull { private readonly int capacity; private readonly Dictionary<K, LinkedListNode<(K Key, V Value)>> map = new(); private readonly LinkedList<(K Key, V Value)> order = new(); public P80_LruCache(int capacity) { if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity)); this.capacity = capacity; } public bool TryGet(K key, out V value) { if (map.TryGetValue(key, out var node)) { order.Remove(node); order.AddFirst(node); value = node.Value.Value; return true; } value = default!; return false; } public void Put(K key, V value) { if (map.TryGetValue(key, out var node)) { order.Remove(node); map.Remove(key); } else if (map.Count == capacity) { var last = order.Last!; map.Remove(last.Value.Key); order.RemoveLast(); } map[key] = order.AddFirst((key, value)); } }
        // OOP 81-90
        public sealed class P81_Singleton {
            private static readonly Lazy<P81_Singleton> instance = new(() => new P81_Singleton());
            private P81_Singleton() { } public static P81_Singleton Instance => instance.Value; 
        }
        public class P82_Base { public virtual string Describe() => "Base"; public string Format(int n) => n.ToString(); public string Format(string s) => s; }
        public sealed class P82_Derived : P82_Base { public override string Describe() => "Derived"; }
        public abstract class P83_Shape { public abstract double Area(); }
        public sealed class P83_Circle(double radius) : P83_Shape { public override double Area() => Math.PI * radius * radius; }
        public interface P84_IPrintable { string Print(); }
        public interface P84_ISavable { void Save(); }
        public sealed class P84_Document : P84_IPrintable, P84_ISavable { public string Print() => "Printed"; public void Save() { } }
        public sealed class P85_ConstructorChain { 
            public string Name { get; } 
            public int Age { get; } 
            public P85_ConstructorChain() : this("Unknown", 0) { } 
            public P85_ConstructorChain(string name) : this(name, 0) { } 
            public P85_ConstructorChain(string name, int age) { Name = name; Age = age; } }
        public interface P86_IGreeter { string Greet(string name); }
        public sealed class P86_Greeter : P86_IGreeter 
        { public string Greet(string name) => $"Hello, {name}"; }
        public sealed class P86_Controller(P86_IGreeter greeter) 
        { public string Get(string name) => greeter.Greet(name); }
        public interface P87_INotification { string Send(string message); }
        public sealed class P87_EmailNotification : P87_INotification 
        { public string Send(string message) => "Email: " + message; }
        public sealed class P87_SmsNotification : P87_INotification 
        { public string Send(string message) => "SMS: " + message; }
        public static P87_INotification P87_Factory(string kind) 
            => kind.ToLowerInvariant() switch { 
                "email" => new P87_EmailNotification(), 
                "sms" => new P87_SmsNotification(), 
                _ => throw new ArgumentException("Unknown kind") };
        public sealed class P88_BankAccount 
        { 
            private decimal balance; 
            public decimal Balance => balance; 
            public void Deposit(decimal amount) { 
                if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount)); 
                balance += amount; 
            } 
            public void Withdraw(decimal amount) 
            { if (amount <= 0 || amount > balance) 
                    throw new ArgumentOutOfRangeException(nameof(amount)); balance -= amount; 
            } 
        }
        public sealed class P89_BusinessException(string message) : Exception(message);
        public interface P90_IRepository<T> where T : class 
        { void Add(T item); 
        IReadOnlyList<T> GetAll(); 
        }
        public sealed class P90_InMemoryRepository<T> : P90_IRepository<T> where T : class 
        { 
            private readonly List<T> items = []; 
            public void Add(T item) => items.Add(item); 
            public IReadOnlyList<T> GetAll() => items.AsReadOnly(); 
        }
        // ADVANCED 91-100
        public static async Task<string> P91_AsyncMethod(CancellationToken ct = default) 
        { 
            await Task.Delay(100, ct); return "Completed"; 
        }
        public static async Task<int[]> P92_WhenAll(IEnumerable<int> values) 
            => await Task.WhenAll(values.Select(async x => { 
                await Task.Delay(10); return x * x; 
            }));
        public static int P93_ThreadSafeIncrement(int workers, int increments) 
        { 
            int counter = 0; Parallel.For(0, workers, _ => 
            { 
                for (int i = 0; i < increments; i++) 
                    Interlocked.Increment(ref counter); }); 
            return counter; 
        }
        public static async Task<List<int>> P94_ProducerConsumer(IEnumerable<int> items) 
        { 
            var channel = Channel.CreateUnbounded<int>(); 
            var producer = Task.Run(async () => 
            { 
                foreach (int x in items) await channel.Writer.WriteAsync(x); 
                channel.Writer.Complete(); }); 
                var result = new List<int>(); 
                await foreach (int x in channel.Reader.ReadAllAsync()) 
                result.Add(x); 
                await producer; 
               return result; 
            }
        public static T? P95_JsonRoundTrip<T>(T value) 
            => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value));
        public static List<T> P96_Paginate<T>(IEnumerable<T> items, int page, int size) 
        { 
            if (page < 1 || size < 1) throw new ArgumentOutOfRangeException(); 
            return items.Skip(checked((page - 1) * size)).Take(size).ToList(); 
        }
        public static async Task<T> P97_Retry<T>(Func<Task<T>> operation, int attempts = 3) 
        { 
            if (attempts < 1) throw new ArgumentOutOfRangeException(nameof(attempts)); 
            for (int i = 1; ; i++) 
            { 
                try { return await operation(); 
                } 
                catch (Exception ex) when 
                (ex is not OperationCanceledException && i < attempts) 
                { await Task.Delay(100 * i); 
                } 
            } 
        }
       // public static WebApplication P98_CreateCrudApi(string[] args) { var builder = WebApplication.CreateBuilder(args); var app = builder.Build(); var data = new Dictionary<int, string>(); app.MapGet("/items", () => Results.Ok(data)); app.MapGet("/items/{id:int}", (int id) => data.TryGetValue(id, out var name) ? Results.Ok(name) : Results.NotFound()); app.MapPost("/items/{id:int}", (int id, string name) => { if (data.ContainsKey(id)) return Results.Conflict(); data[id] = name; return Results.Created($"/items/{id}", name); }); app.MapPut("/items/{id:int}", (int id, string name) => { if (!data.ContainsKey(id)) return Results.NotFound(); data[id] = name; return Results.NoContent(); }); app.MapDelete("/items/{id:int}", (int id) => data.Remove(id) ? Results.NoContent() : Results.NotFound()); return app; }
        //public static IApplicationBuilder P99_CustomMiddleware(IApplicationBuilder app) => app.Use(async (context, next) => { context.Response.Headers["X-Interview-Test"] = "CSharp"; await next(context); });
        public static T P100_Cached<T>(IMemoryCache cache, string key, Func<T> factory, TimeSpan duration) 
        { if (cache.TryGetValue(key, out T? value)) 
                return value!; 
            T result = factory(); 
            cache.Set(key, result, duration); 
            return result; 
        }
    }

}
