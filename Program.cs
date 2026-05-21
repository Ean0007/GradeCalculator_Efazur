using System;

namespace GradeCalculatorProgram
{
    // This class calculates average marks and grade
    class GradeCalculator
    {
        // Function to calculate average marks
        public double CalculateAverage(double maths, double physics, double chemistry, double computerScience)
        {
            double average = (maths + physics + chemistry + computerScience) / 4;
            return average;
        }

        // Function to calculate grade based on average marks
        public char CalculateGrade(double average)
        {
            if (average >= 80)
            {
                return 'A';
            }
            else if (average >= 70 && average < 80)
            {
                return 'B';
            }
            else if (average >= 60 && average < 70)
            {
                return 'C';
            }
            else if (average >= 50 && average < 60)
            {
                return 'D';
            }
            else
            {
                return 'F';
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Declare variables
                double mathsMarks;
                double physicsMarks;
                double chemistryMarks;
                double computerScienceMarks;
                double averageMarks;
                char grade;

                // Create object of GradeCalculator class
                GradeCalculator calculator = new GradeCalculator();

                // Accept marks from user
                Console.Write("Enter Mathematics marks out of 100: ");
                mathsMarks = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Physics marks out of 100: ");
                physicsMarks = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Chemistry marks out of 100: ");
                chemistryMarks = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Computer Science marks out of 100: ");
                computerScienceMarks = Convert.ToDouble(Console.ReadLine());

                // Calculate average and grade using class functions
                averageMarks = calculator.CalculateAverage(mathsMarks, physicsMarks, chemistryMarks, computerScienceMarks);
                grade = calculator.CalculateGrade(averageMarks);

                Console.WriteLine("\nAverage Marks: " + averageMarks);
                Console.WriteLine("Grade: " + grade);

                // Display remarks using switch statement
                switch (grade)
                {
                    case 'A':
                        Console.WriteLine("Excellent! Your grade is A");
                        break;

                    case 'B':
                        Console.WriteLine("Good! Your grade is B");
                        break;

                    case 'C':
                        Console.WriteLine("Satisfactory. Your grade is C");
                        break;

                    case 'D':
                        Console.WriteLine("Pass. Your grade is D");
                        break;

                    case 'F':
                        Console.WriteLine("Fail. Your grade is F");
                        break;

                    default:
                        Console.WriteLine("Invalid grade.");
                        break;
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid input. Please enter numbers only.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}