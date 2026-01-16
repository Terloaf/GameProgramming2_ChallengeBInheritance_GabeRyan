using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace GameProgramming2_ChallengeBInheritance_GabeRyan
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Orc player1 = new Orc(health: 120, name: "yogurt", attackPower: 10, healthsteal: 8);
            Archer player2 = new Archer(health: 80, name: "whassup", attackpower: 7);
            Wizard player3 = new Wizard(health: 100, name: "!", attackpower: 5);

            player2.ShowHud();

            player1.Attack(player2);

        }
        
        
    }

    


    class Character
    {
        public virtual void Attack(Character targetCharacter)
        {
            Console.WriteLine($"{Name} Attacks {targetCharacter.Name}");
            targetCharacter.TakeDamage();
            targetCharacter.ShowHud();
            Console.ReadKey();
        }

        public virtual void TakeDamage()
        {
            Random random = new Random();
            int randomdmg = random.Next(1, 10);

          

            _health -= randomdmg + _attackPower;
            
        }

        public int _health;
        public int _maxHealth;

        public string Name;
        public int _attackPower;
        public Character(int maxHealth, string name, int attackPower)
        {
            _health = maxHealth;
            _maxHealth = maxHealth;

            Name = name;

            _attackPower = attackPower;
        }

        public void ShowHud()
        {
            Console.WriteLine($"Name:{Name} Health:{_health}");
        }


    }

    class Orc : Character
    {
        private int _healthsteal;

        public Orc(int health, string name, int attackPower, int healthsteal) : base(health, name, attackPower)
        {
            _healthsteal = healthsteal;
        }

        public override void Attack(Character targetCharacter)
        {

            _health += _healthsteal;

            base.Attack(targetCharacter);

            Console.WriteLine($"{Name} absorbed some of their health!");
            Console.ReadKey();
            ShowHud();
        }
    }

    class Archer : Character
    {
        public Archer(int health, string name, int attackpower) : base(health, name, attackpower)
        {

        }

        public override void Attack(Character targetCharacter)
        {
            Random random = new Random();
            int attackChance = random.Next(1, 5);

            base.Attack(targetCharacter);

            if(attackChance == 3)
            {
                targetCharacter.TakeDamage();
                Console.WriteLine($"{Name} Goes again!");
            }
            Console.ReadKey();
            ShowHud();
        }
    }


    class Wizard : Character
    {
        int freeWin = 999;
        public Wizard(int health, string name, int attackpower) : base(health, name, attackpower)
        {

        }
        public override void Attack(Character targetCharacter)
        {
            Random random = new Random();
            int Unfair = random.Next(1, 100);

            

            if (Unfair != 50)
            {
                base.Attack(targetCharacter);
                
            }
            else
            {
                _attackPower = Unfair;
                base.Attack(targetCharacter);
            }
                Console.ReadKey();
            ShowHud();
        }

    }

    
}
