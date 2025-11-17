using MiniM;
using System;
using System.Collections.Generic;

namespace MinecraftConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            game.Start();
        }
    }

    class Game
    {
        private World world;
        private Player player;
        private bool running;

        public Game()
        {
            world = new World(10, 10);
            player = new Player(5, 5);
            running = true;
        }

        public void Start()
        {
            Console.Clear();
            Console.WriteLine("=== MINI MINECRAFT (C# .NET Framework 4.8) ===\n");
            Console.WriteLine("Controles:");
            Console.WriteLine("W/A/S/D = mover");
            Console.WriteLine("E = recolectar bloque");
            Console.WriteLine("I = ver inventario");
            Console.WriteLine("Q = salir\n");

            while (running)
            {
                world.Draw(player);
                Console.Write("\nAcción: ");
                string input = Console.ReadLine().ToLower();

                switch (input)
                {
                    case "w": player.Move(0, -1, world); break;
                    case "s": player.Move(0, 1, world); break;
                    case "a": player.Move(-1, 0, world); break;
                    case "d": player.Move(1, 0, world); break;
                    case "e": CollectBlock(); break;
                    case "i": player.ShowInventory(); break;
                    case "q": running = false; break;
                    case "c": CraftMenu(); break;
                    default: Console.WriteLine("Comando no válido."); break;
                }

                Console.Clear();
            }

            Console.WriteLine("Gracias por jugar!");
        }

        private void CollectBlock()
        {
            string block = world.GetBlock(player.X, player.Y);

            if (block == " ")
            {
                Console.WriteLine("No hay bloque para recolectar.");
                Console.ReadKey();
                return;
            }

            player.AddToInventory(block);
            world.SetBlock(player.X, player.Y, " ");
            Console.WriteLine("Recolectaste: " + block);
            Console.ReadKey();
        }
        private void CraftMenu()
        {
            CraftingSystem crafting = new CraftingSystem();

            Console.WriteLine("\n=== CRAFTEO ===");
            Console.WriteLine("1 - Construir PICO (requiere 3 P)");
            Console.WriteLine("0 - Volver");

            Console.Write("Elegí una opción: ");
            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    crafting.CraftPickaxe(player);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine("\nPresiona una tecla...");
            Console.ReadKey();
        }
    }

    class Player
    {
        public int X;
        public int Y;
        private Dictionary<string, int> inventory;

        public Player(int x, int y)
        {
            X = x;
            Y = y;
            inventory = new Dictionary<string, int>();
        }

        public void Move(int dx, int dy, World world)
        {
            int newX = X + dx;
            int newY = Y + dy;

            if (newX >= 0 && newX < world.Width && newY >= 0 && newY < world.Height)
            {
                X = newX;
                Y = newY;
            }
        }

        public void AddToInventory(string block)
        {
            if (!inventory.ContainsKey(block))
                inventory[block] = 0;

            inventory[block]++;
        }

        public void ShowInventory()
        {
            Console.WriteLine("\n=== INVENTARIO ===");

            if (inventory.Count == 0)
            {
                Console.WriteLine("Vacío.");
            }
            else
            {
                foreach (var item in inventory)
                {
                    Console.WriteLine(item.Key + ": " + item.Value);
                }
            }

            Console.WriteLine("\nPresiona una tecla para continuar...");
            Console.ReadKey();
        }
        public bool HasItem(string item, out int cantidad)
        {
            if (inventory.ContainsKey(item))
            {
                cantidad = inventory[item];
                return true;
            }

            cantidad = 0;
            return false;
        }

        public void RemoveFromInventory(string item, int amount)
        {
            if (!inventory.ContainsKey(item))
                return;

            inventory[item] -= amount;

            if (inventory[item] <= 0)
                inventory.Remove(item);
        }
    }

    class World
    {
        private string[,] map;
        public int Width { get; private set; }
        public int Height { get; private set; }
        private Random random;

        public World(int width, int height)
        {
            Width = width;
            Height = height;
            map = new string[width, height];
            random = new Random();
            Generate();
        }

        private void Generate()
        {
            string[] blocks = { "T", "H", "P", "R", " " };
            // T = Tierra, H = Hierba, P = Piedra, R = Árbol, " " = vacío

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    map[x, y] = blocks[random.Next(blocks.Length)];
                }
            }
        }

        public string GetBlock(int x, int y)
        {
            return map[x, y];
        }

        public void SetBlock(int x, int y, string block)
        {
            map[x, y] = block;
        }

        public void Draw(Player player)
        {
            Console.WriteLine("Mapa:");

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (x == player.X && y == player.Y)
                        Console.Write("@"); // jugador
                    else
                        Console.Write(map[x, y]);
                }
                Console.WriteLine();
            }
        }
    }

}