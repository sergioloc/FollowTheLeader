using UnityEngine;

public class GameValues : MonoBehaviour
{
    static public int leader;
	static public int difficulty;
	static public int numPax;
	static public int initialNumPax = 9;
	static public bool paxWaiting = true;
	static public bool skipRules = false;
	static public Animator animator;
	static public bool isLeaderAlive;

	static public int speed;
    static public int speedObserver = GameBalance.SpeedObserver;
    static public int speedBaby = GameBalance.SpeedBaby;
    static public int speedFull = GameBalance.SpeedFull;
    static public int speedAlumni = GameBalance.SpeedAlumni;
    static public int jumpForce = GameBalance.JumpForce;
	static public int gravity;
}
