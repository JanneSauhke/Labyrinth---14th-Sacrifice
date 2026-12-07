using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
        [SerializeField] private AudioClip[] soundPlayerWalk;
        public void PlayerWalkSFX()
        {
            SoundFXManager.Instance.PlaySoundFXClipGlobal(soundPlayerWalk, transform, 0.4f);
        }
}
