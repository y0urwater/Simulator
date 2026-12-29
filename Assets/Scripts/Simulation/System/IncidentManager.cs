using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class IncidentManager : MonoBehaviour
{
    private bool isOccurred = false;

    public GameObject explosionPrefab;
    public GameObject firePrefab;
    public LayerMask layer;

    [Header("Danger Zone Shader")]
    [SerializeField] private Renderer floorRenderer;

    public static readonly GenericFastEvent<Vector3> OnIncidentOccurred = new GenericFastEvent<Vector3>();
    public static event Action OnIncidentOccurredNormal;

    static readonly int ExplosionPosId = Shader.PropertyToID("_ExplosionPos");
    static readonly int IsActiveId = Shader.PropertyToID("_IsActive");

    readonly List<Renderer> floorRenderers = new List<Renderer>();
    MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
        CollectFloorRenderers();
        SetDangerZone(Vector3.zero, 0f);
    }

    private void Start()
    {
        SetDangerZone(Vector3.zero, 0f);
    }

    private IEnumerator TriggerIncidentByMouse()
    {
        if (isOccurred)
        {
            yield return null;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        List<Vector2> s = DataManager.Instance.GetPreData<List<Vector2>>(PreSetData.Size);
        Vector2 size = s[0];

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layer) && Mathf.Abs(hit.point.x) < size.x && Mathf.Abs(hit.point.z) < size.y && !isOccurred)
        {
            isOccurred = true;

            SetDangerZone(hit.point, 1f);

            if (explosionPrefab != null)
            {
                GameObject ef = Instantiate(explosionPrefab, hit.point + new Vector3(0, 1, 0), Quaternion.identity);
                Destroy(ef, 1f);
            }

            OnIncidentOccurred.Invoke(hit.point);
            OnIncidentOccurredNormal?.Invoke();
            yield return new WaitForSeconds(0.3f);
            Instantiate(firePrefab, hit.point, Quaternion.identity);
        }
    }

    void CollectFloorRenderers()
    {
        floorRenderers.Clear();

        if (floorRenderer != null)
            floorRenderers.Add(floorRenderer);

        Renderer[] sceneRenderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        foreach (Renderer renderer in sceneRenderers)
        {
            if (renderer == null || floorRenderers.Contains(renderer))
                continue;

            Material shared = renderer.sharedMaterial;
            if (shared != null && shared.shader != null && shared.shader.name == "Simulator/DangerZoneFloor")
                floorRenderers.Add(renderer);
        }
    }

    void SetDangerZone(Vector3 explosionPos, float isActive)
    {
        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();

        if (floorRenderers.Count == 0)
            CollectFloorRenderers();

        foreach (Renderer renderer in floorRenderers)
        {
            if (renderer == null)
                continue;

            renderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetVector(ExplosionPosId, explosionPos);
            propertyBlock.SetFloat(IsActiveId, isActive);
            renderer.SetPropertyBlock(propertyBlock);
        }
    }

    private bool IsMouseOverUI()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            if (result.gameObject.layer == LayerMask.NameToLayer("UI"))
                return true;
        }
        return false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (IsMouseOverUI() || Time.timeScale == 0)
            {
                return;
            }

            StartCoroutine(TriggerIncidentByMouse());
        }
    }
}
