using UnityEngine;

public class MonsterFootsteps : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundMonsterWalk;
    public void MonsterWalkSFX()
    {
        SoundFXManager.Instance.PlaySoundFXClip(soundMonsterWalk, transform, 0.8f);
    }
}

