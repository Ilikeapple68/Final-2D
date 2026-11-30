using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;
    [SerializeField] private Player _player;
    // Add a member variable to represent the timer.
    private float _timer;

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        // Setup timer
        _timer = _lifetime;
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out
    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
    private void OnTriggerEnter2D(Collider2D collision)
    {
        var kickable = collision.gameObject.GetComponent<Kickable>();
        if (kickable != null)
        {
            if (_player.IsFacingLeft())
            {
                kickable.Kick(_kickAmount);
                
            }
            else
            {
                kickable.Kick(_kickAmount * -1);
            }
        }
    }
}