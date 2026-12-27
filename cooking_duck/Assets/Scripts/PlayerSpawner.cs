using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawner : MonoBehaviour
{
  [SerializeField] private Transform[] spawnPoints;
  [SerializeField] private List<GameObject> characterVisualPrefabs = new List<GameObject>();

  private readonly List<int> availableVisualIndices = new List<int>();

  // Unity calls this when a player joins
  private void OnPlayerJoined(PlayerInput playerInput)
  {
    int playerIndex = playerInput.playerIndex;

    if (spawnPoints != null && playerIndex >= 0 && playerIndex < spawnPoints.Length && spawnPoints[playerIndex] != null)
    {
      playerInput.transform.position = spawnPoints[playerIndex].position;
    }
    else
    {
      Debug.LogWarning($"PlayerSpawner: missing spawn point for player index {playerIndex}.", this);
    }

    SpawnRandomVisual(playerInput.transform);
  }

  private void SpawnRandomVisual(Transform playerTransform)
  {
    GameObject selectedPrefab = GetNextRandomVisualPrefab();
    if (selectedPrefab == null)
    {
      Debug.LogWarning("PlayerSpawner: no valid character visual prefabs assigned.", this);
      return;
    }

    // Remove any existing hardcoded visual (one that already has PlayerAnimator).
    foreach (Transform child in playerTransform)
    {
      if (child.GetComponent<PlayerAnimator>() != null)
      {
        child.gameObject.SetActive(false);
        Destroy(child.gameObject);
      }
    }

    GameObject visualInstance = Instantiate(selectedPrefab, playerTransform);
    visualInstance.transform.localPosition = Vector3.zero;
    visualInstance.transform.localRotation = Quaternion.identity;
    visualInstance.name = selectedPrefab.name;

    PlayerAnimator playerAnimator = visualInstance.GetComponent<PlayerAnimator>();
    if (playerAnimator == null)
    {
      playerAnimator = visualInstance.AddComponent<PlayerAnimator>();
    }

    Player player = playerTransform.GetComponent<Player>();
    playerAnimator.SetPlayer(player);
  }

  private GameObject GetNextRandomVisualPrefab()
  {
    if (characterVisualPrefabs == null || characterVisualPrefabs.Count == 0)
    {
      return null;
    }

    for (int attempt = 0; attempt < characterVisualPrefabs.Count; attempt++)
    {
      if (availableVisualIndices.Count == 0)
      {
        RefillAvailableVisualIndices();
        if (availableVisualIndices.Count == 0)
        {
          return null;
        }
      }

      int randomSlot = Random.Range(0, availableVisualIndices.Count);
      int prefabIndex = availableVisualIndices[randomSlot];
      availableVisualIndices.RemoveAt(randomSlot);

      if (prefabIndex < 0 || prefabIndex >= characterVisualPrefabs.Count)
      {
        continue;
      }

      GameObject prefab = characterVisualPrefabs[prefabIndex];
      if (prefab != null)
      {
        return prefab;
      }
      // Null entry: skip and try next draw.
    }

    for (int i = 0; i < characterVisualPrefabs.Count; i++)
    {
      if (characterVisualPrefabs[i] != null)
      {
        return characterVisualPrefabs[i];
      }
    }

    return null;
  }

  private void RefillAvailableVisualIndices()
  {
    availableVisualIndices.Clear();

    if (characterVisualPrefabs == null)
    {
      return;
    }

    for (int i = 0; i < characterVisualPrefabs.Count; i++)
    {
      if (characterVisualPrefabs[i] != null)
      {
        availableVisualIndices.Add(i);
      }
    }

    // Fisher-Yates shuffle: random order, no repeats until the pool is exhausted.
    for (int i = availableVisualIndices.Count - 1; i > 0; i--)
    {
      int j = Random.Range(0, i + 1);
      int temp = availableVisualIndices[i];
      availableVisualIndices[i] = availableVisualIndices[j];
      availableVisualIndices[j] = temp;
    }
  }
}
