using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManger : MonoBehaviour
{

  public static SoundManger Instance { get; private set; }

  [SerializeField] private AudioClipRefsSO audioClipRefsSO;
  [SerializeField, Range(0f, 1f)] private float masterVolume = .7f;
  // 0 = plain 2D (full volume everywhere), 1 = fully 3D (fades with distance)
  [SerializeField, Range(0f, 1f)] private float spatialBlend = 0f;
  private float volume = .9f;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {

    DeliveryManager.Instance.OnRecipeFailed += DeliveryManager_OnRecipeFailed;
    DeliveryManager.Instance.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess;
    CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;
    Player.OnPickedSomething += Player_OnPickedSomething;
    TrashCounter.OnAnyObjectTrashed += TrashCounter_OnAnyOjectTrashed;
    BaseCounter.OnAnyObjectPlaceHere += BaseCounter_OnAnyObjectPlacedHere;
  }

  private void TrashCounter_OnAnyOjectTrashed(object sender, System.EventArgs e)
  {
    TrashCounter trashCounter = sender as TrashCounter;
    PlaySound(audioClipRefsSO.trash, trashCounter.transform.position);
  }

  private void BaseCounter_OnAnyObjectPlacedHere(object sender, System.EventArgs e)
  {
    BaseCounter baseCounter = sender as BaseCounter;

    PlaySound(audioClipRefsSO.objectDrop, baseCounter.transform.position);
  }

  private void Player_OnPickedSomething(object sender, System.EventArgs e)
  {
    Player player = sender as Player;
    PlaySound(audioClipRefsSO.objectPickup,  player.transform.position);
  }

  private void CuttingCounter_OnAnyCut(object sender, System.EventArgs e)
  {
    CuttingCounter cuttingCounter = sender as CuttingCounter;
    PlaySound(audioClipRefsSO.chop, cuttingCounter.transform.position);
  }

  private void DeliveryManager_OnRecipeFailed(object sender, System.EventArgs e)
  {
    DeliveryCounter deliveryCounter = DeliveryCounter.Instance;
    PlaySound(audioClipRefsSO.deliveryFail, deliveryCounter.transform.position);
  }

  private void DeliveryManager_OnRecipeSuccess(object sender, System.EventArgs e)
  {
    DeliveryCounter deliveryCounter = DeliveryCounter.Instance;
    PlaySound(audioClipRefsSO.deliverSuccess, deliveryCounter.transform.position);
  }

  private void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volumeMultipier = 1f)
  {
    PlaySound(audioClipArray[Random.Range(0, audioClipArray.Length)], position, volume * volumeMultipier);
  }

  private void PlaySound(AudioClip audioClip, Vector3 position, float volume)
  {
    // PlayClipAtPoint is fully 3D, so distance from the camera makes sounds quiet.
    // Use our own source with a configurable spatial blend instead.
    GameObject go = new GameObject("OneShotSound");
    go.transform.position = position;
    AudioSource source = go.AddComponent<AudioSource>();
    source.clip = audioClip;
    source.volume = Mathf.Clamp01(volume * masterVolume);
    source.spatialBlend = spatialBlend;
    source.Play();
    Destroy(go, audioClip.length + 0.1f);
  }

  public void PlayFootStepsSound(Vector3 position, float volume)
  {
    PlaySound(audioClipRefsSO.footstep, position, volume);
  }
  private void OnDestroy()
  {
    Player.OnPickedSomething -= Player_OnPickedSomething;
    CuttingCounter.OnAnyCut -= CuttingCounter_OnAnyCut;
    TrashCounter.OnAnyObjectTrashed -= TrashCounter_OnAnyOjectTrashed;
    BaseCounter.OnAnyObjectPlaceHere -= BaseCounter_OnAnyObjectPlacedHere;
    if (DeliveryManager.Instance != null)
    {
      DeliveryManager.Instance.OnRecipeFailed -= DeliveryManager_OnRecipeFailed;
      DeliveryManager.Instance.OnRecipeSuccess -= DeliveryManager_OnRecipeSuccess;
    }
  }

  public void ChangeVolume()
  {
    volume += .1f;
    if (volume >= 1f)
    {
      volume = 0f;
    }
  }

  public float getVolume()
  {
    return volume;
  }
}
