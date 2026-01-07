using System;
using System.Collections.Generic;
using System.IO;

namespace Day4EmployeeTask
{
    class Program
    {
        static void Main(string[] args)
        {
            // Define file paths
            string inputPath = "Employees.txt";
            string outputPath = "result.txt";

            // Step 0: Create the initial file for testing (if it doesn't exist)
            CreateSampleFile(inputPath);

            try
            {
                // Step 1: Read all lines from Employees.txt
                if (File.Exists(inputPath))
                {
                    string[] lines = File.ReadAllLines(inputPath);
                    List<string> processedResults = new List<string>();

                    Console.WriteLine($"{"Name",-10} | {"Salary",-8} | {"Department"}");
                    Console.WriteLine(new string('-', 35));

                    foreach (string line in lines)
                    {
                        // Step 2: Extract data using Split
                        // Note: We use '\\' because '\' is an escape character in C#
                        string[] parts = line.Split('\\');

                        if (parts.Length == 3)
                        {
                            string name = parts[0];
                            string salary = parts[1];
                            string department = parts[2];

                            // Step 3: Display in a clear way on Console
                            Console.WriteLine($"{name,-10} | {salary,-8} | {department}");

                            // Step 4: Prepare the formatted string for the new file
                            string formattedLine = $"{name} works in {department} and earns {salary}";
                            processedResults.Add(formattedLine);
                        }
                    }

                    // Step 5: Write the processed data to "result.txt"
                    File.WriteAllLines(outputPath, processedResults);

                    Console.WriteLine("\nDone! 'result.txt' has been created successfully.");
                }
                else
                {
                    Console.WriteLine("Error: Employees.txt not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            // Keep console open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void CreateSampleFile(string path)
        {
            string content = "Adnan\\850\\IT\nSara\\920\\HR\nOmar\\780\\Finance\nLina\\950\\Marketing\nYousef\\1100\\Sales\nHuda\\880\\Support\nKhaled\\1020\\Development\nRami\\970\\IT\nAya\\890\\Design\nNoor\\930\\Accounting";
            File.WriteAllText(path, content);
        }
    }
}