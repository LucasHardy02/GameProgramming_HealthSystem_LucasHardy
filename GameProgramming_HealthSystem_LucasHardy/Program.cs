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
        static int health;
        static int minHealth = 0;
        static int maxHealth = 100;
        static int shield;
        static int minShield = 0;
        static int maxShield = 100;
        static int lives = 3;
        static int leftoverDamage = 0;

        static int xp = 0;
        static int level = 1;

        static string healthStatus;







        static void Main(string[] args)
        {
            ShowHUD();


            UnitTestHealthSystem();
            UnitTestXPSystem();
            ShowHUD();

        }


        static void IncreaseXP(int exp)
        {
            xp = xp + exp;


            if (exp >= 100)
            {
                level = level + 1;
                exp = exp - 100;
            }
            else if (exp >= 200)
            {
                level = level + 1;
                exp = exp - 200;
            }
            else if (exp >= 300)
            {
                level = level + 1;
                exp = exp - 300;
            }
            else if (exp >= 400)
            {
                level = level + 1;
                exp = exp - 400;
            }
            else if (exp >= 500)
            {
                level = level + 1;
                exp = exp - 500;
            }

        }



        static void TakeDamage(int damage)
        {
            

            if (shield > minShield)
            {
                shield = shield - damage;
                leftoverDamage = damage - shield;

            }
            else if (shield <= minShield)
            {

                health = health - leftoverDamage;


                //health and shield need a range, Google this.
            }
           

            

        }

        static void Heal(int healingAmount)
        {
            if (health > maxHealth)
            {
                health = maxHealth;
            }
            else if (health < maxHealth)
            {
                health = health + healingAmount;

            }
            
        }

        static void RegenerateShield(int regenerateAmount)
        {
            if (shield > 100)
            {

            }
            else if (health < 99)
            {
                shield = shield + regenerateAmount;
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
            Console.WriteLine($"Health: {healthStatus}, Shield: {shield}, Lives {lives}");
            Console.WriteLine($"Level: {level}, XP: {xp}");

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
    }

}
