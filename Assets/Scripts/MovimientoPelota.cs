using UnityEngine;

public class MovimientoPelota : MonoBehaviour
{
    public float speed = 10;
    Vector3 dir;
    public GestorPuntuacion punt;

    void Start()
    {
        Spawn();
    }
    void Update()
    {


        //decidir direccion
        transform.position += dir * speed * Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("He tocado objeto " +  collision.gameObject.name);
        if (collision.gameObject.CompareTag("Horizontal"))
        {
            dir.y *= -1;
        }
        if (collision.gameObject.CompareTag("Vertical"))
        {
            dir.x *= -1;
        }


        if (collision.gameObject.CompareTag("Porteria"))
        {
            Spawn();
            if (collision.gameObject.name == "Porteria A")
            {
                punt.puntB++;
            }
            if (collision.gameObject.name == "Porteria B")
            {
                punt.puntA++;
            }
        }
    }
    void Spawn()
    {
        transform.position = new Vector3(0, 0);
        dir = new Vector3(
            Random.Range(-1f, 1f),
             Random.Range(-1f, 1f));
        if (dir.x > 0)
        {
            dir.x = 1;
        }
        else
        {
            dir.x = -1;
        }
        dir.Normalize();
    }
}
