using UnityEngine;

namespace Lesson4
{
    public class PassingByValueVsPassingByRefernce : MonoBehaviour
    {
        void Start()
        {
            int health = 50;
            AddHealth(health, 10);
            print(health);
            AddHealth2(ref health, 10);
            print(health);
            // 60
        }

        void AddHealth(int health, int ammount)
        {
            health += ammount;
        }
        void AddHealth2(ref int health, int ammount)
        {
            health += ammount;
        }

    }
}
