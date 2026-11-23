using UnityEngine;

public class MovimientoPelota : MonoBehaviour
{
    public float speed = 10;
    Vector3 dir;

    private void Start()
    {
        dir = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f));
        dir.Normalize();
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

        }
    }
}
