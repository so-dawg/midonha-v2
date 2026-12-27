using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{

  private const string IS_WALKING = "IsWalking";

  [SerializeField] private Player player;

  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
    if (player == null)
    {
      player = GetComponentInParent<Player>();
    }
  }

  public void SetPlayer(Player player)
  {
    this.player = player;
  }

  private void Update()
  {
    if (player == null || animator == null) return;
    animator.SetBool(IS_WALKING, player.IsWalking());
  }
}
