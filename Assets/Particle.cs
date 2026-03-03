using UnityEngine;

public class Particle : MonoBehaviour
{

    public float startVelocity;
    public float startAngle;
    public float lifetime;
    public float timeAlive = 0f;
    public float gravity = 9.81f;

    public void SetParameters(float startVelocityM, float startAngleM, float lifeTimeM, float gravityM)
    {
        startVelocity = startVelocityM;
        startAngle = startAngleM * Mathf.Deg2Rad; 
        lifetime = lifeTimeM;
        gravity = gravityM;
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
