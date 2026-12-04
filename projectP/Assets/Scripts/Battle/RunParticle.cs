using UnityEngine;

public class RunParticle : MonoBehaviour
{
    [SerializeField] ParticleSystem particle;

    private void Update()
    {
        ParticleSystem.EmissionModule emission = particle.emission;
        emission.enabled = BattleController.Instance.ScrollRatio > 0.5f;
    }
}
