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


    public void CollectKey()
    {
        HasKey = true;
        GetComponent<AudioSource>().PlayOneShot(CollectedKeyAudioClip);
        KeyImage.enabled = true;
    }

}
