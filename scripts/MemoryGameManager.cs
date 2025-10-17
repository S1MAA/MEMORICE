using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using TMPro;

public class MemoryGameManager : MonoBehaviour
{
    [Header("Cartas y Posiciones")]
    [Tooltip("Asigna aquí tus 18 cartas de la escena (con nombres como AaCubo1, AaCubo2, ...).")]
    public List<GameObject> cards;               // 18 cartas existentes en escena
    [Tooltip("Asigna aquí los 18 empties que representan las posiciones.")]
    public List<Transform> positions;            // 18 posiciones (empties)

    [Header("Animación")]
    public float flipDuration = 0.2f;            // duración del giro
    public float mismatchDelay = 0.5f;           // pausa antes de volver a tapar

    [Header("Audio (opcional)")]
    public AudioSource audioSource;
    public AudioClip flipClip;
    public AudioClip mismatchClip;
    public AudioClip matchClip;
    public AudioClip winClip;   // 🔊 sonido al ganar
    public AudioClip loseClip;  // 🔊 sonido al perder

    [Header("Tiempo y UI")]
    public float totalSeconds = 60f;
    public TMP_Text timeText;
    public GameObject winPanel;
    public GameObject losePanel;

    // --- Estado interno ---
    private class CardState
    {
        public bool faceUp;
        public bool locked;
        public Transform pivot;  // aquí simplemente será el transform de la carta
    }

    private Dictionary<GameObject, CardState> state = new Dictionary<GameObject, CardState>(32);
    private List<GameObject> open = new List<GameObject>(2);
    private bool inputLocked = false;
    private int pairsFound = 0;

    private float timeLeft;
    private bool ended = false;

    // ------------------ Ciclo de vida ------------------

    void Start()
    {
        if (!ValidateSetup()) return;
        SetupBoard();
        BeginTimer();
    }

    void Update()
    {
        if (ended) return;

        // Timer
        timeLeft -= Time.deltaTime;
        if (timeText) timeText.text = Mathf.CeilToInt(Mathf.Max(0, timeLeft)).ToString();
        if (timeLeft <= 0f) LoseGame();

        // Input (raycast)
        if (inputLocked) return;
        if (Input.GetMouseButtonDown(0))
        {
            TryClickCard();
        }
    }

    // ------------------ Inicialización ------------------

    private bool ValidateSetup()
    {
        if (cards == null || cards.Count != 18)
        {
            Debug.LogError("Debes asignar exactamente 18 cartas en 'cards'.");
            enabled = false; return false;
        }
        if (positions == null || positions.Count != 18)
        {
            Debug.LogError("Debes asignar exactamente 18 posiciones en 'positions'.");
            enabled = false; return false;
        }
        foreach (var c in cards)
        {
            if (!c)
            {
                Debug.LogError("Hay una referencia nula en 'cards'.");
                enabled = false; return false;
            }
            var col = c.GetComponent<Collider>();
            if (!col)
            {
                Debug.LogError($"La carta '{c.name}' no tiene Collider.");
                enabled = false; return false;
            }
            if (!c.CompareTag("Card"))
            {
                Debug.LogError($"La carta '{c.name}' debe tener Tag = 'Card'.");
                enabled = false; return false;
            }
        }
        return true;
    }

    private void SetupBoard()
    {
        ended = false;
        pairsFound = 0;
        open.Clear();
        inputLocked = false;

        if (winPanel) winPanel.SetActive(false);
        if (losePanel) losePanel.SetActive(false);

        // Mezclar posiciones
        Shuffle(positions);

        // Colocar cartas en posiciones y crear estados
        state.Clear();
        for (int i = 0; i < cards.Count; i++)
        {
            var card = cards[i];
            var pos = positions[i];

            card.transform.SetPositionAndRotation(pos.position, pos.rotation);

            var cs = new CardState
            {
                faceUp = false,
                locked = false,
                pivot = card.transform   // 🔑 siempre usa el propio transform
            };
            state[card] = cs;
            SetFaceInstant(card, false);
        }
    }

    private void BeginTimer()
    {
        timeLeft = totalSeconds;
        ended = false;
    }

    // ------------------ Click & Flip ------------------

    private void TryClickCard()
    {
        var cam = Camera.main;
        if (!cam) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            var go = hit.collider.gameObject;
            if (!go.CompareTag("Card")) return;
            OnCardClicked(go);
        }
    }

    private void OnCardClicked(GameObject card)
    {
        if (ended) return;

        var cs = state[card];
        if (cs.locked || cs.faceUp) return;
        StartCoroutine(FlipUpFlow(card));
    }

    private IEnumerator FlipUpFlow(GameObject card)
    {
        inputLocked = true;

        if (flipClip && audioSource) audioSource.PlayOneShot(flipClip);
        yield return StartCoroutine(FlipTo(card, true));

        open.Add(card);

        if (open.Count < 2)
        {
            inputLocked = false;
            yield break;
        }

        yield return StartCoroutine(CheckPair());
        inputLocked = false;
    }

    private IEnumerator CheckPair()
    {
        var a = open[0];
        var b = open[1];

        string keyA = GetPairKey(a.name);
        string keyB = GetPairKey(b.name);

        if (keyA == keyB)
        {
            state[a].locked = true;
            state[b].locked = true;
            pairsFound++;

            if (matchClip && audioSource) audioSource.PlayOneShot(matchClip);
            open.Clear();

            if (pairsFound >= cards.Count / 2)
            {
                WinGame();
            }
        }
        else
        {
            if (mismatchClip && audioSource) audioSource.PlayOneShot(mismatchClip);

            yield return new WaitForSeconds(mismatchDelay);

            yield return StartCoroutine(FlipTo(a, false));
            yield return StartCoroutine(FlipTo(b, false));

            open.Clear();
        }
    }

    // ------------------ Flip helpers ------------------

    private void SetFaceInstant(GameObject card, bool up)
    {
        var cs = state[card];
        float y = up ? 180f : 0f;
        cs.pivot.localRotation = Quaternion.Euler(0f, y, 0f);
        cs.faceUp = up;
    }

    private IEnumerator FlipTo(GameObject card, bool up)
    {
        var cs = state[card];
        var pivot = cs.pivot;

        float startY = pivot.localEulerAngles.y;
        if (startY > 180f) startY -= 360f;

        float targetY = up ? 180f : 0f;
        float t = 0f;

        while (t < flipDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(startY, targetY, EaseOutCubic(t / flipDuration));
            pivot.localRotation = Quaternion.Euler(0f, a, 0f);
            yield return null;
        }

        pivot.localRotation = Quaternion.Euler(0f, targetY, 0f);
        cs.faceUp = up;
    }

    private float EaseOutCubic(float t)
    {
        t = Mathf.Clamp01(t);
        return 1f - Mathf.Pow(1f - t, 3f);
    }

    // ------------------ Nombre → clave de par ------------------

    private string GetPairKey(string originalName)
    {
        if (string.IsNullOrEmpty(originalName)) return "";

        string name = originalName;
        int paren = name.IndexOf('(');
        if (paren >= 0) name = name.Substring(0, paren);
        name = name.Trim();

        name = Regex.Replace(name, @"[\s_]*\d+$", "");
        return name;
    }

    // ------------------ Win/Lose ------------------

    private void WinGame()
    {
        if (ended) return;
        ended = true;
        inputLocked = true;

        if (winClip && audioSource) audioSource.PlayOneShot(winClip);
        if (winPanel) winPanel.SetActive(true);

        DisableAllColliders();
    }

    private void LoseGame()
    {
        if (ended) return;
        ended = true;
        inputLocked = true;

        if (loseClip && audioSource) audioSource.PlayOneShot(loseClip);
        if (losePanel) losePanel.SetActive(true);

        DisableAllColliders();
    }

    private void DisableAllColliders()
    {
        foreach (var c in cards)
        {
            var col = c.GetComponent<Collider>();
            if (col) col.enabled = false;
        }
    }

    // ------------------ Util ------------------

    private void Shuffle<T>(IList<T> list)
    {
        for (int n = list.Count; n > 1; n--)
        {
            int k = Random.Range(0, n);
            n--;
            (list[n], list[k]) = (list[k], list[n]);
        }
    }
}
