namespace ConsoleApp1
{
    public class Calculator
    {
        private int _num1, _num2;
        private int _option;

        public Calculator(int num1, int num2, int option)
        {
            _num1 = num1;
            _num2 = num2;
            _option = option;

            if (option == 1)
            {
               int result = num1 + num2;
               System.Console.WriteLine("Addition result of " + num1 + " and " + num2 + " is " + result);
            }
            else if (option == 2)
            {
               int result = num1 - num2;
               System.Console.WriteLine("Subtraction result of " + num1 + " and " + num2 + " is " + result);
            }
            else if (option == 3)
            {
               int result = num1 * num2;
               System.Console.WriteLine("Multiplication result of " + num1 + " and " + num2 + " is " + result);
            }
            else if (option == 4)
            {
                if (num2 == 0)
                {
                    System.Console.WriteLine("Cannot divide by zero");
                }
                else
                {
                    int result = num1 / num2;
                    System.Console.WriteLine("Division result of " + num1 + " and " + num2 + " is " + result);
                }
            }
        }
    }
}
