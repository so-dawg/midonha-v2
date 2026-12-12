using System.Collections.Generic; // needed for HashSet
using UnityEngine;

public class SelectedCounterVisaul : MonoBehaviour
{
  [SerializeField] private BaseCounter baseCounter;
  [SerializeField] private GameObject[] visualGameObjectArray;

  // list of players looking at this counter (no duplicates)
  private HashSet<object> players = new HashSet<object>();

  private void Start()
  {
    // listen to ALL players
    Player.OnSelectedCounterChanged += Player_OnSelectedCounterChanged;
  }

  private void OnDestroy()
  {
    // stop listening
    Player.OnSelectedCounterChanged -= Player_OnSelectedCounterChanged;
  }

  private void Player_OnSelectedCounterChanged(object sender, Player.OnSelectedCounterChangedEventArgs e)
  {
    // sender = the player who changed
    if (e.selectedCounter == baseCounter)
    {
      players.Add(sender);
    }
    else
    {
      players.Remove(sender);
    }

    // light up if at least one player is looking
    if (players.Count > 0)
    {
      Show();
    }
    else
    {
      Hide();
    }
  }

  private void Show()
  {
    foreach (GameObject visualGameObject in visualGameObjectArray)
    {
      visualGameObject.SetActive(true);
    }
  }

  private void Hide()
  {
    foreach (GameObject visualGameObject in visualGameObjectArray)
    {
      visualGameObject.SetActive(false);
    }
  }
}