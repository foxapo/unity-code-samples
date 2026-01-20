using UnityEngine;

namespace _Game.Animations
{
    public class CharacterAnimationEvents : MonoBehaviour
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private ParticleSystem _particleSystem;
        
        public void AI_FootStep()
        {
            _audioSource.Play();
            // _particleSystem?.Play();
        }
    }
}