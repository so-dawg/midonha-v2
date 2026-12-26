using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    private float volume = .2f;

    private void Awake()
    {
        Instance = this;
    }

    public void ChangeVolume(AudioSource asrc)
    {
        volume += .1f;
        if (volume > 1f)
        {
            volume = .1f; // I can't get the muting to work
        }
        asrc.volume = volume;
    }

    public float getVolume()
    {
        return volume;
    }
}
