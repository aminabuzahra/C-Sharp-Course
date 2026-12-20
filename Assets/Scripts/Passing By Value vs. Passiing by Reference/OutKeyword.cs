using UnityEngine;

namespace Lesson4
{
    public class OutKeyword : MonoBehaviour
    {
        void Start()
        {
            int bonus;
            float hitDamage;
            string enemyID;
            // int bonus = SetBonus();
            // int hitDamage = SetHitDamage();
            // int enemyID = SetEnemyID();
            SetLevelValues(out bonus, out hitDamage, out enemyID);
            print(bonus);
            print(hitDamage);
            print(enemyID);
            print("==========================================");
            print($"Maximum Value for integer = {int.MaxValue}");
            print($"Minumum Value for integer = {int.MinValue}");


            // if (int.TryParse("123", out int result))
            // {
            //     print($"Result: {result}");
            // }
            // else
            // {
            //     print("Could not parse the integer");
            // }

            if (TryDivide(5, 2, out float result))
            {
                print($"Result: {result}");
            }
            else
            {
                print("Divide by zero");
            }
        }

        // int SetBonus()
        // {
        //     return Random.Range(1, 10);
        // }
        // int SetHitDamage()
        // {
        //     return Random.Range(1, 6);
        // }
        // int SetEnemyID()
        // {
        //     return Random.Range(1, 4);
        // }

        string[] SetLevelValues(out int bonus, out float hitDamage, out string enemyID)
        {
            bonus = Random.Range(1, 10);
            hitDamage = Random.Range(1, 6);
            string[] names = { "Subhi", "Wadha", "Wasfieh", "Affash", "Khader" };
            enemyID = names[Random.Range(0, names.Length)];
            return names;
        }

        Vector3 abc()
        {
            return new Vector3(1, 2, 4);
        }

        bool TryDivide(float a, float b, out float result)
        {
            if (b == 0)
            {
                result = 0;
                return false;
            }
            result = a / b;
            return true;
        }
    }
}
