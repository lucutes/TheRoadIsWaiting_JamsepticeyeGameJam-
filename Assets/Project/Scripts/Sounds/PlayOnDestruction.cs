using UnityEngine;

namespace Game
{
    public class PlayOnDestruction : MonoBehaviour
    {
        [SerializeField] private AudioClip[] _audioClips;
        [SerializeField] private AudioSource _audioSource;
    
        private void OnDestroy()
        {
            _audioSource.PlayOneShot(_audioClips[Random.Range(0, _audioClips.Length)]);
        }
    }
}
