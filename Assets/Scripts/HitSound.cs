using UnityEngine;

public class HitSound : MonoBehaviour
{
    public AudioSource hitSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hitSound=GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision) // collision is the OTHER GameObject
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            hitSound.PlayOneShot(hitSound.clip);
            
        }
    }
}
