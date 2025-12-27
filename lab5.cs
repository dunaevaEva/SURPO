using System;
// комментарий для fork с другого аккаунта

class Example
{
    public string language;
    
    public void Print() {
        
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
public void Print (string language) 
{
        this.language = language;
}

}

class Program () 
{
   static void Main (string[] args)
   {
       var example = new Example ();

        example.Print(null);
        example.Print();
      
   }
 }