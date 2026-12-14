using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public string playerName;
    public int playerNumber;
    public Enums.CharacterName character =  Enums.CharacterName.None;
    public int playerMoney;
    public int playerSabotages = 1;
    public List<Hints> hints;
}
