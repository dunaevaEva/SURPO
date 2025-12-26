using System;

class Example {

    public void Print() {

        string language;

        void SayHelloRu()
        {
            Console.WriteLine("Привет");
        }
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
                SayHelloEn();
                break;
            case "ru":
                SayHelloRu();
                break;
            case "fr":
                SayHelloFr();
                break;

            default:
                Console.WriteLine("Неизвестная команда");
                break;
        }
         }

public Example (string language) 
{
        this.language = language;
}

}



public class Program () 
{
   public Main () 
   {

        Example.Print("fr");
      
   }
 }