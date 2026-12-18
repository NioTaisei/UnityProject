using UnityEngine;
using TMPro;

public class Block : MonoBehaviour
{
    public GameObject explosion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnCollisionEnter(Collision collision)
    {
        var layerName = LayerMask.LayerToName(collision.gameObject.layer);
        if (layerName != "Ball")
        {
            return;
        }
        
        GameObject textui = GameObject.Find("Score");
        int score = int.Parse(textui.GetComponent<TextMeshProUGUI>().text);
        score += 100;
        textui.GetComponent<TextMeshProUGUI>().text = score.ToString();
        Instantiate(explosion, this.transform.position, Quaternion.identity);
        Destroy(this.gameObject);
    }
}
