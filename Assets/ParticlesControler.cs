using UnityEngine;

public class ParticlesControler : MonoBehaviour
{
    //Las M son para no liarme y significan Manager
    [SerializeField] private float numberParticles;
    [SerializeField] private float startSpeedM;
    [SerializeField] private float startSpeedRange;
    [SerializeField] private float startAngleM;
    [SerializeField] private float startAngleRange;
    [SerializeField] private float lifeTimeM;
    [SerializeField] private float lifeTimeRange;
    [SerializeField] private float gravityM;
    [SerializeField] private GameObject particle; 
    [SerializeField] private float minYDestroy = -10f; //si llega aqui desaparece

    void Start()
    {
        CreateParticleExplosion();
        //al empezar crea todas las particulas, luego se van destruyendo y creando nuevas en Update
    }

    private void CreateParticleExplosion()
    {
        //solo ocurre al start
        for (int i = 0; i < numberParticles; i++)
        {
            CreateSingleParticle();
        }
    }

    private void CreateSingleParticle()
    {
        float randomAngleY = startAngleM + Random.Range(-startAngleRange, startAngleRange);
        float randomAngleXZ = Random.Range(0f, 360f);
        float randomSpeed = startSpeedM + Random.Range(-startSpeedRange, startSpeedRange);
        float randomLifeTime = lifeTimeM + Random.Range(-lifeTimeRange, lifeTimeRange);

        // Convertir ángulos a radianes
        float angleYRad = randomAngleY * Mathf.Deg2Rad;
        float angleXZRad = randomAngleXZ * Mathf.Deg2Rad;

        // Dirección 3D usando ángulos esféricos
        Vector3 direction = new Vector3(
            Mathf.Cos(angleYRad) * Mathf.Cos(angleXZRad),
            Mathf.Sin(angleYRad),
            Mathf.Cos(angleYRad) * Mathf.Sin(angleXZRad)
        );

        GameObject newParticle = Instantiate(particle, transform.position, Quaternion.identity, transform);
        Particle particleScript = newParticle.GetComponent<Particle>();
        particleScript.SetParameters(randomSpeed, randomAngleY, randomLifeTime, gravityM);

        // Guardar la dirección inicial en el objeto Particle
        newParticle.transform.forward = direction;
    }

    private void UpdateParticlePosition3D(Particle p, Vector3 direction, float deltaTime)
    {
        // Actualizar la posición de la partícula usando física de proyectiles
        p.timeAlive += deltaTime;
        float time = p.timeAlive;
        Vector3 velocity = direction * p.startVelocity;
        float y = velocity.y * time - 0.5f * p.gravity * time * time;
        float x = velocity.x * time;
        float z = velocity.z * time;
        Vector3 newPosition = new Vector3(x, y, z);
        p.transform.localPosition = newPosition;
    }

    void Update()
    {
        foreach (Transform child in transform)
        {
            Particle particleScript = child.GetComponent<Particle>();
            if (particleScript != null)
            {
                UpdateParticlePosition3D(particleScript, child.forward, Time.deltaTime);
                // Destruir si supera el tiempo de vida o cae por debajo del mínimo en Y
                if (particleScript.timeAlive >= particleScript.lifetime || child.localPosition.y < minYDestroy)
                {
                    Destroy(child.gameObject);
                    CreateSingleParticle();
                }
            }
        }
    }
}
