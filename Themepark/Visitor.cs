namespace Themepark;

public class Visitor
{
   public String name{get;set;}
   public int age{get;set;}

    public Visitor(string name, int age)
    {
        this.name = name;
        this.age = age;
    }
}