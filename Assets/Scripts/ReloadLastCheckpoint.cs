using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ReloadLastCheckpoint : MonoBehaviour
{
    MovableBlock[] MovableObjects;
    Vector3[] startingPositions;
    PlayerController player;
    private void Start()
    {
        MovableObjects = FindObjectsByType<MovableBlock>(FindObjectsSortMode.None);
        startingPositions = new Vector3[MovableObjects.Length];
        for(int i =0; i< MovableObjects.Length; i++)
        {
            startingPositions[i] = MovableObjects[i].transform.position;
        }
        player = FindAnyObjectByType<PlayerController>();
        Debug.Log("Num of movable objects found: " + MovableObjects.Length);
        if (player == null) Debug.Log("Player not found");
    }
    private void Update()
    {

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            Reload();
        }
    }
    public void Reload()
    {
        player.transform.position = Settings.checkpointPos;
        for (int i = 0; i < MovableObjects.Length; i++)
        {
            MovableObjects[i].transform.position = startingPositions[i];
        }
    }
}
