using TMPro.EditorUtilities;
using Unity.VisualScripting;
using UnityEngine;

public class CarMovement : MonoBehaviour
{
    private readonly float maxFrontSpeed = 30.0f;
    private readonly float maxBackSpeed = -10.0f;

    private float carSpeed = 0.0f;
    private float wheelSpeed = 0.0f;

    private float adhérance = 1.0f;
    private float attenuation = 0.8f;

    [SerializeField] Transform car;
    [SerializeField] Transform BackWheels;
    [SerializeField] Transform FrontWheel_Right;
    [SerializeField] Transform FrontWheel_Left;

    private Vector3 wheelForward;
    private Vector3 carForward;

    private float accelTime = 0.0f;

    void Update()
    {
        wheelForward = FrontWheel_Right.forward.normalized;
        carForward = car.forward.normalized;

        float vertInput = Input.GetAxis("Vertical");
        float horInput = Input.GetAxis("Horizontal");

        if(vertInput > 0.1f)
        {
            accelTime += Time.deltaTime;
        }
        else if(vertInput == -1.0f)
        {
            accelTime -= Time.deltaTime * 5;
            car.Translate(Vector3.right * maxBackSpeed * Time.deltaTime);
        }
        else
        {
            accelTime = Mathf.Max(0, accelTime - Time.deltaTime * 2);
        }

        float vitesseLog = Mathf.Log(accelTime + 1, 2) * maxFrontSpeed * vertInput;

        car.Translate(Vector3.right * vitesseLog * Time.deltaTime);

        //wheelSpeed += vertInput * horsePower * Time.deltaTime;

        //carSpeed += wheelSpeed * Time.deltaTime;

        //adhérance = carSpeed / wheelSpeed;

        //float angle = 

        //car.position = car.position + new Vector3(vertInput * carSpeed * adhérance * Time.deltaTime, 0, -horInput * carSpeed * adhérance * Time.deltaTime);
        //car.rotation = car.rotation + new Vector3(0, 0, );
    }
}
