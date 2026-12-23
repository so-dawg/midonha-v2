using UnityEngine;

public class PlayerSound : MonoBehaviour
{
  private Player player;
  private float footStepTimer;
  private float footStepTimerMax = .25f;

  private void Awake()
  {
    player = GetComponent<Player>();
  }

  private void Update()
  {
    footStepTimer -= Time.deltaTime;

    if (footStepTimer < 0f)
    {
      footStepTimer = footStepTimerMax;
      if (player.IsWalking())
      {
        float volume = .6f;
        SoundManger.Instance.PlayFootStepsSound(player.transform.position, volume);
      }
    }
  }
}
