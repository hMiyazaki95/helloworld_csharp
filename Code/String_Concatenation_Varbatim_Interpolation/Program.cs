/** 
Format output using unicode escape characters
To complete the mock-up of the command-line tool, you'll add a phrase in Japanese that translates: "To generate Japanese invoices". Then you'll display a verbatim literal string that represents a command the user can enter. You'll also add some escape sequences for formatting.

Add the following code to your application:

*/

/*1. Add the following code to your application:*/
// To generate Japanese invoices:
// Nihon no seikyū-sho o seisei suru ni wa:
Console.Write("\n\n\u65e5\u672c\u306e\u8acb\u6c42\u66f8\u3092\u751f\u6210\u3059\u308b\u306b\u306f\uff1a\n\t"); // escape sequence with end line and tab ( append the tab in the next line)
// User command to run an application
Console.WriteLine(@"c:\invoices\app.exe -j");



/*2. To ensure your code is correct, compare it with the following:*/

Console.WriteLine("Generating invoices for customer \"Contoso Corp\" ... \n");
Console.WriteLine("Invoice: 1021\t\tComplete!"); // two tabs
Console.WriteLine("Invoice: 1022\t\tComplete!"); // two tabs
Console.Write("\nOutput Directory:\t"); //new line first and tab after the colon
Console.Write(@"c:\invoices"); // apply the varbatim 

// To generate Japanese invoices:
// Nihon no seikyū-sho o seisei suru ni wa:
Console.Write("\n\n\u65e5\u672c\u306e\u8acb\u6c42\u66f8\u3092\u751f\u6210\u3059\u308b\u306b\u306f\uff1a\n\t"); // unicode .... \uff1a is a colon \\ new line  and tab
// User command to run an application
Console.WriteLine(@"c:\invoices\app.exe -j");


/*
Recap
Here's what you've learned about formatting literal strings so far:

Use character escape sequences when you need to insert a special character into a literal string, like a tab \t, new line \n, or a double quotation mark \".

Use an escape character for the backslash \\ when you need to use a backslash in all other scenarios.

Use the @ directive to create a verbatim string literal that keeps all whitespace formatting and backslash characters in a string.

Use the \u plus a four-character code to represent Unicode characters (UTF-16) in a string.
Unicode characters may not print correctly depending on the application.

*/

/* Unit 3 - Write your first code using C# */

//Exercise - Combine strings using string concatenation

// exmple of using intermediate variable 
string fName = "Hajime";
string lName = "Miyazaki";
string message = fName + " " + lName + "!";
Console.WriteLine(message);


// instead of doing above, you should do below by avoiding the inter mediate variables
string fName2 = "Hajime";
string lName2 = "Miyazaki";
Console.WriteLine(fName + " " + lName + "!"); // this is better than above having a extra variable (intermediate variable)

/*
Recap
Here's what you've learned about string concatenation so far:

String concatenation allows you to combine smaller literal and variable strings into a single string.
Avoid creating intermediate variables if adding them doesn't increase readability.

*/


/*Exercise - Combine strings using string interpolation
Completed
100 XP
10 minutes
While string concatenation is simple and convenient, string interpolation is growing in popularity in situations where you need to combine many literal strings and variables into a single formatted message.

What is string interpolation?
String interpolation combines multiple values into a single literal string by using a "template" and one or more interpolation expressions. An interpolation expression is indicated by an opening and closing curly brace symbol { }. You can put any C# expression that returns a value inside the braces. The literal string becomes a template when it's prefixed by the $ character.

In other words, instead of writing the following line of code:
*/

string message = greeting + " " + firstName + "!";

//You can write this more concise line of code instead:
string message = $"{greeting} {firstName}!"; // exmple of using interpolation

/* In this simple example, you save a few keystrokes. You can imagine how much more concise string interpolation can be in more complex operations. Moreover, many find the string interpolation syntax cleaner and easier to read.

In the following exercise, you'll rewrite the previous messages using string interpolation.
*/

/* 
Use string interpolation to combine a literal string and a variable value
To interpolate two strings together, you create a literal string and prefix the string with the $ symbol. The literal string should contain at least one set of curly braces {} and inside of those characters you use the name of a variable.

*/
// 1. Select all of the code you wrote previously in the C# Code Editor, and press Delete or Backspace to delete it.
// 2. Enter the following code in the C# Code Editor:

string firstName = "Bob";
string message = $"Hello {firstName}!";
Console.WriteLine(message);

// 3. Output
Update to Windows 11

/* Use string interpolation with multiple variables and literal strings
You can perform several interpolation operations in the same line of code. */

//1. Select all of the code you wrote previously in the C# Code Editor, and press Delete or Backspace to delete it.

// 2. Enter the following code in the C# Code Editor:
int version = 11;
string updateText = "Update to Windows";
string message = $"{updateText} {version}"; // interpolation example
Console.WriteLine(message);

//3. Output
// Update to Windows 11

/* Combine verbatim literals and string interpolation
Suppose you need to use a verbatim literal in your template. You can use both the verbatim literal prefix symbol @ and the string interpolation $ symbol together. */

// 1. Delete the code from the previous steps and type the following code into the C# Code Editor:

// varbatim simplifies the file path in the print statement 
// if I don't use varbatim you have to write $@"C:\\Output\\{projectName}\\Data", you need the double back slash which we should avoid to make code simpler
string projectName = "First-Project";
Console.WriteLine($@"C:\Output\{projectName}\Data"); // interpolation + varbatim 

// 2. Now, run the code and you should see the following result.

C:\Output\First-Project\Data

/*Recap
Here's what you've learned about string interpolation so far:

String interpolation provides an improvement over string concatenation by reducing the number of characters required in some situations.
You can combine string interpolation and verbatim literals by combining the symbols for each and using that as a prefix for the string template.
*/








// Coding Challenge


/**
Complete the challenge
Completed
100 XP
10 minutes
Code challenges will reinforce what you've learned and help you gain some confidence before continuing on.

In this challenge, you'll print instructions to the end user to let them know where your application will output data files. You won't be actually creating any files -- you're only interested in displaying formatted instructions to the console window.

You'll use what you've learned about character escape sequences, verbatim strings, unicode, and string interpolation to provide instructions in both English and Russian.

Challenge: Format and display instructions
Select all of the code you wrote previously in the C# Code Editor, and press Delete or Backspace to delete it.

Begin solving the challenge with the following two lines of code.

C#
Copy
string projectName = "ACME";

string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";
The projectName variable will be used twice in the desired output.

The russianMessage variable contains the message "View Russian output" in Russian. You must use this variable in your code that prints the message.

You may not change these two lines of code, but you can add code above and below each line. You must use these two lines of code to form the desired output.

You may only use either the Console.WriteLine() or the Console.Write() method twice.
In other words, to complete this challenge, you can only create two instructions that actually print output to the console. If you need to print additional new lines or add any formatting, you must use what you've learned in this module to accomplish it.

Use character escape sequences, verbatim strings, unicode, and string interpolation to generate the output.
To complete this challenge, your code must produce the following output.

Output
Copy
View English output:
  c:\Exercise\ACME\data.txt

Посмотреть русский вывод:
  c:\Exercise\ACME\ru-RU\data.txt

Take note of the new lines, the tabs, and how the two mandatory lines of code are used in the output.

Whether you get stuck and need to peek at the solution, or you finish successfully, continue on to view a solution to this challenge.
*/
// explanation what you are asked
/*
You're being asked to prove you understand 4 specific C# skills:
🔸 Escape sequences
🔸 Verbatim strings (@"")
🔸 Unicode (\uXXXX)
🔸 String interpolation ($"")

➡️ Start fresh.
➡️ Don’t mix in any old code.
➡️ Only use the two provided variables:

2. “You may not change these two lines of code.”

Meaning:

❌ You cannot change the Russian text
❌ You cannot rename variables
❌ You cannot remove them or modify them

3. “You may only use Console.WriteLine() or Console.Write() twice.”

This is the tricky part.

It means:

➡️ You cannot do:

Console.WriteLine("A");
Console.WriteLine("B");
Console.WriteLine("C");
Console.WriteLine("D");

That would be 4 print statements, which is not allowed.

You can ONLY write 2 print statements, total.

✅ So you must use:

\n for new lines

\t for tabs

Verbatim strings for backslashes

Interpolation to insert projectName


The final output must look EXACTLY like this:
View English output:
  c:\Exercise\ACME\data.txt

Посмотреть русский вывод:
  c:\Exercise\ACME\ru-RU\data.txt
*/



// my solution
// starting code
// \u041F is Unicode written in the escape sequence
// \uxxxx for 16-bit \uxxxxxxxx for 32-bit
string projectName = "ACME";

string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";

// if you print projectName and russianMessge as a output, you are printing a litteral words
// if you use $ you are using interporation that actually prints out the value of what's stored in the variables.
// interporation form with escape sequence Console.WriteLine($"{}\x{}"); 
Console.WriteLine($"View English output:\n\tc:\\Exercise\\{projectName}\\data.txt\n");

Console.WriteLine($"{russianMessage}:\n\tc:\\Exercise\\{projectName}\\ru-RU\\data.txt");
/*

[*]
System output is hidden. Shows only your program's console output for a cleaner view.
Clears all output from the console
View English output:
	c:\Exercise\ACME\data.txt

Посмотреть русский вывод:
	c:\Exercise\ACME\ru-RU\data.txt

*/

/* solution */

// this is better because the 
// this is the dotnet tutorial made for windows so it includes c:
// expected output
/*
View English output:
  c:\Exercise\ACME\data.txt

Посмотреть русский вывод:
  c:\Exercise\ACME\ru-RU\data.txt
*/

//solution 1
string projectName = "ACME";
string englishPath = $@"c:\Exercise\{projectName}\data.txt"; // combination or varbatim should be used only in the variable declaration because it will be unflexible in the print statement

Console.WriteLine($"View English output:\n\t{englishPath}\n");

string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";
string russianPath = $@"c:\Exercise\{projectName}\ru-RU\data.txt";

Console.WriteLine($"{russianMessage}\n\t{russianPath}\n");

/************

Another solution


*************/


string projectName = "ACME";
string englishPath = $@"c:\Exercise\{projectName}\data.txt";
Console.Write($"View English output:\n\t{englishPath}\n");

string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";
string russianPath = $@"c:\Exercise\{projectName}\ru-RU\data.txt";

Console.Write($"\n{russianMessage}\n\t{russianPath}");


// this is macOS-style version 
string projectName = "ACME";
string englishLocation = $@"/Users/hajime/Exercise/{projectName}/data.txt";
Console.WriteLine($"View English output:\n\t{englishLocation}\n");

string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";
string russianLocation = $@"/Users/hajime/Exercise/{projectName}/ru-RU/data.txt";
Console.WriteLine($"{russianMessage}:\n\t{russianLocation}\n");

https://learn.microsoft.com/api/achievements/share/en-us/hm06-0051/UAAW7C23?sharingId=F03039592C5E6698

/*
Module assessment
Completed
200 XP
3 minutes
Great job! You passed the module assessment.
Module assessment passed

Great job! You passed the module assessment.
Score: 100%


1. Which of the following escape sequences should be used to add double quotes to a literal string in C# code?

'\q'

'\''

'\"'
Correct
2. Which of the following lines of code correctly uses string interpolation assuming that the variable value is a string?

'Console.WriteLine(@"My value: {value}");'

'Console.WriteLine($"My value: {value}");'
Correct

'Console.WriteLine(@"My value: [value]");'
3. Unicode characters were embedded in the C# strings for a console application to present a greeting message in Thai. However, the message is only displayed as question mark characters. What is a possible cause?

A missing \u escape sequence for Unicode characters.

The wrong Unicode characters were used.

The user's console doesn't support Unicode characters.
Correct
4. Which of the following lines of code appends a single \ to the string directory?

'directory = directory + "\";'

'directory = directory + '\';'

'directory = directory + @"\";'
Correct


*/


https://www.freecodecamp.org/learn/foundational-c-sharp-with-microsoft/