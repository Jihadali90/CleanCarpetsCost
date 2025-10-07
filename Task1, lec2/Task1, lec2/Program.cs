int smallCarpetCost = 25;
int largeCarpetCost = 35;
double taxCost = 6 / 100;


Console.WriteLine("how many small carpets do you want to wash?");
string inputs1 = Console.ReadLine();
int input1= Convert.ToInt32(inputs1);

Console.WriteLine("how many large carpets do you want to wash?");
string inputs2 = Console.ReadLine();
int input2 = Convert.ToInt32(inputs2);

int costPersmallcarp = input1 * smallCarpetCost;
int costPerlargecarp = input2 * largeCarpetCost;

int Cost = costPersmallcarp + costPerlargecarp;

double totalTaxcost = Cost * taxCost;
double FinalCost = totalTaxcost + Cost;

Console.WriteLine("the total cost after tax cost will be  " + FinalCost.ToString("c") + " , this offer is valid for 30 days");



//int smallCarp = 0;
//int largeCarp = 0;
//Console.WriteLine("how many small carpets do you want to wash?, how many large");
//string[] inputs = Console.ReadLine().Split(",");
//smallCarp= Convert.ToInt32(inputs[0]);
//largeCarp= Convert.ToInt32(inputs[1]);
//Console.WriteLine("firt one" + smallCarp + "second" + largeCarp);

