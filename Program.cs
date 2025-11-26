// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, Hajime!");

//Work with Strings
// https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tutorials/hello-world#code-try-0
string firstFriend = "Adam";
string secondFriend = "Eve ";
Console.WriteLine($"My friends are {firstFriend} and {secondFriend}");

// string concatenation
// in c# compiler tells you at IDE time. you will get notified that you have error here before it runs or compile the program because it's strongly typed language
Console.WriteLine("My friend is " + firstFriend + " and " + secondFriend);


// practice Trim() 
string thirdFriend = "    David   ";
thirdFriend = thirdFriend.Trim();

string fourthFriend = "   Maria  ";
Console.WriteLine($"My friends are {thirdFriend} and {fourthFriend.Trim()}");

// friends is new string
string friends = $"My friends are {firstFriend} and {secondFriend.Trim()}";
Console.WriteLine("********************************");
Console.WriteLine(friends); // Adam and Eve
Console.WriteLine(friends.Replace("Adam", "David")); // Adam, and David // new string replaced the Adam but the same space where Adam was located is the same
// strings in the .NET is a immutable that means you can't change the contents of strings 
Console.WriteLine(friends); // Adam and Eve. this because 

// strings in the .NET is a immutable that means you can't change the contents of strings 
Console.WriteLine("********************************");
// friends2 is also a new string 
string friends2 = $"My friends are {firstFriend} and {secondFriend.Trim()}";
Console.WriteLine(friends2); // Adam and Eve
// added the friends2 into new string
friends2 = friends2.Replace("Adam", "David");
Console.WriteLine(friends2+"\n"); // now it's 




string projectName = "First-Project";
Console.WriteLine($@"\Output\{projectName}\Data");


