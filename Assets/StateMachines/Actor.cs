using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Actor : MonoBehaviour 
{
    protected CharacterController controller;

    protected virtual void Awake() {
        controller = GetComponent<CharacterController>();
    }

    protected virtual void FixedUpdate() { 
        
    }

    public void move(Vector3 velocity) {
        controller.Move(velocity);
    }

    public void SetFacing(Quaternion rotation) {
        this.transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 10f * Time.deltaTime);
    }
}
