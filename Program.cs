using System;
using System.Collections.Generic;

namespace ContentGenerators
{
    // ===== Интерфейсы =====

    interface IGeneratable
    {
        string Generate();
    }

    interface IConfigurable
    {
        void Configure(Dictionary<string, object> parameters);
    }

    interface IRandomizable
    {
        void UseRandomness();
    }

    interface ISeeded
    {
        void SetSeed(int seed);
    }

    interface IValidatable
    {
        bool Validate(string result);
    }

    // ===== Абстрактный базовый класс =====

    abstract class ContentGenerator :
        IGeneratable, IConfigurable, IRandomizable, ISeeded, IValidatable
    {
        protected Random random;
        protected Dictionary<string, object> config = new Dictionary<string, object>();

        public void SetSeed(int seed)
        {
            random = new Random(seed);
        }

        public virtual void Configure(Dictionary<string, object> parameters)
        {
            config = parameters;
        }

        public abstract string Generate();

        public abstract bool Validate(string result);

        public virtual void UseRandomness()
        {
            if (random == null)
                random = new Random();
        }
    }

    // ===== Конкретные генераторы =====

    class DungeonGenerator : ContentGenerator
    {
        public override string Generate()
        {
            UseRandomness();
            int rooms = random.Next(5, 15);
            return $"Подземелье с {rooms} комнатами";
        }

        public override bool Validate(string result)
        {
            return result.Contains("комнатами");
        }
    }

    class NameGenerator : ContentGenerator
    {
        private readonly string[] names = { "Арон", "Лира", "Дрейк", "Мира", "Торн" };

        public override string Generate()
        {
            UseRandomness();
            return $"Имя: {names[random.Next(names.Length)]}";
        }

        public override bool Validate(string result)
        {
            return result.StartsWith("Имя:");
        }
    }

    class TreasureGenerator : ContentGenerator
    {
        public override string Generate()
        {
            UseRandomness();
            int gold = random.Next(100, 1000);
            return $"Сокровище: {gold} золота";
        }

        public override bool Validate(string result)
        {
            return result.Contains("золота");
        }
    }

    class QuestGenerator : ContentGenerator
    {
        private readonly string[] quests =
        {
            "Спасти деревню",
            "Найти артефакт",
            "Победить дракона"
        };

        public override string Generate()
        {
            UseRandomness();
            return $"Квест: {quests[random.Next(quests.Length)]}";
        }

        public override bool Validate(string result)
        {
            return result.StartsWith("Квест:");
        }
    }

    class NpcGenerator : ContentGenerator
    {
        public override string Generate()
        {
            UseRandomness();
            int level = random.Next(1, 20);
            return $"NPC уровня {level}";
        }

        public override bool Validate(string result)
        {
            return result.Contains("NPC");
        }
    }

    // ===== Точка входа =====

    class Program
    {
        static void Main()
        {
            List<ContentGenerator> generators = new List<ContentGenerator>
            {
                new DungeonGenerator(),
                new NameGenerator(),
                new TreasureGenerator(),
                new QuestGenerator(),
                new NpcGenerator()
            };

            Console.WriteLine("=== Система генераторов контента ===\n");

            foreach (var generator in generators)
            {
                generator.SetSeed(42); // демонстрация seeded
                string result = generator.Generate();

                Console.WriteLine(result);
                Console.WriteLine($"Валидно: {generator.Validate(result)}\n");
            }
            Console.ReadKey();
        }
    }
}