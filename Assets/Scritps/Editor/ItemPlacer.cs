using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ItemPlacer : EditorWindow
{
    // Variables
    public bool editable = false;
    [SerializeField] List<GameObject> prefabs = new List<GameObject>();
    public int prefabSeleccionado = 0;
    public GameObject parentObject;
    private GameObject lastInstantiated;

    [MenuItem("Tools/ExempleTool")]
    public static void ExempleToolDebug()
    {
        Debug.Log("Tool de ejemplo");
    }

    [MenuItem("Tools/Item Window")]
    public static void ShowWindow()
    {
        ItemPlacer wnd = GetWindow<ItemPlacer>();
        wnd.titleContent = new GUIContent("ItemPlacerEditor");
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    private void OnGUI()
    {
        GUILayout.Label("Item Placer Tool", EditorStyles.boldLabel);
        editable = EditorGUILayout.Toggle("PlacePrefabs", editable);

        EditorGUILayout.Space();
        GUILayout.Label("Prefabs:", EditorStyles.boldLabel);

        // Lista de prefabs
        for (int i = 0; i < prefabs.Count; i++)
        {
            prefabs[i] = (GameObject)EditorGUILayout.ObjectField($"Prefab {i + 1}", prefabs[i], typeof(GameObject), false);
        }

        if (GUILayout.Button("Añadir Prefab"))
        {
            prefabs.Add(null);
        }

        if (prefabs.Count > 0)
        {
            prefabSeleccionado = EditorGUILayout.IntSlider("Prefab seleccionado", prefabSeleccionado, 0, prefabs.Count - 1);
        }

        EditorGUILayout.Space();
        parentObject = (GameObject)EditorGUILayout.ObjectField("Parent (escena)", parentObject, typeof(GameObject), true);

        if (GUILayout.Button("Limpiar último objeto"))
        {
            lastInstantiated = null;
        }
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (!editable || prefabs.Count == 0 || prefabSeleccionado >= prefabs.Count)
            return;

        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

        Event currentEvent = Event.current;
        Ray ray = HandleUtility.GUIPointToWorldRay(currentEvent.mousePosition);

        // ==================== GHOST (PREVIEW) ====================
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            GameObject prefabActual = prefabs[prefabSeleccionado];
            if (prefabActual != null)
            {
                Handles.color = new Color(0, 1, 1, 0.35f); // Cian transparente

                MeshFilter meshFilter = prefabActual.GetComponentInChildren<MeshFilter>();

                if (meshFilter != null && meshFilter.sharedMesh != null)
                {
                    Graphics.DrawMeshNow(meshFilter.sharedMesh, hit.point, Quaternion.identity);
                }
                else
                {
                    Handles.DrawWireCube(hit.point, Vector3.one * 0.7f);
                }
            }
        }
        // =======================================================

        // CLICK para colocar
        if (currentEvent.type == EventType.MouseDown && currentEvent.button == 0)
        {
            if (Physics.Raycast(ray, out hit))
            {
                ColocarPrefab(hit.point);
                currentEvent.Use();
            }
        }

        // DRAG para rotar
        if (currentEvent.type == EventType.MouseDrag && currentEvent.button == 0 && lastInstantiated != null)
        {
            RotarUltimoObjeto();
            currentEvent.Use();
        }
    }

    private void ColocarPrefab(Vector3 posicion)
    {
        GameObject prefab = prefabs[prefabSeleccionado];
        if (prefab == null) return;

        GameObject nuevoObjeto = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        if (nuevoObjeto == null)
            nuevoObjeto = Instantiate(prefab);

        nuevoObjeto.transform.position = posicion;

        if (parentObject != null)
            nuevoObjeto.transform.SetParent(parentObject.transform);

        Undo.RegisterCreatedObjectUndo(nuevoObjeto, "Colocar " + prefab.name);

        lastInstantiated = nuevoObjeto;
    }

    private void RotarUltimoObjeto()
    {
        if (lastInstantiated == null) return;

        float rotacion = Event.current.delta.x * 400f * Time.deltaTime;
        lastInstantiated.transform.Rotate(Vector3.up, rotacion, Space.World);
    }
}