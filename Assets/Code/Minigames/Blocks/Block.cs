using UnityEngine;

public class Block : Interactable
{
    public bool isGrounded = true;
    public Vector3 spin = new Vector3(10f, 0f, 5f);
    public Rigidbody rb;
    public int letters;
    

    protected override void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(Vector2.up * 8, ForceMode.Impulse);
        rb.AddTorque(spin, ForceMode.Impulse);
        base.Start();
    }

    public override bool Interact()
    {
        if (isGrounded)
        {
            GameManager.Instance.handFull = true;
            isGrounded = false;
            gameObject.transform.SetParent(GameManager.Instance.playerHand.transform);
            gameObject.transform.localPosition = Vector3.zero;
            GameManager.Instance.lastBlock = letters;
            GameManager.Instance.blockHolding = this.gameObject;
            rb.isKinematic = true;
            return true;
        }
            return false;
    }
}
