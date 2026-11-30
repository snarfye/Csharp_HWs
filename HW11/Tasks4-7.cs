using System;
using System.Collections.Generic;

//№4
class GameTimer
{
    int seconds;
    public event Action? TimeUp;
    public GameTimer(int a)
    {
        seconds = a;
    }
    public void Tick()
    {
        if (seconds>0)
        {
            seconds--;

            if (seconds==0)
            {
                TimeUp?.Invoke();
            }
        }
    }
}
//№5
class Weapon
{
    public Func<int, int>? DamageModifier;
    public int Attack(int baseDamage)
    {
        if (DamageModifier!=null)
        {
            return DamageModifier(baseDamage);
        }
        return baseDamage;
    }
}
//№6
class Monster
{
    public string Name;
    public int HP;
    public event Action<string>? Died;
    public Monster(string a,int b)
    {
        Name=a;
        HP=b;
    }

    public void TakeDamage(int damage)
    {
        if (HP>0)
        {
            HP=HP - damage;

            if (HP<=0)
            {
                HP=0;
                Died?.Invoke(Name);
            }
        }
    }
}
class Program
{
    static void A()
    {
        Console.WriteLine("Время вышло!");
    }

    static void B(string a)
    {
        Console.WriteLine("[Лог] Монстр " + a + " убит");
    }

    static void C(string a)
    {
        Console.WriteLine("[Опыт] +50 за " + a);
    }

    // №7
    static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> a =new List<int>();
        foreach (int i in numbers)
        {
            if (condition(i))
            {
                a.Add(i);
            }
        }
        return a;
    }
    static void Main()
    {
        //№4
        GameTimer a = new GameTimer(3);
        a.TimeUp += A;
        a.Tick();
        a.Tick();
        a.Tick();
        // №5
        Weapon b = new Weapon();
        b.DamageModifier = dmg => dmg * 2;
        Console.WriteLine(b.Attack(10));
        b.DamageModifier = dmg => dmg + 5;
        Console.WriteLine(b.Attack(10));
        // №6
        Monster c = new Monster("Гоблин", 30);
        c.Died+=B;
        c.Died+=C;
        c.TakeDamage(15);
        c.TakeDamage(20);
        // №7
        List<int> d =new List<int>()
        {
            1,2,3,4,5,6,7,8,9,10
        };
        List<int> e = Filter(d, x=>x % 2==0);
        List<int> f = Filter(d, x=>x>5);
        Console.WriteLine(string.Join(", ",e));
        Console.WriteLine(string.Join(", ",f));
    }
}