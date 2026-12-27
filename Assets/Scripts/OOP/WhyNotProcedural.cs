using UnityEngine;

public class WhyNotProcedural : MonoBehaviour
{
    string PlayerName = "Subhi";
    int PlayerHealth = 100;
    int score = 0;

    string[] EnemiesNames = { "Abu Shiffeh", "Abu Sin", "Abu Shakoush" };
    int[] EnemiesHealths = { 100, 100, 100 };
    int[] EnemiesHitDamage = { 5, 3, 2 };

    // string Enemy1 = "Abu Shiffeh";
    // int Enemy1Health = 100;
    // int Emey1HitDamage = 5;

    // string Enemy2 = "Abu Sin";
    // int Enemy2Health = 100;
    // int Enemy2HitDamage = 5;

    // string Enemy3 = "Abu Shakoush";
    // int Enemy3Health = 100;
    // int Enemy3HitDamage = 5;

    void Start()
    {
        print(PlayerName);
        print(PlayerHealth);
        print(score);

        print(EnemiesNames[1]);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
