using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FoV : MonoBehaviour
{
    GameObject player;
    GameObject oilVase;
    GameObject gameBrightness;
    SpriteRenderer oilRenderer;
    Transform playerTransform;
    Transform objects;
    public LayerMask WallsNvases = ~(9<<10);
    float distance = 20f;
    void Start()
    {
        player = GameObject.Find("Player(Clone)");
        gameBrightness = GameObject.Find("GameBrightness");
        playerTransform = player.transform;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Vase"))
        {
            Transform otherTransform = other.transform;
            Vector3 pPos = playerTransform.position;
            Vector3 oPos = otherTransform.position;
            Vector3 disCheck = (pPos - oPos).normalized;
            RaycastHit2D hit = Physics2D.Raycast(playerTransform.position, (otherTransform.position - playerTransform.position).normalized,Vector3.Distance(playerTransform.position, otherTransform.position), WallsNvases);
            if (hit.collider != null && hit.collider.CompareTag("Vase"))
            {
                SpriteRenderer vaseSprite = other.GetComponent<SpriteRenderer>();
                ShadowCaster2D vaseShadow = other.GetComponent<ShadowCaster2D>();
                vaseSprite.enabled = true;
                if (gameBrightness.GetComponent<GameBrightness>().gameShadows == true)
                {
                    vaseShadow.enabled = true;
                }
                else
                {
                    vaseShadow.enabled = false;
                }

            }
            else if (hit.collider != null && hit.collider.CompareTag("Wall"))
            {
                SpriteRenderer vaseSprite = other.GetComponent<SpriteRenderer>();
                ShadowCaster2D vaseShadow = other.GetComponent<ShadowCaster2D>();
                vaseSprite.enabled = false;

            }
        }
        else if (other.CompareTag("Traptile"))
        {
            Transform otherTransform = other.transform;
            Vector3 pPos = playerTransform.position;
            Vector3 oPos = otherTransform.position;
            Vector3 disCheck = (pPos - oPos).normalized;
            RaycastHit2D hit = Physics2D.Raycast(playerTransform.position, (otherTransform.position - playerTransform.position).normalized, Vector3.Distance(playerTransform.position, otherTransform.position), WallsNvases);
            if (hit.collider != null && hit.collider.CompareTag("Traptile"))
            {
                Debug.Log("Ray hit traptile");
                SpriteRenderer traptileSprite = other.GetComponent<SpriteRenderer>();
                traptileSprite.enabled = true;
            }
            else if (hit.collider != null && hit.collider.CompareTag("Wall"))
            {
                Debug.Log("Ray hit traptile");
                SpriteRenderer traptileSprite = other.GetComponent<SpriteRenderer>();
                traptileSprite.enabled = false;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Vase"))
        {
            Transform otherTransform = other.transform;
            Vector3 pPos = playerTransform.position;
            Vector3 oPos = otherTransform.position;
            Vector3 disCheck = (pPos - oPos).normalized;
            Debug.Log("Vase touched");
            RaycastHit2D hit = Physics2D.Raycast(playerTransform.position, (otherTransform.position - playerTransform.position).normalized, Vector3.Distance(playerTransform.position, otherTransform.position), WallsNvases);
            if (hit.collider != null && hit.collider.CompareTag("Vase"))
            {
                Debug.Log("Ray hit vase");
                SpriteRenderer vaseSprite = other.GetComponent<SpriteRenderer>();
                ShadowCaster2D vaseShadow = other.GetComponent<ShadowCaster2D>();
                vaseSprite.enabled = true;
                if (gameBrightness.GetComponent<GameBrightness>().gameShadows == true)
                {
                    vaseShadow.enabled = true;
                }
                else
                {
                    vaseShadow.enabled = false;
                }
            }
            else if (hit.collider != null && hit.collider.CompareTag("Wall"))
            {
                Debug.Log("Ray hit wall");
                SpriteRenderer vaseSprite = other.GetComponent<SpriteRenderer>();
                ShadowCaster2D vaseShadow = other.GetComponent<ShadowCaster2D>();
                vaseSprite.enabled = false;

            }
        }
        else if (other.CompareTag("Traptile"))
        {
            Transform otherTransform = other.transform;
            Vector3 pPos = playerTransform.position;
            Vector3 oPos = otherTransform.position;
            Vector3 disCheck = (pPos - oPos).normalized;
            RaycastHit2D hit = Physics2D.Raycast(playerTransform.position, (otherTransform.position - playerTransform.position).normalized, Vector3.Distance(playerTransform.position, otherTransform.position), WallsNvases);
            if (hit.collider != null && hit.collider.CompareTag("Traptile"))
            {
                Debug.Log("Ray hit traptile");
                SpriteRenderer traptileSprite = other.GetComponent<SpriteRenderer>();
                traptileSprite.enabled = true;
            }
            else if (hit.collider != null && hit.collider.CompareTag("Wall"))
            {
                Debug.Log("Ray hit traptile");
                SpriteRenderer traptileSprite = other.GetComponent<SpriteRenderer>();
                traptileSprite.enabled = false;
            }
        }
    }
}
