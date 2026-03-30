using UnityEngine;

// Enum Playertype
public enum PlayerType
{
    Tanker,
    Assasin,
    Sniper,
    Wizard
};

// Base Player Class
public abstract class PlayerBase : MonoBehaviour
{
    public PlayerData playerData;

    public abstract void SpecialMove(); // each type of heroes has different special moves
}



    



   

   


