/*
Add two numeric values
To add two numbers together, you'll use the addition operator, which is the plus symbol +. Yes, the same plus symbol + that you use for string concatenation is also used for addition. The reuse of one symbol for multiple purposes is sometimes called "overloading the operator" and happens frequently in C#.

In this instance, the C# compiler understands what you're attempting to do. The compiler parses your code and sees that the + (the operator) is surrounded by two numeric values (the operands). Given the data types of the variables (both are ints), it figures out that you intended to add those two values.

A C# code editor is available to use directly in the browser: C# Code Editor. This editor provides a lightweight environment for writing, running, and testing C# code without needing to install any software on your local computer.

1. Open the C# Code Editor in a new browser window or tab.

You can position the browser windows side-by-side so that you can refer to these instructions while you work in the C# Code Editor.

2. Enter the following code into the C# Code Editor:
*/

int firstNumber = 12;
int secondNumber = 7;
Console.WriteLine(firstNumber + secondNumber);

//3. Output

// 19

/*
Mix data types to force implicit type conversions
What happens if you try to use the + symbol with both string and int values?

Remove all of the code you wrote previously.

Enter the following code into the C# Code Editor:
*/
string firstName = "Bob";
int widgetsSold = 7;
Console.WriteLine(firstName + " sold " + widgetsSold + " widgets.");

//output
// Bob sold 7 widgets.

/*
Attempt a more advanced case of adding numbers and concatenating strings

1. Modify the code you wrote to match the following code:
*/
string firstName = "Bob";
int widgetsSold = 7;
Console.WriteLine(firstName + " sold " + widgetsSold + 7 + " widgets.");

// 2. Run the code and you'll see the following result in the output console:
// Bob sold 77 widgets. ***************** 7 + 7 is 77 ???????????
//Instead of adding the int variable widgetsSold to the literal int 7, the compiler treats everything as a string and concatenates it all together.

/*
Add parentheses to clarify your intention to the compiler
1. Modify the code you wrote to match the following code:

*/
string firstName = "Bob";
int widgetsSold = 7;
Console.WriteLine(firstName + " sold " + (widgetsSold + 7) + " widgets."); // parenthesis will give your intention to the compiler so 7 + 7 now be 14
// 2. Output
//Bob sold 14 widgets.

/*
Recap
Here's what you've learned so far about mathematical operations in C#:

You can perform mathematical-like addition operations on numbers.
Both string concatenation and addition use the plus + symbol. This is called overloading an operator, and the compiler infers the proper use based on the data types it's operating on.
When it can, the C# compiler will implicitly convert an int into a string if it's obvious that the developer is trying to concatenate the string representation of a number for presentation purposes.
Use parentheses to define an order of operations to explicitly tell the compiler that you want to perform certain operations before other operations.
*/

/*
Exercise - Perform math operations
Completed
100 XP
10 minutes
Now that you understand the basics of addition and more importantly, implicit type conversion between numeric and string data types, let's look at several other common mathematical operations on numeric data.

Perform basic math operations
Write code to perform addition, subtraction, multiplication, and division with integers

1. Select all of the code you wrote previously in the C# Code Editor and press Delete or Backspace to delete it.

2. Enter the following code in the C# Code Editor:
*/
// simple integer arithmetic operation in C#
int sum = 7 + 5;
int difference = 7 - 5;
int product = 7 * 5;
int quotient = 7 / 5;

Console.WriteLine("Sum: " + sum);
Console.WriteLine("Difference: " + difference);
Console.WriteLine("Product: " + product);
Console.WriteLine("Quotient: " + quotient);

// output:
/*
Sum: 12
Difference: 2
Product: 35
Quotient: 1
*/

/*
As you can see:

+ is the addition operator
- is the subtraction operator
* is the multiplication operator
/ is the division operator
However, the resulting quotient of the division example may not be what you may have expected. The values after the decimal are truncated from the quotient since it is defined as an int, and int cannot contain values after the decimal.

Add code to perform division using literal decimal data
To see division working properly, you need to use a data type that supports fractional digits after the decimal point like decimal.

1. Delete the code from the previous steps and enter the following code into the C# Code Editor:
*/

decimal decimalQuotient = 7.0m / 5;
Console.WriteLine($"Decimal quotient: {decimalQuotient}");

//output
//Decimal quotient: 1.4

/*
For this to work, the quotient (left of the assignment operator) must be of type decimal and at least one of numbers being divided must also be of type decimal (both numbers can also be a decimal type).

Here are two additional examples that work equally well:
*/

//decimal decimalQuotientAB = 7 / 5.0m;
//decimal decimalQuotientAB = 7.0m / 5.0m;

//However, the following lines of code won't work (or give inaccurate results):
//int decimalQuotientA = 7 / 5.0m;
//int decimalQuotientB = 7.0m / 5;
//int decimalQuotientC = 7.0m / 5.0m;
//decimal decimalQuotientD = 7 / 5;

/*
Add code to cast results of integer division
What if you are not working with literal values? In other words, what if you need to divide two variables of type int but do not want the result truncated? In that case, you must perform a data type cast from int to decimal. Casting is one type of data conversion that instructs the compiler to temporarily treat a value as if it were a different data type.

To cast int to decimal, you add the cast operator before the value. You use the name of the data type surrounded by parentheses in front of the value to cast it. In this case, you would add (decimal) before the variables first and second.

1. Delete the code from the previous steps and enter the following code into the C# Code Editor:
*/

Console.WriteLine($"Modulus of 200 / 5 : {200 % 5}");// Modulus of 200 / 5 : 0
Console.WriteLine($"Modulus of 7 / 5 : {7 % 5}"); // Modulus of 7 / 5 : 2

// 2. output
// Modulus of 200 / 5 : 0
// Modulus of 7 / 5 : 2


/*
When the modulus is 0, that means the dividend is divisible by the divisor.

Order of operations
As you learned in the previous exercise, you can use the () symbols as the order of operations operators. However, this isn't the only way the order of operations is determined.

In math, PEMDAS is an acronym that helps students remember the order of operations. The order is:

Parentheses (whatever is inside the parenthesis is performed first)
Exponents
Multiplication and Division (from left to right)
Addition and Subtraction (from left to right)
C# follows the same order as PEMDAS except for exponents. While there's no exponent operator in C#, you can use the System.Math.Pow method. The module "Call methods from the .NET Class Library using C#" will feature this method and others.

Write code to exercise C#'s order of operations

1. Delete the code from the previous steps and enter the following code into the C# Code Editor:
*/

int value1 = 3 + 4 * 5; // multiplication or devision will be prioritize without ()
int value2 = (3 + 4) * 5; // here is () so 3 + 4 first and then do multiplication
Console.WriteLine(value1);
Console.WriteLine(value2);

// output
//23
//35

/*
Recap
Here's what you've learned so far about mathematical operations in C#:

Use operators like +, -, *, and / to perform basic mathematical operations.
The division of two int values will result in the truncation of any values after the decimal point. To retain values after the decimal point, you need to cast the divisor or dividend (or both) from int into a floating point number like decimal first, then the quotient must be of the same floating point type as well in order to avoid truncation.
Perform a cast operation to temporarily treat a value as if it were a different data type.
Use the % operator to capture the remainder after division.
The order of operations will follow the rules of the acronym PEMDAS.

*/


/*Exercise - Increment and decrement values
Completed
100 XP
10 minutes
The final basic operations you'll learn about in this module is how to increment and decrement values using special operators that are combinations of symbols.

Increment and decrement
Frequently, you'll need to increment and/or decrement values, especially when you're writing looping logic or code that interacts with a data structure.

The += operator adds and assigns the value on the right of the operator to the value on the left of the operator. So, lines two and three in the following code snippet are the 
same:
int value = 0;     // value is now 0.
value = value + 5; // value is now 5.
value += 5;        // value is now 10.

The ++ operator increments the value of the variable by 1. So, lines two and three in the following code snippet are the same:
*/

/*
int value = 0;     // value is now 0.
value = value + 1; // value is now 1.
value++;           // value is now 2.
*/



/*
These same techniques can be used for subtraction, multiplication, and more. The following exercise steps will highlight a few.

 Note

Operators like +=, -=, *=, ++, and -- are known as compound assignment operators because they compound some operation in addition to assigning the result to the variable. The += operator is specifically termed the addition assignment operator.
*/


/*
Write code to increment and decrement a value

1. Select all of the code you wrote previously in the C# Code Editor and press Delete or Backspace to delete it.

2. Enter the following code in the C# Code Editor:
*/

int value = 1;

value = value + 1;
Console.WriteLine("First increment: " + value);

value += 1;
Console.WriteLine("Second increment: " + value);

value++;
Console.WriteLine("Third increment: " + value);

value = value - 1;
Console.WriteLine("First decrement: " + value); // decrement by 1

value -= 1;
Console.WriteLine("Second decrement: " + value); // decrement by 1 same as above 

value--;
Console.WriteLine("Third decrement: " + value); // decrement by 1 same as above 

/*
Position the increment and decrement operators
Both the increment and decrement operators have an interesting quality — depending on their position, they perform their operation before or after they retrieve their value. In other words, if you use the operator before the value as in ++value, then the increment will happen before the value is retrieved. Likewise, value++ will increment the value after the value has been retrieved.

Use the increment operator before and after the value
1. Delete the code from the previous steps and enter the following code into the C# Code Editor:
*/

int value1 = 1;
value1++;
Console.WriteLine("\nFirst: " + value1);
Console.WriteLine($"Second: {value1++}"); // not inclimented //
Console.WriteLine("Third: " + value1);
Console.WriteLine("Fourth: " + (++value1));

/*
Notice this line of code: Console.WriteLine($"Second: {value++}");
There's two steps to this line:

Retrieve the current value of the variable value and use that in the string interpolation operation.
Increment the value.
*/
//The next line of code confirms that the value was, in fact, incremented.
//Console.WriteLine("Third: " + value);

//In contrast, consider the last line of code:
//Console.WriteLine("Fourth: " + (++value));



/* 🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥
🔥 QUICK SUMMARY: Pre vs Post Increment
value++

➡ Use value first, then increment

Example:

Second: {value++}    → prints 2, then value becomes 3

++value

➡ Increment first, then use value

Example:

Fourth: {++value}    → increments to 4, then prints 4
🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥
*/

/*
Here, the order of operations is switched because the ++ operator is placed before the operand value.

Increment the value.
Retrieve the new incremented value of the variable value and use that in the string operation.
While not strictly necessary, you added parenthesis around the expression (++value) to improve readability. Seeing so many + operators next to each other seems like it could be misunderstood by other developers. Stylistic decisions like this are subjective. However, since you'll write the code once but read it many times, you should prioritize readability.

Recap
Here's what you've learned so far about mathematical operations in C#:

Use compound assignment operators like +=, -=, *=, ++, and -- to perform a mathematical operation like increment or decrement, then assign the result into the original variable.
Increment and decrement operators perform differently depending on whether the operator is before or after the operand.
*/

/*

Complete the challenge to convert Fahrenheit to Celsius
Completed
100 XP
10 minutes
In this challenge, you'll write code that will use a formula to convert a temperature from degrees Fahrenheit to Celsius. You'll print the result in a formatted message to the user.

Challenge: Calculate Celsius given the current temperature in Fahrenheit
Select all of the code you wrote previously in the C# Code Editor and press Delete or Backspace to delete it.

Enter the following code in the C# Code Editor:

C#
Copy
int fahrenheit = 94;
To convert temperatures in degrees Fahrenheit to Celsius, first subtract 32, then multiply by five ninths (5 / 9).

Display the result of the temperature conversion in a formatted message

Combine the variables with literal strings passed into a series of Console.WriteLine() commands to form the complete message.

When you're finished, the message should resemble the following output:

Output
Copy
The temperature is 34.444444444444444444444444447 Celsius.
 Note

Admittedly, it is preferred to not see so many values after the decimal point. Ideally the value would be formatted to a single value after the decimal point: 34.4.

Whether you get stuck and need to peek at the solution or you finish successfully, continue to view a solution to this challenge.
*/

//
int fahrenheit = 94;
decimal celsius = (fahrenheit-32m) * (5m/9m); // expected output was decimal number so I used decimal and used m suffix
Console.WriteLine($"The temperature is {celsius} Celsius."); // used the interpolation


