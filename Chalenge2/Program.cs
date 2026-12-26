namespace Chalenge2;

 class Animal
 {
    public virtual string AnimalSound()
    {

        return "Animal Sound";
    }

 }

class pig : Animal
{
    public override string AnimalSound()
    {

        return "Big sound  wee wee  ";
    }
}

class Dog : Animal
{
    public override string AnimalSound()
    {
        return " Dog Sound Woo Woo";
    }
}

internal class Program
    {
        static void Main(string[] args)
        {
        Animal myAnimal = new Animal();
        Animal myPig = new pig();
        Animal myDog = new Dog();
        Console.WriteLine(myAnimal.AnimalSound());
        Console.WriteLine(myPig.AnimalSound());
        Console.WriteLine(myDog.AnimalSound());

        }
    }

