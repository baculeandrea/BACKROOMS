using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{

  
    public bool HasKey { get; set; }

    [SerializeField]
    private Image KeyImage;

    [SerializeField]
    private AudioClip CollectedKeyAudioClip;

    [SerializeField]
    private AudioSource AudioSource;

    private void Start()
    {
        KeyImage.enabled = false;
    }

    public void CollectKey()
    {
        HasKey = true;
        AudioSource.PlayOneShot(CollectedKeyAudioClip);
        KeyImage.enabled = true;
    }
}
