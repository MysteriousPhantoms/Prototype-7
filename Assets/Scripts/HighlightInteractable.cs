using UnityEngine;

public class HighlightInteractable : MonoBehaviour
{
    public Color normalColor =
        Color.white;

    public Color highlightColor =
        new Color(
            1f,
            1f,
            0.2f,
            1f);

    public float highlightDistance =
        1.5f;

    public float pulseSpeed =
        4f;

    private SpriteRenderer spriteRenderer;

    private Transform player;

    private void Start()
    {
        spriteRenderer =
            GetComponent<SpriteRenderer>();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag(
                "Player");

        if (playerObject != null)
        {
            player =
                playerObject.transform;
        }
    }

    private void Update()
    {
        if (player == null ||
            spriteRenderer == null)
            return;

        float distance =
            Vector2.Distance(
                player.position,
                transform.position);

        if (distance <= highlightDistance)
        {
            float pulse =
                (Mathf.Sin(
                    Time.time *
                    pulseSpeed) + 1f) * 0.5f;

            spriteRenderer.color =
                Color.Lerp(
                    normalColor,
                    highlightColor,
                    pulse);
        }
        else
        {
            spriteRenderer.color =
                normalColor;
        }
    }
}
