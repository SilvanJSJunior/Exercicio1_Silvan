using UnityEngine;

public class ScrollBackground : MonoBehaviour
{ 
    Material mat;
    [SerializeField] float velocidade;
    Vector2 offset;
    float offsetX;
    
    void Awake(){
        mat = GetComponent<SpriteRenderer>().material;    
    }

    // Update is called once per frame
    void Update(){
        offsetX += velocidade * Time.deltaTime;
        offset.x = offsetX;
        mat.mainTextureOffset = offset;
    }
}
