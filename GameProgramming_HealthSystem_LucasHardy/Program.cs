using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GameProgramming_C_HealthSystem_LucasHardy
{
    internal class Program
    {
        static int health = 100;
        static int minHealth = 0;
        static int maxHealth = 100;
        static int shield;
        static int minShield = 0;
        static int maxShield = 100;
        static int lives = 3;
        

        static int xp = 0;
        static int level = 1;

        static string healthStatus;







        static void Main(string[] args)
        {
            ShowHUD();
            UnitTestHealthSystem();
            UnitTestXPSystem();
            ShowHUD();
            ResetGame();
            ShowHUD();
            Console.WriteLine("You take 50 damage in combat!");
            TakeDamage(50);
            Console.ReadKey(true);
            ShowHUD();
            Console.WriteLine("You take another 75 damage in combat!");
            TakeDamage(75);
            Console.ReadKey(true);
            ShowHUD();
            Console.WriteLine("You're not very good at this combat thing so you decide to heal up 100hp instead.");
            Heal(100);
            Console.ReadKey(true);
            ShowHUD();
            Console.WriteLine("In one hit, you get taken down entirely, depleting all of your health.");
            TakeDamage(100);
            Console.ReadKey(true);
            ShowHUD();
            Console.WriteLine("You now must be revived.");
            Revive();
            Console.ReadKey(true);
            ShowHUD();
            Console.WriteLine("You take another 100 damage, losing your shield.");
            TakeDamage(100);
            Console.ReadKey(true);
            ShowHUD();
            Console.WriteLine("Good thing you have a shield potion! you regen 50 shield.");
            RegenerateShield(50);
            Console.ReadKey(true);
            ShowHUD();
            Console.WriteLine("Because of your relentlessness, your opponent admits defeat. You win by default. You get 120 xp.");
            IncreaseXP(120);
            Console.ReadKey(true);
            ShowHUD();



        }


        static void IncreaseXP(int exp)
        {
            xp = xp + exp;
            int levelupCost = level * 100;

            while (xp >= levelupCost)
            {
                level = level + 1;
                xp = xp - levelupCost;
                levelupCost = level * 100;
            }
            

        }



        static void TakeDamage(int damage)
        {
            int leftoverDamage = damage - shield;
            if (damage <  0)
            {
                damage = 0;
                leftoverDamage = 0;
            }

            if (shield >= damage)
            {
                shield = shield - damage;
                

            }
            else if (shield < damage)
            {
                shield = minShield;

                if (health >= leftoverDamage)
                {
                    health = health - leftoverDamage;
                }
                else if (health < leftoverDamage)
                {
                    health = minHealth;
                }
                    


                //health and shield need a range, Google this.
            }
           

            

        }

        static void Heal(int healingAmount)
        {
            if (healingAmount < 0)
            {
                healingAmount = 0;
            }
            else if (healingAmount > 100)
            {
                healingAmount = 100;
            }

            health = health + healingAmount;

            if (health > maxHealth)
            {
                health = maxHealth;
            }
            else if (health < minHealth)
            {
                health = minHealth;
            }
            
        }

        static void RegenerateShield(int regenerateAmount)
        {
            if (regenerateAmount < 0)
            {
                regenerateAmount = 0;
            }

            if (shield < 99)
            {
                shield = shield + regenerateAmount;
            }
            else if (shield > 100)
            {

            }
           
        }

        static void Revive()
        {
            if (health >= 0)
            {
                lives = lives - 1;
                health = 100;
                shield = 100;
            }
        }
        static void ShowHUD()
        {

            if (health <= 0)
            {
                health = 0;
                healthStatus = "Dead";
            }
            else if (health <= 10)
            {
                healthStatus = "Imminant Danger";
            }
            else if (health <= 50)
            {
                healthStatus = "Badly Hurt";
            }
            else if (health <= 75)
            {
                healthStatus = "Hurt";
            }
            else if (health <= 99)
            {
                healthStatus = "Healthy";
            }
            else if (health == 100)
            {
                healthStatus = "Pefect Health!";
            }

            Console.WriteLine($"Health: {healthStatus}, Shield: {shield}, Lives {lives}");
            Console.WriteLine($"Level: {level}, XP: {xp}");


            Console.ReadKey(true);
            Console.Clear();



        }

        static void UnitTestHealthSystem()
        {
            Debug.WriteLine("Unit testing Health System started...");

            // TakeDamage()

            // TakeDamage() - only shield


            // TakeDamage() - shield and health
            shield = 10;
            health = 100;
            lives = 3;
            TakeDamage(50);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 60);
            Debug.Assert(lives == 3);

            // TakeDamage() - only health
            shield = 0;
            health = 50;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 40);
            Debug.Assert(lives == 3);

            // TakeDamage() - health and lives
            shield = 0;
            health = 10;
            lives = 3;
            TakeDamage(25);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield, health, and lives
            shield = 5;
            health = 100;
            lives = 3;
            TakeDamage(110);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            TakeDamage(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Heal()

            // Heal() - normal
            shield = 0;
            health = 90;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 95);
            Debug.Assert(lives == 3);

            // Heal() - already max health
            shield = 90;
            health = 100;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // Heal() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            Heal(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // RegenerateShield()

            // RegenerateShield() - normal
            shield = 50;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 60);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - already max shield
            shield = 100;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            RegenerateShield(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Revive()

            // Revive()
            shield = 0;
            health = 0;
            lives = 2;
            Revive();
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 1);

            Debug.WriteLine("Unit testing Health System completed.");
            Console.Clear();
        }

        static void UnitTestXPSystem()
        {
            Debug.WriteLine("Unit testing XP / Level Up System started...");

            // IncreaseXP()

            // IncreaseXP() - no level up; remain at level 1
            xp = 0;
            level = 1;
            IncreaseXP(10);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 1);

            // IncreaseXP() - level up to level 2 (costs 100 xp)
            xp = 0;
            level = 1;
            IncreaseXP(105);
            Debug.Assert(xp == 5);
            Debug.Assert(level == 2);

            // IncreaseXP() - level up to level 3 (costs 200 xp)
            xp = 0;
            level = 2;
            IncreaseXP(210);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 3);

            // IncreaseXP() - level up to level 4 (costs 300 xp)
            xp = 0;
            level = 3;
            IncreaseXP(315);
            Debug.Assert(xp == 15);
            Debug.Assert(level == 4);

            // IncreaseXP() - level up to level 5 (costs 400 xp)
            xp = 0;
            level = 4;
            IncreaseXP(499);
            Debug.Assert(xp == 99);
            Debug.Assert(level == 5);

            Debug.WriteLine("Unit testing XP / Level Up System completed.");
            Console.Clear();
        }

        static void ResetGame()
        {
            health = maxHealth;
            shield = maxShield;
            lives = 3;
            xp = 0;
            level = 1;
        }
    }

}
