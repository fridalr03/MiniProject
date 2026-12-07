using UnityEngine;

public class testChangeAnimatiuons : MonoBehaviour
{

    public GameObject horse;
    public bool isGalop=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isGalop)
        {
            horse.GetComponent<Animator>().SetBool("Gallop",true);
        }
        else
        {
            horse.GetComponent<Animator>().SetBool("Gallop",false);
        }
    }
}
