//CSharp Basics

//this is a single line comment

/*this is a 
 multi line comment*/

//basic essential script:
using System;

namespace HelloWorld
{
  class Program
  {
    static void Main(string[] args)
    {
      //put your script here   
    }
  }
}

//print text in the console:
Console.WriteLine("yourtexthere"); 

//perform mathematical calculations:
Console.WriteLine(3 + 3);

//print text BUT it does not make a new line after
Console.Write("Hello World! ");

//VARIABLES:
//variable syntax: type variableName = value;

string name = "John";  //string variable
int myNum = 15; //variable that stores a number

//you can also create a variable and assign the value later:
int myNum;
myNum = 15;

//whenever a new value is written, itll overwrite the old value

//more variable types:
double myDoubleNum = 5.99D; //double number??
char myLetter = 'D'; //store a single character
bool myBool = true; //true or false variable

//print the value of a variable
Console.WriteLine(variablename); //you must declare the variable and assign it a value first

//you can also add two variables into one
string firstName = "John "; //variable 1
string lastName = "Doe"; //variable 2
string fullName = firstName + lastName; //new variable with the first 2 added together
Console.WriteLine(fullName); //print the 3rd variable

//if you do this with int variables, it'll add the values together
int x = 5; //number 1
int y = 6; //number 2
Console.WriteLine(x + y); // Print the value of the two variables added together

//USER INPUT
//an example:

Console.WriteLine("Enter username:"); //tells you to enter your username

// Create a string variable and get user input from the keyboard and store it in the variable
string userName = Console.ReadLine();

// Print the value of the variable (userName), which will display the input value
Console.WriteLine("Username is: " + userName);

//get user input using a int variable

Console.WriteLine("Enter your age:"); //ask for number
int age = Convert.ToInt32(Console.ReadLine()); //get the user's input
Console.WriteLine("Your age is: " + age); // print the user's input

//IF / ELSE  STATEMENTS

//syntax:
if (condition) 
{
  // block of code to be executed if the condition is True
}


//an example:
if (20 > 18) 
{
  Console.WriteLine("20 is greater than 18");
}

//it can also be used with variables
int x = 20;
int y = 18;

if (x > y) 
{
  Console.WriteLine("x is greater than y");
}

//IF ELSE:

//syntax:
if (condition)
{
  // block of code to be executed if the condition is True
} 
else 
{
  // block of code to be executed if the condition is False
}

//an example:
int time = 20;

if (time < 18) 
{
  Console.WriteLine("Good day.");
} 
else 
{
  Console.WriteLine("Good evening.");
}
// Outputs "Good evening."

//ELSE IF statements

//syntax:
if (condition1)
{
  // block of code to be executed if condition1 is True
} 
else if (condition2) 
{
  // block of code to be executed if the condition1 is false and condition2 is True
} 
else
{
  // block of code to be executed if the condition1 is false and condition2 is False
}

//WHILE LOOP

//these are used to run a certain script as long as certain conditions are true.

//syntax
while (condition) 
{
  // code block to be executed
}

//example:
int i = 0;
while (i < 5) 
{
  Console.WriteLine(i);
  i++;
}
//as long as the value of i is 5, the loop will run endlessly.

//Do/While Loop:
//The do/while loop is a variant of the while loop. This loop will execute the code block once, before checking if the condition is true, then it will repeat the loop as long as the condition is true.

//syntax:
do 
{
  // code block to be executed
}
while (condition);

//example:
int i = 0;
do 
{
  Console.WriteLine(i);
  i++;
}
while (i < 5);







//Information pulled from w3schools.com (url: https://www.w3schools.com/cs/index.php)