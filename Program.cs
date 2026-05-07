using System.Runtime.InteropServices;

class Demo
{
    public static void Main()
    {
        List <NPC> gladiators= new List<NPC>();
        for (int i=0;i<3; i++)
        {
            if (i == 0)
            {
                gladiators.Add(new Voin(10, 100));
            }else if (i == 1)
            {
                gladiators.Add(new Knigth(100, 70));
            }else
            {
                gladiators.Add(new Voin(20, 80));
            }
            Console.WriteLine($"NPC {i + 1}:");
            gladiators[i].show();
            Console.WriteLine();
            
        }
        Console.WriteLine("Выберите двух бойцов:");
        int p1, p2;
        p1 = Convert.ToInt16(Console.ReadLine());
        p2 = Convert.ToInt16(Console.ReadLine());
        Battle battle = new Battle(gladiators[p1-1], gladiators[p2-1]);
        battle.isx();

    }
}
class NPC
{
    protected Random rand = new Random();
    protected int hp;
    protected int dmg;
    protected int armor;

    public NPC(int HP,int DMG,int ARMOR)
    {
        hp = HP; 
        dmg = DMG;
        armor = ARMOR;
    }
     public void show()
    {
        Console.WriteLine($"hp={hp}\ndmg={dmg}\narmor={armor}");
    }

    public int HP
    {
        get { return hp; }
        set { hp = value; }
    }
    public int DMG
    {
        get { return dmg; }
        set { dmg = value; }
    }

    public int Armor
    {
        get { return armor; }
        set { armor = value; }
    }
}
class Voin:NPC
{
    public Voin(int DMG, int ARMOR):base(0,DMG,ARMOR)
    {
        hp = rand.Next(10,600);
        dmg = DMG;
        armor = ARMOR;
    }
}
class Knigth:NPC
{
    public Knigth(int HP, int ARMOR) : base(HP, 0, ARMOR)
    {
        hp = HP;
        dmg = rand.Next(10, 60); 
        armor = ARMOR;
    }
}

class Battle
{
    private NPC p1, p2;

    public Battle(NPC player1, NPC player2)
    {
        p1 = player1;
        p2 = player2;
    }
    public void isx()
    {

        while (p1.HP>0 && p2.HP>0)
        {
            p2.HP -= p1.DMG;
            Console.WriteLine($"{p1.GetType().Name} бьёт {p2.GetType().Name} и наносит {p1.DMG} урона, у {p2.GetType().Name} остаётся {p2.HP} хп");
            p1.HP -= p2.DMG;
            Console.WriteLine($"{p2.GetType().Name} бьёт {p1.GetType().Name} и наносит {p2.DMG} урона, у {p1.GetType().Name} остаётся {p1.HP} хп");
            if (p1.HP <= 0)
            {
                Console.WriteLine("p2 WINNER");
            }
            else if (p2.HP <= 0)
            {
                Console.WriteLine("p1 Winner");
            }
        }
    }

}