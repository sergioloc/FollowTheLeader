using UnityEngine;

public class LoadGameConfig : MonoBehaviour
{
    void Awake()
    {
        GameValues.jumpForce = GameBalance.JumpForce;
        GameValues.speedObserver = GameBalance.SpeedObserver;
        GameValues.speedBaby = GameBalance.SpeedBaby;
        GameValues.speedFull = GameBalance.SpeedFull;
        GameValues.speedAlumni = GameBalance.SpeedAlumni;
    }
}
