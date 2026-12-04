using Unity.VisualScripting;
using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity
{
    Common, Uncommon, Rare
}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    // Add a member variable to represent this item's rarity.
    public string item { get; set; }
    [SerializeField] public Rarity rarity = Rarity.Common;

    private bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindAnyObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        _wasKicked = true;
        if (_rigidbody != null)
        {
            _rigidbody.AddForce(force, ForceMode2D.Impulse);
        }
        // Set the 'was kicked' flag.

        // Add the input force to the rigidbody to make the item fly.

        // Let the GameController know this object was kicked
        if (_gameController != null)
        {
            _gameController.Kicked(gameObject);
        }
        
            
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_wasKicked)
        {
            Explode();
        }
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        Destroy(gameObject);
        GameObject explosion = Instantiate(_explosionVfxPrefab);
        explosion.transform.position = transform.position;
        explosion.gameObject.SetActive(true);
    }
}
