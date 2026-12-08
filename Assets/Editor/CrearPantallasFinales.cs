using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Herramienta de editor: crea las escenas GameOverScene y VictoryScene con su interfaz,
// conecta los botones a los scripts PantallaDerrota / PantallaVictoria y las agrega al Build Profile.
// Se usa desde el menú: Laberinto > Crear pantallas de derrota y victoria
public static class CrearPantallasFinales
{
    const string RUTA_DERROTA = "Assets/Scenes/GameOverScene.unity";
    const string RUTA_VICTORIA = "Assets/Scenes/VictoryScene.unity";

    static readonly Color DORADO = new Color(1f, 0.78f, 0.29f);
    static readonly Color NARANJA = new Color(1f, 0.69f, 0f);
    static readonly Color FONDO_OSCURO = new Color32(0x14, 0x1b, 0x22, 0xff);

    [MenuItem("Laberinto/Crear pantallas de derrota y victoria")]
    public static void Crear()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        bool existe = File.Exists(RUTA_DERROTA) || File.Exists(RUTA_VICTORIA);
        if (existe && !EditorUtility.DisplayDialog("Pantallas finales",
                "GameOverScene o VictoryScene ya existen. ¿Quieres reemplazarlas?", "Reemplazar", "Cancelar"))
            return;

        string escenaAnterior = EditorSceneManager.GetActiveScene().path;

        AjustarFondoPixelArt("Assets/Backgrounds/FondoMenu.png");
        AjustarFondoPixelArt("Assets/Backgrounds/FondoSeleccion.png");

        CrearDerrota();
        CrearVictoria();
        AgregarABuild(RUTA_DERROTA);
        AgregarABuild(RUTA_VICTORIA);

        if (!string.IsNullOrEmpty(escenaAnterior))
            EditorSceneManager.OpenScene(escenaAnterior);

        EditorUtility.DisplayDialog("Pantallas finales",
            "Se crearon GameOverScene y VictoryScene y se agregaron al Build Profile.", "OK");
    }

    // ---------------------------------------------------------------- escenas

    static void CrearDerrota()
    {
        var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CrearCamara();
        Transform canvas = CrearCanvas();
        CrearEventSystem();

        CrearImagen(canvas, "Fondo", CargarSprite("Assets/Backgrounds/FondoSeleccion.png"), Color.white, true);
        CrearImagen(canvas, "Oscurecer", null, new Color(0.25f, 0.02f, 0.05f, 0.55f), true);

        CrearTexto(canvas, "txtTitulo", "Perdido en el Laberinto", Fuente("Excalibur Nouveau SDF"), 120, DORADO, new Vector2(0, 340), new Vector2(1800, 160));
        CrearTexto(canvas, "txtSubtitulo", "Las trampas del santuario te vencieron", Fuente("crimes SDF"), 54, NARANJA, new Vector2(0, 230), new Vector2(1600, 80));
        TMP_Text txtPuntos = CrearTexto(canvas, "txtPuntos", "Puntos: 0", Fuente("crimes SDF"), 64, Color.white, new Vector2(0, 120), new Vector2(1000, 90));

        Image kael = CrearImagen(canvas, "Kael", null, new Color(0.75f, 0.75f, 0.85f), false, new Vector2(0, -90), new Vector2(240, 240));
        Animar(kael, "Assets/Sprites/JugadorIdleFrontView.png", 0.18f);

        var control = new GameObject("ControlPantalla").AddComponent<PantallaDerrota>();
        control.textoPuntos = txtPuntos;

        Button reintentar = CrearBoton(canvas, "btnReintentar", "Reintentar", new Vector2(-300, -360));
        Button menu = CrearBoton(canvas, "btnMenu", "Volver al inicio", new Vector2(300, -360));
        UnityEventTools.AddPersistentListener(reintentar.onClick, new UnityAction(control.Reintentar));
        UnityEventTools.AddPersistentListener(menu.onClick, new UnityAction(control.IrAlMenu));

        EditorSceneManager.SaveScene(escena, RUTA_DERROTA);
    }

    static void CrearVictoria()
    {
        var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CrearCamara();
        Transform canvas = CrearCanvas();
        CrearEventSystem();

        CrearImagen(canvas, "Fondo", CargarSprite("Assets/Backgrounds/FondoMenu.png"), Color.white, true);
        CrearImagen(canvas, "Brillo", null, new Color(1f, 0.82f, 0.24f, 0.12f), true);

        CrearTexto(canvas, "txtTitulo", "Victoria", Fuente("Excalibur Nouveau SDF"), 170, DORADO, new Vector2(0, 360), new Vector2(1600, 200));
        CrearTexto(canvas, "txtSubtitulo", "El sendero de Aethel ha sido restaurado", Fuente("crimes SDF"), 54, NARANJA, new Vector2(0, 240), new Vector2(1600, 80));
        TMP_Text txtPuntos = CrearTexto(canvas, "txtPuntos", "Puntos finales: 0", Fuente("crimes SDF"), 64, Color.white, new Vector2(-420, 60), new Vector2(760, 90));
        TMP_Text txtRecord = CrearTexto(canvas, "txtRecord", "Mejor puntaje: 0", Fuente("crimes SDF"), 64, DORADO, new Vector2(420, 60), new Vector2(760, 90));

        Image kael = CrearImagen(canvas, "Kael", null, Color.white, false, new Vector2(0, -130), new Vector2(260, 260));
        Animar(kael, "Assets/Sprites/JugadorRunFrontView.png", 0.1f);

        var control = new GameObject("ControlPantalla").AddComponent<PantallaVictoria>();
        control.textoPuntos = txtPuntos;
        control.textoRecord = txtRecord;

        Button denuevo = CrearBoton(canvas, "btnJugarDeNuevo", "Jugar de nuevo", new Vector2(-300, -380));
        Button menu = CrearBoton(canvas, "btnMenu", "Volver al inicio", new Vector2(300, -380));
        UnityEventTools.AddPersistentListener(denuevo.onClick, new UnityAction(control.JugarDeNuevo));
        UnityEventTools.AddPersistentListener(menu.onClick, new UnityAction(control.IrAlMenu));

        EditorSceneManager.SaveScene(escena, RUTA_VICTORIA);
    }

    // ---------------------------------------------------------------- ayudantes

    static void CrearCamara()
    {
        var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        go.tag = "MainCamera";
        go.transform.position = new Vector3(0, 0, -10);
        var cam = go.GetComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = FONDO_OSCURO;
    }

    static Transform CrearCanvas()
    {
        var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.layer = LayerMask.NameToLayer("UI");
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        return go.transform;
    }

    static void CrearEventSystem()
    {
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    static RectTransform CrearRect(Transform padre, string nombre)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(padre, false);
        return go.GetComponent<RectTransform>();
    }

    static Image CrearImagen(Transform padre, string nombre, Sprite sprite, Color color, bool pantallaCompleta,
                             Vector2 pos = default, Vector2 tam = default)
    {
        RectTransform rt = CrearRect(padre, nombre);
        if (pantallaCompleta)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }
        else
        {
            rt.anchoredPosition = pos; rt.sizeDelta = tam;
        }
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    static TMP_Text CrearTexto(Transform padre, string nombre, string texto, TMP_FontAsset fuente, float tam,
                               Color color, Vector2 pos, Vector2 caja)
    {
        RectTransform rt = CrearRect(padre, nombre);
        rt.anchoredPosition = pos; rt.sizeDelta = caja;
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (fuente != null) t.font = fuente;
        t.text = texto;
        t.fontSize = tam;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }

    static Button CrearBoton(Transform padre, string nombre, string texto, Vector2 pos)
    {
        RectTransform rt = CrearRect(padre, nombre);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(480, 110);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0.08f, 0.11f, 0.13f, 0.85f);
        var boton = rt.gameObject.AddComponent<Button>();
        var colores = boton.colors;
        colores.highlightedColor = new Color(1f, 0.85f, 0.45f);
        colores.pressedColor = new Color(0.8f, 0.6f, 0.2f);
        boton.colors = colores;

        TMP_Text t = CrearTexto(rt, "txt", texto, Fuente("crimes SDF"), 58, NARANJA, Vector2.zero, new Vector2(460, 100));
        t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.offsetMin = Vector2.zero; t.rectTransform.offsetMax = Vector2.zero;
        return boton;
    }

    static void Animar(Image img, string hojaSprites, float tiempo)
    {
        Sprite[] cuadros = AssetDatabase.LoadAllAssetsAtPath(hojaSprites).OfType<Sprite>()
            .OrderBy(s => s.name.Length).ThenBy(s => s.name).ToArray();
        if (cuadros.Length == 0) return;
        img.sprite = cuadros[0];
        img.preserveAspect = true;
        var anim = img.gameObject.AddComponent<AnimarImagenUI>();
        anim.frames = cuadros;
        anim.tiempoPorFrame = tiempo;
    }

    static Sprite CargarSprite(string ruta)
    {
        return AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<Sprite>().FirstOrDefault();
    }

    static TMP_FontAsset Fuente(string nombre)
    {
        string guid = AssetDatabase.FindAssets(nombre + " t:TMP_FontAsset").FirstOrDefault();
        return guid == null ? null : AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
    }

    // Pixel art nítido: sin filtro y sin compresión (no se cambia el Sprite Mode para no romper referencias)
    static void AjustarFondoPixelArt(string ruta)
    {
        var imp = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (imp == null) return;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.SaveAndReimport();
    }

    static void AgregarABuild(string ruta)
    {
        var lista = EditorBuildSettings.scenes.ToList();
        if (lista.Any(s => s.path == ruta)) return;
        lista.Add(new EditorBuildSettingsScene(ruta, true));
        EditorBuildSettings.scenes = lista.ToArray();
    }
}
