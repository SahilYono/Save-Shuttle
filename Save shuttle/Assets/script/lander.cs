using UnityEngine;
using UnityEngine.InputSystem;

public class lander : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if(Keyboard.current.upArrowKey.isPressed)
        {
            float force = 700f;
            rb.AddForce(force * transform.up * Time.deltaTime);
        }
        if(Keyboard.current.leftArrowKey.isPressed)
        {
            float turnSpeed = 100f;
            rb.AddTorque(turnSpeed * Time.deltaTime);
        }
        if(Keyboard.current.rightArrowKey.isPressed)
        {
            float turnSpeed = -100f;
            rb.AddTorque(turnSpeed * Time.deltaTime);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!collision.gameObject.TryGetComponent(out LandingPad landingPad))
        {
                       Debug.Log("Crashed!");
            return;
        }

        float softLandingVelocityMagnitude = 4f;
        float relativeVelocityMagnitude = collision.relativeVelocity.magnitude;
        if (relativeVelocityMagnitude > softLandingVelocityMagnitude)
        {
            Debug.Log("Hard landing!");
            return;
        }
        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float minDotVector = 0.9f;
        if(dotVector < minDotVector)
        {
            Debug.Log("! You were not upright enough!");
            return;
        }


            Debug.Log("Soft landing!");

        float maxScoreAmountLandingAngle = 100;
        float scoreDotVectorMultiplier = 10f;
        float landingAngleScore = maxScoreAmountLandingAngle - Mathf.Abs(dotVector - 1f) * scoreDotVectorMultiplier * maxScoreAmountLandingAngle;

        float maxScoreAmountLandingSpeed = 100;
        float landingSpeedScore = (softLandingVelocityMagnitude - relativeVelocityMagnitude) * maxScoreAmountLandingSpeed;

        Debug.Log("Landing Angle Score: " + landingAngleScore);
        Debug.Log("Landing Speed Score: " + landingSpeedScore);

        int score = Mathf.RoundToInt((landingAngleScore + landingSpeedScore)* landingPad.GetScoreMultiplier());
        Debug.Log("Total Score: " + score);


    }

}
