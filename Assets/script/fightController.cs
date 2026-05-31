using UnityEngine;

public class fightingController : MonoBehaviour
{

    [Header("Player Movement")]
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float movementSpeed = 1f;
    public float rotationSpeed = 10f;
    private CharacterController characterController;
    private Animator animator;


    public float attackCooldown = 0.5f;
    public float attackDamages = 5;

    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    private float lastAttackTime;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        PerformMovement();
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            PerformAttack(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            PerformAttack(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            PerformAttack(2);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            PerformAttack(3);
        }
    }

    void PerformMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(-verticalInput, 0f, horizontalInput);
        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            if (horizontalInput > 0)
            {
                animator.SetBool("Walking", true);

            }
            else if (horizontalInput < 0)
            {
                animator.SetBool("Walking", true);

            }
            else if (verticalInput != 0)
            {
                animator.SetBool("Walking", true);
            }

        }
        else
        {
            animator.SetBool("Walking", false);

        }
        characterController.Move(movement * movementSpeed * Time.deltaTime);

    }
    void PerformAttack(int attackIndex) {
        if (Time.time - lastAttackTime > attackCooldown)
        {
            animator.Play(attackAnimations[attackIndex]);

            float damage = attackDamages;
            Debug.Log("Perform Attack" + (attackIndex + 1) + "dealing " + damage + "damage");

            lastAttackTime = Time.time;


        }
        else
        {
            Debug.Log("cooldown");

        }
    }

    public void Attack1Effect()
    {
        // Your effect logic here
        Debug.Log("Attack1Effect triggered!");
    }
     public void Attack2Effect()
    {
        // Your effect logic here
        Debug.Log("Attack2Effect triggered!");
    }
     public void Attack3Effect()
    {
        // Your effect logic here
        Debug.Log("Attack3Effect triggered!");
    }
     public void Attack4Effect()
    {
        // Your effect logic here
        Debug.Log("Attack4Effect triggered!");
    }
}