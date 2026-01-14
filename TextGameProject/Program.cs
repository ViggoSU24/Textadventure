using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TextGameProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Enemy enemy = new Enemy();
            {
                enemy.name = "skeleton guard";
                enemy.health = 7;
                enemy.damage = 2;
            }

            Room room = new Room();
            {
                room.description = "It is very dark and uninviting, with only a few torches lighting it. A dark green moss climbs along most of the cobblestone walls and the wooden floorboards have begun to rot and crack.";
                room.enemy = enemy;
                room.hasTreasure = false;
            }



            Player player = new Player("Dorian",10);
            
            Console.WriteLine("An old wooden door is in front of you.");
            Console.WriteLine("Do you want to go in?");
            Console.WriteLine("Type yes or no.");

            if (Console.ReadLine() == "yes")
            {
                room.Enter(player);

                enemy.ShowInfo();

                enemy.Attack(player);

                player.ShowStatus();

                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("You did not go in and instead went home.");
                Console.ReadKey();
            }

        }
    }


    public class Player
    {
        // FÄLT
        public string name;
        public int health;

        // KONSTRUKTORN
        public Player(string name, int health)
        {
            this.health = health;
            this.name = name;
        }


        // INSTANSMETODER
        public void ShowStatus()
        {
            Console.WriteLine($"{name} now has {health} health remaining");
        }

        public int TakeDamage(int damage)
        {
            health = health - damage;
            return health;
        }
    }
    public class Enemy
    {
        public string name;
        public int health;
        public int damage;

        public void ShowInfo()
        {
            Console.WriteLine($"The enemy {name} has {health} and can deal {damage} damage");
        }

        public int Attack(Player player)
        {
            player.health = player.health - damage;
            Console.WriteLine($"The " + name + " Attacks!");
            return health;
        }
    }

    public class Room
    {
        public string description;
        public Enemy enemy;
        public bool hasTreasure;

        public void Enter(Player player)
        {
            string treasureDeterminer;

            if (hasTreasure == true)
            {
                treasureDeterminer = "There seems to be some loot here!";
            }
            else
            {
                treasureDeterminer = "It doesn't seem to be any loot here.";
            }

            Console.WriteLine($"you look around the room... {description} " + treasureDeterminer + $" Watch out! There is a {enemy.name}! Ready to strike!");
        }
    }
}

