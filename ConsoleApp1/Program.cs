public class Produkt
{
    public string Name;
    public string Category;
    public int Prise;
    public int Amount;

    public Produkt(string name, string category, int prise, int amount)
    {
        Name = name;
        Category = category;
        Prise = prise;
        Amount = amount;
    }

    public int CalculatePrise(int prise, int amount)
    {
        int total = prise * amount;
        return total;
    }

    public void ShowTotalInfo(int prise, string name, string category, int amount)
    {

        Console.WriteLine($"Name: {name}, Category: {category}, Prise: {prise}, Amount: {amount} - Total prise: {CalculatePrise(prise, amount)}");

    }
}

class Program()
{
    static void Main()
    {
        Produkt[] produkts = new Produkt[] {new Produkt( name: "Laptop Lenovo Ideapad", category: "Electronics", prise: 650, amount: 10),
                                            new Produkt( name: "Wireless mouse Logitech", category: "Computer accessories", prise: 25, amount: 35),
                                            new Produkt( name: "Samsung SSD 1TB", category: "Computer configuration", prise: 90, amount: 20),
                                            new Produkt( name: "HP Laser Printer", category: "Office equipment", prise: 160, amount: 8),
                                            new Produkt( name: "USB-C Cable", category: "accessories", prise: 10, amount: 50)};

        foreach (var product in produkts)
        {
            product.ShowTotalInfo(product.Prise, product.Name, product.Category,  product.Amount );
        }
    }
}