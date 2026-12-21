using UnityEngine;

public class TrailDetacher : MonoBehaviour
{
    [SerializeField] private float _lingerTime = 1f;

    public void Detach()
    {
        transform.SetParent(null);
        if (TryGetComponent(out ParticleSystem particles))
        {
            particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        Destroy(gameObject, _lingerTime);
    }
}
