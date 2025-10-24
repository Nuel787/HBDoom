using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float baseSpeed = 6f;
    public float boostedSpeed = 12f;
    private bool speedBoosted = false;

    private CharacterController controller;
    private float gravity = -9.8f;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * (speedBoosted ? boostedSpeed : baseSpeed) * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void ActivateSpeedBoost(float duration)
    {
        if (!speedBoosted)
            StartCoroutine(SpeedBoostRoutine(duration));
    }

    private System.Collections.IEnumerator SpeedBoostRoutine(float duration)
    {
        speedBoosted = true;
        Debug.Log("⚡ Velocidad aumentada!");
        yield return new WaitForSeconds(duration);
        speedBoosted = false;
        Debug.Log("💤 Velocidad normal restaurada.");
    }
}