using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    
    [SerializeField] private AudioClip _bip;
    
    public void PlaySound(Enums.Sound sound)
    {
        switch (sound)
        {
            case Enums.Sound.bip:
                _audioSource.PlayOneShot(_bip);
                break;
        }
    }
}
