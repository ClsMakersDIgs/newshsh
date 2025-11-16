using UnityEngine;
using System.Collections;

public class BansheeAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject lilithPrefab;
    [SerializeField] private GameObject dicePrefab;
    [SerializeField] private Transform lilithSpawnPoint;
    [SerializeField] private Transform diceSpawnPoint;
    [SerializeField] private GameObject playerObject;
    [SerializeField] private ParticleSystem mistEffect;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Dice Behavior")]
    [SerializeField] private bool diceOrbiting = true;
    [SerializeField] private float orbitSpeed = 50f;
    [SerializeField] private float orbitRadius = 0.5f;
    [SerializeField] private float floatHeight = 1f;
    [SerializeField] private float floatBobSpeed = 1f;
    [SerializeField] private float floatBobAmount = 0.2f;

    [Header("Graveyard Transformation")]
    [SerializeField] private GameObject normalWorld;
    [SerializeField] private GameObject graveyardWorld;
    [SerializeField] private float mistRiseDuration = 2f;
    [SerializeField] private float transformationDelay = 1f;
    [SerializeField] private float mistFallDuration = 2f;

    [Header("Debug Options")]
    [SerializeField] private bool debugMode = true;
    [SerializeField] private bool testTransformationOnStart = false;

    private bool encounterTriggered = false;
    private GameObject spawnedLilith;
    private GameObject[] spawnedDice;

    void Start()
    {
        // Find player if not assigned
        if (playerObject == null)
        {
            playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null && debugMode)
            {
                Debug.LogWarning("BansheeAI: Player not found! Make sure player has 'Player' tag.");
            }
        }

        // Validate and setup graveyard
        ValidateGraveyardSetup();

        // Setup mist as inactive
        if (mistEffect != null)
        {
            mistEffect.Stop();
        }
        else if (debugMode)
        {
            Debug.LogWarning("BansheeAI: Mist effect not assigned!");
        }

        // Test mode for debugging
        if (testTransformationOnStart)
        {
            Debug.Log("BansheeAI: Testing transformation on start...");
            StartCoroutine(TriggerEncounter());
        }
    }

    void ValidateGraveyardSetup()
    {
        if (debugMode)
        {
            Debug.Log("=== BansheeAI Graveyard Setup Validation ===");
        }

        // Check if graveyard is assigned
        if (graveyardWorld == null)
        {
            Debug.LogError("BansheeAI: Graveyard World is NOT assigned! Please drag your graveyard GameObject into the Inspector.");
            return;
        }

        // Check if graveyard is already active (it shouldn't be)
        if (graveyardWorld.activeSelf)
        {
            Debug.LogWarning("BansheeAI: Graveyard World is already active! Deactivating it now...");
            graveyardWorld.SetActive(false);
        }
        else if (debugMode)
        {
            Debug.Log("BansheeAI: Graveyard World is properly inactive.");
        }

        // Check position
        if (debugMode)
        {
            Debug.Log($"BansheeAI: Graveyard position: {graveyardWorld.transform.position}");
            Debug.Log($"BansheeAI: Graveyard has {graveyardWorld.transform.childCount} child objects");
        }

        // Validate normal world
        if (normalWorld == null)
        {
            Debug.LogWarning("BansheeAI: Normal World not assigned! Transformation will only show graveyard.");
        }
        else if (debugMode)
        {
            Debug.Log("BansheeAI: Normal World is assigned and active.");
        }
    }

    void Update()
    {
        if (!encounterTriggered && playerObject != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerObject.transform.position);

            if (distanceToPlayer <= detectionRange)
            {
                if (debugMode)
                {
                    Debug.Log("BansheeAI: Player detected! Triggering encounter...");
                }
                encounterTriggered = true;
                StartCoroutine(TriggerEncounter());
            }
        }
    }

    IEnumerator TriggerEncounter()
    {
        Debug.Log("=== BANSHEE ENCOUNTER STARTING ===");

        // Summon Lilith
        yield return StartCoroutine(SummonLilith());

        // Lilith speaks riddle
        yield return StartCoroutine(LilithRiddle());

        // Mist rises
        yield return StartCoroutine(RaiseMist());

        // Transform world to graveyard
        yield return StartCoroutine(TransformToGraveyard());

        // Mist falls
        yield return StartCoroutine(LowerMist());

        // Banshee disappears
        DisappearBanshee();

        // Spawn the magic dice
        SpawnMagicDice();

        Debug.Log("=== BANSHEE ENCOUNTER COMPLETE ===");
    }

    IEnumerator SummonLilith()
    {
        if (lilithPrefab != null && lilithSpawnPoint != null)
        {
            spawnedLilith = Instantiate(lilithPrefab, lilithSpawnPoint.position, lilithSpawnPoint.rotation);
            Debug.Log("BansheeAI: Lilith has been summoned!");
            yield return new WaitForSeconds(1f);
        }
        else
        {
            Debug.LogWarning("BansheeAI: Lilith prefab or spawn point not assigned!");
            yield return null;
        }
    }

    IEnumerator LilithRiddle()
    {
        string riddle;

        if (diceOrbiting)
        {
            riddle = "Two fates entwined, forever spinning round,\n" +
                    "In endless dance above the hallowed ground.\n" +
                    "Seek the orbiting spheres that hold your destiny,\n" +
                    "Where chance and choice merge into unity.";
        }
        else
        {
            riddle = "Upon the earth yet not quite touching stone,\n" +
                    "Two cubes of power rest but not alone.\n" +
                    "Floating on the ground where shadows play,\n" +
                    "The dice of fate await to light your way.";
        }

        Debug.Log("Lilith speaks: " + riddle);
        yield return new WaitForSeconds(5f);
    }

    IEnumerator RaiseMist()
    {
        Debug.Log("BansheeAI: Mist rising...");

        if (mistEffect != null)
        {
            mistEffect.Play();
        }
        else
        {
            Debug.LogWarning("BansheeAI: Cannot play mist - effect not assigned!");
        }

        yield return new WaitForSeconds(mistRiseDuration);
    }

    IEnumerator TransformToGraveyard()
    {
        Debug.Log("BansheeAI: Beginning world transformation...");

        yield return new WaitForSeconds(transformationDelay);

        // Validate before transforming
        if (graveyardWorld == null)
        {
            Debug.LogError("BansheeAI: CANNOT TRANSFORM - Graveyard World is null!");
            yield break;
        }

        // Hide normal world
        if (normalWorld != null)
        {
            Debug.Log("BansheeAI: Hiding normal world...");
            normalWorld.SetActive(false);
        }
        else
        {
            Debug.LogWarning("BansheeAI: Normal world not assigned - skipping hide.");
        }

        // Show graveyard
        Debug.Log("BansheeAI: Activating graveyard world...");
        graveyardWorld.SetActive(true);

        // Verify it worked
        if (graveyardWorld.activeSelf)
        {
            Debug.Log("BansheeAI: SUCCESS - Graveyard is now active!");
            Debug.Log($"BansheeAI: Graveyard children active: {GetActiveChildCount(graveyardWorld)}");
        }
        else
        {
            Debug.LogError("BansheeAI: FAILED - Graveyard did not activate!");
        }
    }

    IEnumerator LowerMist()
    {
        Debug.Log("BansheeAI: Mist falling...");

        yield return new WaitForSeconds(mistFallDuration);

        if (mistEffect != null)
        {
            mistEffect.Stop();
        }
    }

    void DisappearBanshee()
    {
        Debug.Log("BansheeAI: Banshee leaving this realm...");

        if (spawnedLilith != null)
        {
            Destroy(spawnedLilith, 1f);
        }

        Destroy(gameObject, 1f);
    }

    void SpawnMagicDice()
    {
        if (dicePrefab == null || diceSpawnPoint == null)
        {
            Debug.LogWarning("BansheeAI: Dice prefab or spawn point not assigned!");
            return;
        }

        if (diceOrbiting)
        {
            spawnedDice = new GameObject[2];

            GameObject dice1 = Instantiate(dicePrefab, diceSpawnPoint.position, Quaternion.identity);
            GameObject dice2 = Instantiate(dicePrefab, diceSpawnPoint.position, Quaternion.identity);

            spawnedDice[0] = dice1;
            spawnedDice[1] = dice2;

            OrbitingDice orbitScript = diceSpawnPoint.gameObject.AddComponent<OrbitingDice>();
            orbitScript.dice1 = dice1.transform;
            orbitScript.dice2 = dice2.transform;
            orbitScript.orbitSpeed = orbitSpeed;
            orbitScript.orbitRadius = orbitRadius;
            orbitScript.centerPoint = diceSpawnPoint.position;

            Debug.Log("BansheeAI: Magic dice spawned - orbiting mode!");
        }
        else
        {
            GameObject dice = Instantiate(dicePrefab, diceSpawnPoint.position + Vector3.up * floatHeight, Quaternion.identity);
            spawnedDice = new GameObject[] { dice };

            FloatingDice floatScript = dice.AddComponent<FloatingDice>();
            floatScript.bobSpeed = floatBobSpeed;
            floatScript.bobAmount = floatBobAmount;
            floatScript.startHeight = floatHeight;

            Debug.Log("BansheeAI: Magic dice spawned - floating mode!");
        }
    }

    // Helper method to count active children
    int GetActiveChildCount(GameObject parent)
    {
        int count = 0;
        foreach (Transform child in parent.transform)
        {
            if (child.gameObject.activeSelf)
                count++;
        }
        return count;
    }

    // Manual trigger for testing (call from inspector or other script)
    [ContextMenu("Test Encounter")]
    public void TestEncounter()
    {
        if (!encounterTriggered)
        {
            encounterTriggered = true;
            StartCoroutine(TriggerEncounter());
        }
    }

    // Manual graveyard toggle for testing
    [ContextMenu("Toggle Graveyard")]
    public void ToggleGraveyard()
    {
        if (graveyardWorld != null)
        {
            bool newState = !graveyardWorld.activeSelf;
            graveyardWorld.SetActive(newState);
            Debug.Log($"BansheeAI: Graveyard manually set to {newState}");

            if (normalWorld != null)
            {
                normalWorld.SetActive(!newState);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        // Visualize detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Show graveyard position if assigned
        if (graveyardWorld != null)
        {
            Gizmos.color = graveyardWorld.activeSelf ? Color.green : Color.red;
            Gizmos.DrawWireCube(graveyardWorld.transform.position, Vector3.one * 2f);
        }
    }
}

public class OrbitingDice : MonoBehaviour
{
    public Transform dice1;
    public Transform dice2;
    public float orbitSpeed = 50f;
    public float orbitRadius = 0.5f;
    public Vector3 centerPoint;

    private float angle = 0f;

    void Update()
    {
        if (dice1 == null || dice2 == null) return;

        angle += orbitSpeed * Time.deltaTime;

        float rad1 = angle * Mathf.Deg2Rad;
        float rad2 = (angle + 180f) * Mathf.Deg2Rad;

        dice1.position = centerPoint + new Vector3(
            Mathf.Cos(rad1) * orbitRadius,
            0,
            Mathf.Sin(rad1) * orbitRadius
        );

        dice2.position = centerPoint + new Vector3(
            Mathf.Cos(rad2) * orbitRadius,
            0,
            Mathf.Sin(rad2) * orbitRadius
        );

        dice1.Rotate(Vector3.up, orbitSpeed * Time.deltaTime);
        dice2.Rotate(Vector3.up, orbitSpeed * Time.deltaTime);
    }
}

public class FloatingDice : MonoBehaviour
{
    public float bobSpeed = 1f;
    public float bobAmount = 0.2f;
    public float startHeight = 1f;

    private Vector3 startPosition;
    private float timeOffset;

    void Start()
    {
        startPosition = transform.position;
        timeOffset = Random.Range(0f, 2f * Mathf.PI);
    }

    void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed + timeOffset) * bobAmount;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        transform.Rotate(Vector3.up, 20f * Time.deltaTime);
    }
}