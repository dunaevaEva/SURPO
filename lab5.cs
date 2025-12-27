using System;

class Example
{
    public string language;
    public void Print() {
        
        void SayHelloEn()
        {
            Console.WriteLine("Hello");
        }
        void SayHelloFr()
        {
            Console.WriteLine("Salut");
        }

        switch (language)
        {
            case "en":
                Console.WriteLine("Hello");
                break;
            case "ru":
                Console.WriteLine("Привет");
                break;
            case "fr":
                Console.WriteLine("Salut");
                break;

            default:
                Console.WriteLine("Неизвестная команда");
                break;
        }
         }
public void Print (string language) 
{
        this.language = language;
}

}

public class Program () 
{
   public void Main () 
   {
       var example = new Example ();

        example.Print("fr");
      
   }
 }