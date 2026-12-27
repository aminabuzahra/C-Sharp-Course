using UnityEngine;

namespace Lesson5
{
    public class WhyOOP : MonoBehaviour
    {
        void Start()
        {
            Player subhi = new Player
            {
                name = "Subhi",
                health = 100,
                score = 0
            };

            Enemy enemy1 = new Enemy
            {
                name = "Abu Shiffeh",
                health = 100,
                hitDamage = 6
            };
            Enemy enemy2 = new Enemy
            {
                name = "Abu Sin",
                health = 100,
                hitDamage = 2
            };
            Enemy enemy3 = new Enemy
            {
                name = "Abu Shakoush",
                health = 100,
                hitDamage = 3
            };

            Enemy enemy4 = new Enemy
            {
                name = "Abu Hajar",
                health = 100,
                hitDamage = 3
            };

            print(subhi.name);
            print(subhi.health);
            print(subhi.score);

            // subhi.health -= 10;
            subhi.DealDamage(10);

            // subhi.score += 5;
            subhi.AddScore(5);


            print(enemy1.name);
            print(enemy1.health);
            print(enemy1.hitDamage);
        }

    }

    public class Player
    {
        public string name;
        public int health;
        public int score;

        public void PrintName()
        {
            Debug.Log(name);
        }

        public void DealDamage(int amount)
        {
            health -= amount;
        }

        public void AddScore(int amount)
        {
            score += amount;
        }
    }

    public class Enemy
    {
        public string name;
        public int health;
        public int hitDamage;
    }
}
