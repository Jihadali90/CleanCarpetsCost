int X = 10;
int Y = 20;
Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}");

// the output of the equation is 30$ and that is because if this part {x + y : c} 
// i basically told the program to format the output as currency, so it added a currancy symbol.


// the benefit of using this method is making the numbers appear in the right way to the user, easy to use, 
//works with localization,and no need to manually add symbols.

double taxRate = 0.06;
Console.WriteLine($"Tax Rate: {taxRate:P}");
