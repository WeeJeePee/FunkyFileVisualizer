using UnityEngine;

public class PlayerController : MonoBehaviour
{
	public float moveSpeed = 5f; // Speed of movement
	public float rotationSpeed = 720f; // Speed of rotation in degrees per second

	private Rigidbody rb;

	void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	void Update()
	{
		// Get input for movement
		float horizontal = Input.GetAxis("Horizontal");
		float vertical = Input.GetAxis("Vertical");

		// Calculate movement direction
		Vector3 movement = new Vector3(horizontal, 0f, vertical).normalized;

		// Move the player
		if (movement.magnitude >= 0.1f)
		{
			// Calculate target angle and rotate towards it
			float targetAngle = Mathf.Atan2(movement.x, movement.z) * Mathf.Rad2Deg;
			float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationSpeed, 0.1f);
			transform.rotation = Quaternion.Euler(0f, angle, 0f);

			// Move the player in the direction they are facing
			Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
			rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.deltaTime);
		}
	}
}