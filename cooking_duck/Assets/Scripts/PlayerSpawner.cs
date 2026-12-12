using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawner : MonoBehaviour
{
  [SerializeField] private Transform[] spawnPoints;

  // Unity calls this when a player joins
  private void OnPlayerJoined(PlayerInput player)
  {
    // playerIndex: first player = 0, second = 1
    player.transform.position = spawnPoints[player.playerIndex].position;
  }
}