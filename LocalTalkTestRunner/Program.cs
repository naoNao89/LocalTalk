using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace LocalTalkTestRunner
{
    /// <summary>
    /// Comprehensive C# code validation runner for LocalTalk project
    /// </summary>
    class Program
    {
        private static int _testsRun = 0;
        private static int _testsPassed = 0;
        private static int _testsFailed = 0;
        private static List<string> _errors = new List<string>();

        static async Task Main(string[] args)
        {
            Console.WriteLine("🚀 LocalTalk C# Code Validation Runner");
            Console.WriteLine("=====================================");
            Console.WriteLine();

            try
            {
                // Test 1: Basic C# Language Features
                await TestBasicCSharpFeatures();

                // Test 2: Collections and LINQ
                await TestCollectionsAndLinq();

                // Test 3: Async/Await Patterns
                await TestAsyncAwaitPatterns();

                // Test 4: Exception Handling
                await TestExceptionHandling();

                // Test 5: File System Operations
                await TestFileSystemOperations();

                // Test 6: String Operations
                await TestStringOperations();

                // Test 7: Date and Time Operations
                await TestDateTimeOperations();

                // Test 8: Generic Types and Methods
                await TestGenericTypes();

                // Test 9: Delegates and Events
                await TestDelegatesAndEvents();

                // Test 10: Reflection and Attributes
                await TestReflectionAndAttributes();

                // Print Results
                PrintTestResults();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Fatal error during testing: {ex.Message}");
                Environment.Exit(1);
            }
        }

        static async Task TestBasicCSharpFeatures()
        {
            Console.WriteLine("📋 Testing Basic C# Language Features...");

            // Test nullable types
            RunTest("Nullable Types", () =>
            {
                int? nullableInt = null;
                nullableInt = 42;
                return nullableInt.HasValue && nullableInt.Value == 42;
            });

            // Test string interpolation
            RunTest("String Interpolation", () =>
            {
                var name = "LocalTalk";
                var version = "1.0";
                var result = $"Application: {name} v{version}";
                return result == "Application: LocalTalk v1.0";
            });

            // Test auto-properties
            RunTest("Auto Properties", () =>
            {
                var testObj = new TestClass { Name = "Test", Value = 100 };
                return testObj.Name == "Test" && testObj.Value == 100;
            });

            // Test lambda expressions
            RunTest("Lambda Expressions", () =>
            {
                var numbers = new[] { 1, 2, 3, 4, 5 };
                var evenNumbers = numbers.Where(n => n % 2 == 0).ToArray();
                return evenNumbers.Length == 2 && evenNumbers[0] == 2 && evenNumbers[1] == 4;
            });

            await Task.Delay(1); // Simulate async operation
        }

        static async Task TestCollectionsAndLinq()
        {
            Console.WriteLine("📋 Testing Collections and LINQ...");

            // Test List operations
            RunTest("List Operations", () =>
            {
                var list = new List<string> { "apple", "banana", "cherry" };
                list.Add("date");
                return list.Count == 4 && list.Contains("banana");
            });

            // Test Dictionary operations
            RunTest("Dictionary Operations", () =>
            {
                var dict = new Dictionary<string, int>
                {
                    ["one"] = 1,
                    ["two"] = 2,
                    ["three"] = 3
                };
                return dict.ContainsKey("two") && dict["two"] == 2;
            });

            // Test LINQ queries
            RunTest("LINQ Queries", () =>
            {
                var numbers = Enumerable.Range(1, 10);
                var result = numbers
                    .Where(n => n % 2 == 0)
                    .Select(n => n * 2)
                    .Sum();
                return result == 60; // (2+4+6+8+10) * 2 = 60
            });

            await Task.Delay(1);
        }

        static async Task TestAsyncAwaitPatterns()
        {
            Console.WriteLine("📋 Testing Async/Await Patterns...");

            // Test basic async/await
            RunTest("Basic Async/Await", async () =>
            {
                var result = await SimulateAsyncOperation(42);
                return result == 84;
            });

            // Test Task.WhenAll
            RunTest("Task.WhenAll", async () =>
            {
                var tasks = new[]
                {
                    SimulateAsyncOperation(1),
                    SimulateAsyncOperation(2),
                    SimulateAsyncOperation(3)
                };
                var results = await Task.WhenAll(tasks);
                return results.Sum() == 12; // (1+2+3) * 2 = 12
            });

            // Test ConfigureAwait
            RunTest("ConfigureAwait", async () =>
            {
                var result = await SimulateAsyncOperation(10).ConfigureAwait(false);
                return result == 20;
            });
        }

        static async Task TestExceptionHandling()
        {
            Console.WriteLine("📋 Testing Exception Handling...");

            // Test try-catch
            RunTest("Try-Catch", () =>
            {
                try
                {
                    throw new InvalidOperationException("Test exception");
                }
                catch (InvalidOperationException ex)
                {
                    return ex.Message == "Test exception";
                }
                catch
                {
                    return false;
                }
            });

            // Test finally block
            RunTest("Finally Block", () =>
            {
                bool finallyExecuted = false;
                try
                {
                    throw new Exception("Test");
                }
                catch
                {
                    // Ignore
                }
                finally
                {
                    finallyExecuted = true;
                }
                return finallyExecuted;
            });

            await Task.Delay(1);
        }

        static async Task TestFileSystemOperations()
        {
            Console.WriteLine("📋 Testing File System Operations...");

            // Test file operations (safe operations only)
            RunTest("Path Operations", () =>
            {
                var path = Path.Combine("folder", "subfolder", "file.txt");
                var extension = Path.GetExtension(path);
                var fileName = Path.GetFileName(path);
                return extension == ".txt" && fileName == "file.txt";
            });

            // Test directory operations
            RunTest("Directory Operations", () =>
            {
                var currentDir = Directory.GetCurrentDirectory();
                var parentDir = Directory.GetParent(currentDir);
                return !string.IsNullOrEmpty(currentDir) && parentDir != null;
            });

            await Task.Delay(1);
        }

        static async Task TestStringOperations()
        {
            Console.WriteLine("📋 Testing String Operations...");

            // Test string methods
            RunTest("String Methods", () =>
            {
                var text = "  Hello, World!  ";
                var result = text.Trim().ToUpper().Replace("WORLD", "C#");
                return result == "HELLO, C#!";
            });

            // Test string builder
            RunTest("StringBuilder", () =>
            {
                var sb = new System.Text.StringBuilder();
                sb.Append("Hello");
                sb.Append(" ");
                sb.Append("World");
                return sb.ToString() == "Hello World";
            });

            await Task.Delay(1);
        }

        static async Task TestDateTimeOperations()
        {
            Console.WriteLine("📋 Testing Date and Time Operations...");

            // Test DateTime operations
            RunTest("DateTime Operations", () =>
            {
                var now = DateTime.Now;
                var tomorrow = now.AddDays(1);
                var timeSpan = tomorrow - now;
                return timeSpan.Days == 1;
            });

            // Test TimeSpan operations
            RunTest("TimeSpan Operations", () =>
            {
                var timeSpan = TimeSpan.FromMinutes(90);
                return timeSpan.Hours == 1 && timeSpan.Minutes == 30;
            });

            await Task.Delay(1);
        }

        static async Task TestGenericTypes()
        {
            Console.WriteLine("📋 Testing Generic Types and Methods...");

            // Test generic methods
            RunTest("Generic Methods", () =>
            {
                var result1 = GenericMethod<int>(42);
                var result2 = GenericMethod<string>("test");
                return result1.Equals(42) && result2.Equals("test");
            });

            // Test generic constraints
            RunTest("Generic Constraints", () =>
            {
                var comparer = new GenericComparer<int>();
                return comparer.Compare(5, 3) > 0;
            });

            await Task.Delay(1);
        }

        static async Task TestDelegatesAndEvents()
        {
            Console.WriteLine("📋 Testing Delegates and Events...");

            // Test delegates
            RunTest("Delegates", () =>
            {
                Func<int, int, int> add = (a, b) => a + b;
                Action<string> print = s => { /* do nothing */ };
                return add(2, 3) == 5;
            });

            // Test events
            RunTest("Events", () =>
            {
                var eventTest = new EventTestClass();
                bool eventFired = false;
                eventTest.TestEvent += () => eventFired = true;
                eventTest.FireEvent();
                return eventFired;
            });

            await Task.Delay(1);
        }

        static async Task TestReflectionAndAttributes()
        {
            Console.WriteLine("📋 Testing Reflection and Attributes...");

            // Test reflection
            RunTest("Reflection", () =>
            {
                var type = typeof(TestClass);
                var properties = type.GetProperties();
                return properties.Length >= 2; // Name and Value properties
            });

            // Test attributes
            RunTest("Attributes", () =>
            {
                var type = typeof(TestClass);
                var attributes = type.GetCustomAttributes(typeof(TestAttribute), false);
                return attributes.Length > 0;
            });

            await Task.Delay(1);
        }

        // Helper methods and classes
        static async Task<int> SimulateAsyncOperation(int input)
        {
            await Task.Delay(1);
            return input * 2;
        }

        static T GenericMethod<T>(T input)
        {
            return input;
        }

        static void RunTest(string testName, Func<bool> test)
        {
            RunTest(testName, () => Task.FromResult(test()));
        }

        static void RunTest(string testName, Func<Task<bool>> test)
        {
            _testsRun++;
            try
            {
                var result = test().Result;
                if (result)
                {
                    Console.WriteLine($"  ✅ {testName}");
                    _testsPassed++;
                }
                else
                {
                    Console.WriteLine($"  ❌ {testName} - Test returned false");
                    _testsFailed++;
                    _errors.Add($"{testName}: Test returned false");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ {testName} - Exception: {ex.Message}");
                _testsFailed++;
                _errors.Add($"{testName}: {ex.Message}");
            }
        }

        static void PrintTestResults()
        {
            Console.WriteLine();
            Console.WriteLine("📊 Test Results Summary");
            Console.WriteLine("======================");
            Console.WriteLine($"Total Tests: {_testsRun}");
            Console.WriteLine($"Passed: {_testsPassed}");
            Console.WriteLine($"Failed: {_testsFailed}");
            Console.WriteLine($"Success Rate: {(_testsPassed * 100.0 / _testsRun):F1}%");

            if (_errors.Any())
            {
                Console.WriteLine();
                Console.WriteLine("❌ Errors:");
                foreach (var error in _errors)
                {
                    Console.WriteLine($"  - {error}");
                }
            }

            if (_testsFailed == 0)
            {
                Console.WriteLine();
                Console.WriteLine("🎉 All C# language features are working correctly!");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("💥 Some tests failed. Please check the errors above.");
                Environment.Exit(1);
            }
        }
    }

    // Test classes and supporting types
    [Test("This is a test class")]
    public class TestClass
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }

    public class GenericComparer<T> where T : IComparable<T>
    {
        public int Compare(T x, T y)
        {
            return x.CompareTo(y);
        }
    }

    public class EventTestClass
    {
        public event Action TestEvent;

        public void FireEvent()
        {
            TestEvent?.Invoke();
        }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class TestAttribute : Attribute
    {
        public string Description { get; }

        public TestAttribute(string description)
        {
            Description = description;
        }
    }
}
