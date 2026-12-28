using HelloWorld;
using Microsoft.Extensions.Caching.Memory;

Console.WriteLine("Hello, World!");


PracticeSet ps = new PracticeSet();
ps.stringOperation();

// ============================================
// TOP 100 C# INTERVIEW MACHINE TEST PROGRAMS
// ============================================

// ============================================
// 1. STRING PROGRAMS (1-20)
// ============================================

// 1. Reverse a string without using built-in methods.
// 2. Check whether a string is a palindrome.
// 3. Find duplicate characters in a string.
// 4. Count the occurrence of each character in a string.
// 5. Find the first non-repeating character in a string.
// 6. Remove duplicate characters from a string.
// 7. Reverse each word in a sentence.
// 8. Reverse the order of words in a sentence.
// 9. Check whether two strings are anagrams.
// 10. Count vowels and consonants in a string.
// 11. Find the longest word in a sentence.
// 12. Find the shortest word in a sentence.
// 13. Count the number of words in a string.
// 14. Find the most frequently occurring character.
// 15. Find the longest substring without repeating characters.
// 16. Check whether one string is a rotation of another.
// 17. Remove special characters from a string.
// 18. Convert the first letter of every word to uppercase.
// 19. Compress a string using character counts (aaabbc -> a3b2c1).
// 20. Find all possible substrings of a string.

// ============================================
// 2. NUMBER PROGRAMS (21-35)
// ============================================

// 21. Check whether a number is prime.
// 22. Print the Fibonacci series.
// 23. Find the factorial of a number.
// 24. Check whether a number is a palindrome.
// 25. Check whether a number is an Armstrong number.
// 26. Reverse an integer without converting it to a string.
// 27. Find the sum of digits of a number.
// 28. Find the largest of 
// 29. Swap two numbers without using a third variable.
// 30. Find the GCD of two numbers.
// 31. Find the LCM of two numbers.
// 32. Check whether a number is perfect.
// 33. Print all prime numbers between 1 and 100.
// 34. Calculate the power of a number without using Math.Pow().
// 35. Convert a decimal number to binary.

// ============================================
// 3. ARRAY PROGRAMS (36-55)
// ============================================

// 36. Find the largest and smallest elements in an array.
// 37. Find the second-largest element in an array.
// 38. Find duplicate elements in an array.
// 39. Remove duplicates from an array.
// 40. Find the missing number in an array containing numbers from 1 to N.
// 41. Find pairs of elements whose sum equals a target.
// 42. Sort an array without using Array.Sort().
// 43. Reverse an array without using Array.Reverse().
// 44. Merge two sorted arrays.
// 45. Find common elements between two arrays.
// 46. Find the union of two arrays.
// 47. Find the intersection of two arrays.
// 48. Move all zeros to the end of an array.
// 49. Rotate an array by K positions.
// 50. Find the maximum sum of a contiguous subarray.
// 51. Find the frequency of each element in an array.
// 52. Separate even and odd numbers in an array.
// 53. Find the third-largest element in an array.
// 54. Implement binary search.
// 55. Implement linear search.

// ============================================
// 4. LINQ PROGRAMS (56-70)
// ============================================

// 56. Find duplicate numbers using LINQ.
// 57. Find the second-highest salary from an employee list.
// 58. Group employees by department using GroupBy().
// 59. Find the highest-paid employee in each department.
// 60. Find employees whose salary is greater than 50,000.
// 61. Sort employees by salary in descending order.
// 62. Perform an inner join between employee and department collections.
// 63. Perform a left outer join using LINQ.
// 64. Find the top three highest-paid employees.
// 65. Count employees in each department.
// 66. Find distinct elements from a list.
// 67. Convert a list into a dictionary using LINQ.
// 68. Find the first non-repeating character using LINQ.
// 69. Demonstrate Select() versus SelectMany().
// 70. Demonstrate deferred execution versus immediate execution in LINQ.

// ============================================
// 5. COLLECTIONS AND DICTIONARY PROGRAMS (71-80)
// ============================================

// 71. Count word frequencies using Dictionary<string, int>.
// 72. Find duplicate values in a List<int>.
// 73. Remove duplicates using HashSet<T>.
// 74. Sort a dictionary by its values.
// 75. Find the first unique element using a dictionary.
// 76. Merge two dictionaries while handling duplicate keys.
// 77. Implement a stack using an array.
// 78. Implement a queue using an array.
// 79. Check whether parentheses are balanced using Stack<char>.
// 80. Implement an LRU cache using Dictionary and LinkedList.

// ============================================
// 6. OBJECT-ORIENTED PROGRAMMING (81-90)
// ============================================

// 81. Implement a singleton class in C#.
// 82. Demonstrate method overloading and overriding.
// 83. Implement abstraction using an abstract class.
// 84. Implement multiple interfaces in a class.
// 85. Demonstrate constructor chaining.
// 86. Implement dependency injection using interfaces.
// 87. Implement a factory pattern.
// 88. Demonstrate encapsulation using properties.
// 89. Create a custom exception class.
// 90. Implement a generic repository using generics.

// ============================================
// 7. ADVANCED C# AND REAL-WORLD PROGRAMS (91-100)
// ============================================

// 91. Write an asynchronous method using async and await.
// 92. Execute multiple asynchronous operations using Task.WhenAll().
// 93. Implement thread-safe increment using Interlocked.
// 94. Implement a producer-consumer pattern using Channel<T>.
// 95. Read and write JSON using System.Text.Json.
// 96. Implement pagination using LINQ Skip() and Take().
// 97. Implement retry logic for transient failures.
// 98. Create a simple CRUD Web API using ASP.NET Core.
// 99. Implement custom middleware in ASP.NET Core.
// 100. Implement an in-memory caching mechanism using IMemoryCache.

// ============================================
// END OF 100 C# INTERVIEW MACHINE TEST QUESTIONS
// ============================================

//100 start 
var a = new[] { 4, 2, 7, 2, 0, 9, 0, 4 };
var employees = new List<Employee> {
            new(1,"Asha","IT",75000,1), new(2,"Ravi","HR",55000,2),
            new(3,"Neha","IT",95000,1), new(4,"Amit","HR",55000,2),
            new(5,"Sara","Sales",45000,3) };
var departments = new List<Department> { new(1, "IT"), new(2, "HR"), new(3, "Sales") };
// 1-20: strings
Show(1, InterviewPrograms.P01_Reverse("Hello"));
Show(2, InterviewPrograms.P02_Palindrome("madam"));
Show(3, InterviewPrograms.P03_DuplicateCharacters("programming"));
Show(4, InterviewPrograms.P04_CharacterCounts("banana"));
Show(5, InterviewPrograms.P05_FirstNonRepeating("swiss"));
Show(6, InterviewPrograms.P06_RemoveDuplicateCharacters("banana"));
Show(7, InterviewPrograms.P07_ReverseEachWord("hello world"));
Show(8, InterviewPrograms.P08_ReverseWordOrder("hello world again"));
Show(9, InterviewPrograms.P09_Anagrams("listen", "silent"));
Show(10, InterviewPrograms.P10_VowelsConsonants("Interview"));
Show(11, InterviewPrograms.P11_LongestWord("I enjoy programming"));
Show(12, InterviewPrograms.P12_ShortestWord("We love CSharp"));
Show(13, InterviewPrograms.P13_WordCount("one two three"));
Show(14, InterviewPrograms.P14_MostFrequentCharacter("banana"));
Show(15, InterviewPrograms.P15_LongestUniqueSubstring("abcabcbb"));
Show(16, InterviewPrograms.P16_IsRotation("abcd", "cdab"));
Show(17, InterviewPrograms.P17_RemoveSpecialCharacters("C# is great!"));
Show(18, InterviewPrograms.P18_TitleCase("hello world"));
Show(19, InterviewPrograms.P19_Compress("aaabbc"));
Show(20, InterviewPrograms.P20_AllSubstrings("abc"));
// 21-35: numbers
Show(21, InterviewPrograms.P21_IsPrime(17));
Show(22, InterviewPrograms.P22_Fibonacci(10));
Show(23, InterviewPrograms.P23_Factorial(5));
Show(24, InterviewPrograms.P24_NumberPalindrome(121));
Show(25, InterviewPrograms.P25_Armstrong(153));
Show(26, InterviewPrograms.P26_ReverseInteger(1234));
Show(27, InterviewPrograms.P27_SumDigits(1234));
Show(28, InterviewPrograms.P28_LargestOfThree(10, 25, 18));
Show(29, InterviewPrograms.P29_Swap(10, 20));
Show(30, InterviewPrograms.P30_Gcd(24, 36));
Show(31, InterviewPrograms.P31_Lcm(12, 18));
Show(32, InterviewPrograms.P32_PerfectNumber(28));
Show(33, InterviewPrograms.P33_PrimesTo100());
Show(34, InterviewPrograms.P34_Power(2, 10));
Show(35, InterviewPrograms.P35_DecimalToBinary(13));
// 36-55: arrays
Show(36, InterviewPrograms.P36_MinMax(a));
Show(37, InterviewPrograms.P37_SecondLargest(a));
Show(38, InterviewPrograms.P38_ArrayDuplicates(a));
Show(39, InterviewPrograms.P39_ArrayDistinct(a));
Show(40, InterviewPrograms.P40_MissingOne(new[] { 1, 2, 4, 5 }, 5));
Show(41, InterviewPrograms.P41_TwoSumPairs(new[] { 2, 7, 11, 15, 4, 5 }, 9));
Show(42, InterviewPrograms.P42_BubbleSort(a));
Show(43, InterviewPrograms.P43_ReverseArray(a));
Show(44, InterviewPrograms.P44_MergeSorted(new[] { 1, 3, 5 }, new[] { 2, 4, 6 }));
Show(45, InterviewPrograms.P45_Common(new[] { 1, 2, 3 }, new[] { 2, 3, 4 }));
Show(46, InterviewPrograms.P46_Union(new[] { 1, 2, 3 }, new[] { 2, 3, 4 }));
Show(47, InterviewPrograms.P47_Intersection(new[] { 1, 2, 3 }, new[] { 2, 3, 4 }));
Show(48, InterviewPrograms.P48_MoveZeros(a));
Show(49, InterviewPrograms.P49_RotateRight(a, 2));
Show(50, InterviewPrograms.P50_MaxSubarraySum(new[] { -2, 1, -3, 4, -1, 2, 1, -5, 4 }));
Show(51, InterviewPrograms.P51_Frequencies(a));
Show(52, InterviewPrograms.P52_SeparateEvenOdd(a));
Show(53, InterviewPrograms.P53_ThirdLargest(a));
Show(54, InterviewPrograms.P54_BinarySearch(new[] { 1, 3, 5, 7, 9 }, 7));
Show(55, InterviewPrograms.P55_LinearSearch(a, 9));
// 56-70: LINQ
Show(56, InterviewPrograms.P56_LinqDuplicates(a));
Show(57, InterviewPrograms.P57_SecondHighestSalary(employees));
Show(58, InterviewPrograms.P58_GroupByDepartment(employees));
Show(59, InterviewPrograms.P59_HighestPaidByDepartment(employees));
Show(60, InterviewPrograms.P60_SalaryAbove50000(employees));
Show(61, InterviewPrograms.P61_SortBySalaryDescending(employees));
Show(62, InterviewPrograms.P62_InnerJoin(employees, departments));
Show(63, InterviewPrograms.P63_LeftJoin(employees, departments));
Show(64, InterviewPrograms.P64_TopThreePaid(employees));
Show(65, InterviewPrograms.P65_EmployeeCounts(employees));
Show(66, InterviewPrograms.P66_LinqDistinct(a));
Show(67, InterviewPrograms.P67_ToDictionary(employees));
Show(68, InterviewPrograms.P68_LinqFirstUnique("swiss"));
Show(69, InterviewPrograms.P69_SelectVsSelectMany(new[] { new[] { 1, 2 }, new[] { 3, 4 } }));
Show(70, InterviewPrograms.P70_DeferredVsImmediate());
// 71-80: collections
Show(71, InterviewPrograms.P71_WordFrequencies("hello world hello"));
Show(72, InterviewPrograms.P72_ListDuplicates(a.ToList()));
Show(73, InterviewPrograms.P73_HashSetDistinct(a));
Show(74, InterviewPrograms.P74_SortDictionaryByValue(new Dictionary<string, int> { { "A", 3 }, { "B", 1 }, { "C", 2 } }));
Show(75, InterviewPrograms.P75_FirstUniqueNumber(new[] { 2, 2, 3, 4, 4 }));
Show(76, InterviewPrograms.P76_MergeDictionaries(new() { { "A", 1 }, { "B", 2 } }, new() { { "B", 3 }, { "C", 4 } }));
var stack = new InterviewPrograms.P77_ArrayStack<int>(); stack.Push(10); stack.Push(20); Show(77, new { Popped = stack.Pop(), stack.Count });
var queue = new InterviewPrograms.P78_ArrayQueue<int>(); queue.Enqueue(10); queue.Enqueue(20); Show(78, new { Dequeued = queue.Dequeue(), queue.Count });
Show(79, InterviewPrograms.P79_BalancedBrackets("{[()]}"));
var lru = new InterviewPrograms.P80_LruCache<int, string>(2); lru.Put(1, "one"); lru.Put(2, "two"); lru.TryGet(1, out _); lru.Put(3, "three"); Show(80, new { Has1 = lru.TryGet(1, out _), Has2 = lru.TryGet(2, out _), Has3 = lru.TryGet(3, out _) });
// 81-90: OOP
Show(81, ReferenceEquals(InterviewPrograms.P81_Singleton.Instance, InterviewPrograms.P81_Singleton.Instance));
var derived = new InterviewPrograms.P82_Derived(); Show(82, new { Override = derived.Describe(), OverloadInt = derived.Format(10), OverloadString = derived.Format("ten") });
Show(83, new InterviewPrograms.P83_Circle(3).Area());
var doc = new InterviewPrograms.P84_Document(); doc.Save(); Show(84, doc.Print());
var person = new InterviewPrograms.P85_ConstructorChain("Rohit", 30); Show(85, new { person.Name, person.Age });
Show(86, new InterviewPrograms.P86_Controller(new InterviewPrograms.P86_Greeter()).Get("Rohit"));
Show(87, InterviewPrograms.P87_Factory("email").Send("Hello"));
var account = new InterviewPrograms.P88_BankAccount(); account.Deposit(500); account.Withdraw(100); Show(88, account.Balance);
try { throw new InterviewPrograms.P89_BusinessException("Sample business error"); } catch (InterviewPrograms.P89_BusinessException ex) { Show(89, ex.Message); }
var repo = new InterviewPrograms.P90_InMemoryRepository<Employee>(); repo.Add(employees[0]); Show(90, repo.GetAll());
// 91-100: advanced
Show(91, await InterviewPrograms.P91_AsyncMethod());
Show(92, await InterviewPrograms.P92_WhenAll(new[] { 1, 2, 3 }));
Show(93, InterviewPrograms.P93_ThreadSafeIncrement(4, 1000));
Show(94, await InterviewPrograms.P94_ProducerConsumer(new[] { 1, 2, 3 }));
Show(95, InterviewPrograms.P95_JsonRoundTrip(employees[0]));
Show(96, InterviewPrograms.P96_Paginate(employees, 2, 2));
Show(97, await InterviewPrograms.P97_Retry(() => Task.FromResult("Success")));
// P98 builds the API but does not start a web server. To serve it, call api.Run() in a separate Web project.
//var api = InterviewPrograms.P98_CreateCrudApi(args); Show(98, "CRUD endpoints registered: /items and /items/{id}"); await api.DisposeAsync();
// P99 registers middleware; use it on a running ASP.NET Core application before app.Run().
Show(99, "Call InterviewPrograms.P99_CustomMiddleware(app) before app.Run()");
using var cache = new MemoryCache(new MemoryCacheOptions());
Show(100, InterviewPrograms.P100_Cached(cache, "answer", () => 42, TimeSpan.FromMinutes(5)));


//100 end
static void Show(int number, object? result)
{
    Console.WriteLine(
        $"{number:000}: {System.Text.Json.JsonSerializer.Serialize(result)}"
   );
}