using UnityEngine;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 720f;
    public Transform camTransform; // Now visible in the Inspector!
    private CharacterController cc;

    private void Start()
    {
        cc = GetComponent<CharacterController>();

        // Automatically grabs MainCamera if you didn't drag one in manually
        if (camTransform == null && Camera.main != null)
        {
            camTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        if (camTransform == null) return; // Prevents crashes if unassigned

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(moveX, 0f, moveZ);

        if (inputDir.sqrMagnitude > 0.001f)
        {
            Vector3 camForward = camTransform.forward;
            Vector3 camRight = camTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDir = (camForward * moveZ + camRight * moveX).normalized;

            cc.Move(moveDir * moveSpeed * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}

