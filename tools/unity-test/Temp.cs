using System; using System.IO; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.UI; using Object = UnityEngine.Object;
public static class Temp
{
    static void Set(Object c, params object[] kv) { var so = new SerializedObject(c); for (int i = 0; i < kv.Length; i += 2) { var p = so.FindProperty((string)kv[i]); if (p == null) throw new Exception(c + "." + kv[i]); if (kv[i + 1] is float v) p.floatValue = v; else if (kv[i + 1] is double d) p.doubleValue = d; else if (kv[i + 1] is int n) p.intValue = n; else if (kv[i + 1] is float[] arr) { p.arraySize = arr.Length; for (int j = 0; j < arr.Length; j++) p.GetArrayElementAtIndex(j).floatValue = arr[j]; } else p.objectReferenceValue = (Object)kv[i + 1]; } so.ApplyModifiedPropertiesWithoutUndo(); }
    static void Edit(string n, Action<GameObject> act) { string path = $"Assets/Prefabs/{n}.prefab"; var root = PrefabUtility.LoadPrefabContents(path); act(root); PrefabUtility.SaveAsPrefabAsset(root, path); PrefabUtility.UnloadPrefabContents(root); }
    static void SetA(Object c, string n, Object[] v) { var so = new SerializedObject(c); var p = so.FindProperty(n); p.arraySize = v.Length; for (int i = 0; i < v.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = v[i]; so.ApplyModifiedPropertiesWithoutUndo(); }
    static RarityFrame Fr(Transform t, Color empty) { var r = t.GetComponent<RarityFrame>(); if (r == null) r = t.gameObject.AddComponent<RarityFrame>(); var so = new SerializedObject(r); so.FindProperty("image").objectReferenceValue = t.GetComponent<Image>(); so.FindProperty("emptyColor").colorValue = empty; so.ApplyModifiedPropertiesWithoutUndo(); return r; }
    static void Place(Transform t, float x, float y, float w, float h) { var r = (RectTransform)t; r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h); }
    static Vector2 mid = new Vector2(.5f, .5f);
    static Sprite Sp(string n) => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/{n}.png");
    static RectTransform Rc(string n, Transform p, float x, float y, float w, float h) { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.gameObject.layer = 5; r.SetParent(p, false); r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h); return r; }
    static Image Im(string n, Transform p, string sprite, Color c, float x, float y, float w, float h) { var i = Rc(n, p, x, y, w, h).gameObject.AddComponent<Image>(); i.sprite = sprite == null ? null : Sp(sprite); i.type = i.sprite != null && i.sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple; i.color = c; i.raycastTarget = false; return i; }
    static Text Tx(string n, Transform p, string s, int size, float x, float y, float w, float h, TextAnchor al = TextAnchor.MiddleCenter, FontStyle st = FontStyle.Normal)
    { var t = Rc(n, p, x, y, w, h).gameObject.AddComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.text = s; t.fontSize = size; t.fontStyle = st; t.alignment = al; t.color = new Color32(243, 235, 221, 255); t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.lineSpacing = 1.15f; return t; }
    static Button Bt(GameObject g) { var b = g.AddComponent<Button>(); g.GetComponent<Image>().raycastTarget = true; return b; }
    static (Transform root, Image box, Button[] close) Popup(Transform canvas, string n, float y, float w, float h)
    {
        var bg = Im(n, canvas, null, new Color(0, 0, 0, .69f), 0, 0, 0, 0); bg.rectTransform.anchorMin = Vector2.zero; bg.rectTransform.anchorMax = Vector2.one; var b1 = Bt(bg.gameObject); b1.transition = Selectable.Transition.None;
        var box = Im("Box", bg.transform, "UiPanel", Color.white, 0, y, w, h); box.raycastTarget = true;
        var cb = Im("CloseButton", box.transform, "UiButtonGray", Color.white, 0, -h / 2 + 95, 320, 100); Tx("Text", cb.transform, "닫기", 38, 0, 0, 300, 90); bg.transform.SetSiblingIndex(canvas.Find("EquipPopup").GetSiblingIndex()); return (bg.transform, box, new[] { b1, Bt(cb.gameObject) });
    }
    static void Portrait(Transform mask, string sprite, float x, float y, float w, float h) { var i = Im(sprite, mask, sprite, Color.white, x, y, w, h); i.preserveAspect = true; }
    static Image Bar(string n, Transform p, float x, float y, float w, float h, Color c, float pad) { var back = Im(n, p, "UiGaugeBack", Color.white, x, y, w, h); var fill = Im("Fill", back.transform, "UiGaugeFill", c, 0, 0, w - pad * 2, h - pad * 2); fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal; fill.fillAmount = 0; return fill; }
    static (Button b, Text t) TBtn(string n, Transform p, string spr, string s, int size, float x, float y, float w, float h) { var i = Im(n, p, spr, Color.white, x, y, w, h); var b = Bt(i.gameObject); var cb = b.colors; cb.disabledColor = new Color(.45f, .45f, .45f, 1); b.colors = cb; var tx = Tx("Text", i.transform, s, size, 0, 0, w - 10, h); var sh = tx.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, .7f); sh.effectDistance = new Vector2(2, -3); return (b, tx); }
    static Color32 Gold = new Color32(255, 217, 138, 255), Dim = new Color32(168, 163, 181, 255), Ink = new Color32(20, 18, 28, 255);
    static RectTransform Top(Component c, float x = .5f) { var r = (RectTransform)c.transform; r.anchorMin = r.anchorMax = new Vector2(x, 1); return r; }
    static Text Ol(Text t) { var o = t.gameObject.AddComponent<Outline>(); o.effectColor = new Color(.06f, .05f, .09f, 1); o.effectDistance = new Vector2(2, -2); return t; }
    static Image Circle(string n, Transform p, float x, float y, float s) { return Im(n, p, "UiRound", Color.white, x, y, s, s); }
    // 희귀도 색으로 채우는 장비 칸
    static (RarityFrame f, Image icon, Text lv) Tile(string n, Transform p, float x, float y, float w, float h, float icon)
    {
        var fr = Im(n, p, "UiFrame", Color.white, x, y, w, h); var fill = Im("Back", fr.transform, "UiFrame", Color.black, 0, 0, w - 10, h - 10); var ic = Im("Icon", fr.transform, "IconKatana", Color.white, 0, 6, icon, icon); ic.preserveAspect = true;
        var lv = Ol(Tx("Level", fr.transform, "Lv.1", 28, 0, 0, w - 22, h - 14, TextAnchor.LowerRight, FontStyle.Bold)); var r = Fr(fr.transform, new Color(.36f, .35f, .42f)); var so = new SerializedObject(r); so.FindProperty("fill").objectReferenceValue = fill; so.ApplyModifiedPropertiesWithoutUndo(); fr.color = new Color(.36f, .35f, .42f); fill.color = new Color(.2f, .19f, .23f); return (r, ic, lv);
    }
    // 제목 띠와 아래 가운데 둥근 닫기 버튼이 있는 공통 창
    static (GameObject root, Transform box, Object[] close) Window(Transform canvas, string n, string title, float y, float w, float h)
    {
        var bg = Im(n, canvas, null, new Color(0, 0, 0, .72f), 0, 0, 0, 0); bg.rectTransform.anchorMin = Vector2.zero; bg.rectTransform.anchorMax = Vector2.one; var b1 = Bt(bg.gameObject); b1.transition = Selectable.Transition.None;
        var box = Im("Box", bg.transform, "UiPanel", Color.white, 0, y, w, h); box.raycastTarget = true; Im("Header", box.transform, null, new Color32(58, 44, 40, 255), 0, h / 2 - 56, w - 60, 78); Im("HeaderLine", box.transform, null, new Color32(217, 178, 94, 255), 0, h / 2 - 96, w - 60, 3);
        var tt = Tx("Title", box.transform, title, 42, 0, h / 2 - 56, w - 100, 60, TextAnchor.MiddleCenter, FontStyle.Bold); tt.color = Gold; var x = Im("CloseButton", box.transform, "UiClose", Color.white, 0, -h / 2 + 4, 124, 124); var b2 = Bt(x.gameObject); return (bg.gameObject, box.transform, new Object[] { b1, b2 });
    }
    static Text[] Stats(Transform p, float y, float w) { var r = new Text[3]; Im("StatBack", p, "UiFrameBack", Color.white, 0, y, w, 180); for (int i = 0; i < 3; i++) { var l = Tx("StatName" + i, p, Define.StatNames[i], 34, 0, y + 54 - i * 54, w - 90, 46, TextAnchor.MiddleLeft); l.color = Dim; r[i] = Tx("StatValue" + i, p, "", 36, 0, y + 54 - i * 54, w - 90, 46, TextAnchor.MiddleRight, FontStyle.Bold); } return r; }

    static Sprite Spr(string name, float border) { string path = $"Assets/Sprites/{name}.png"; var imp = (TextureImporter)AssetImporter.GetAtPath(path); imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single; imp.alphaIsTransparency = true; imp.mipmapEnabled = false; imp.spriteBorder = Vector4.one * border; var ts = new TextureImporterSettings(); imp.ReadTextureSettings(ts); ts.spriteMeshType = SpriteMeshType.FullRect; imp.SetTextureSettings(ts); imp.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Sprite>(path); }
    static void Dump(Transform t, string pre) { var sr = t.GetComponent<SpriteRenderer>(); var ps = t.GetComponent<ParticleSystem>(); Debug.Log($"[D] {pre}{t.name} p{t.localPosition} s{t.localScale} r{t.localEulerAngles.z:0}" + (sr ? $" spr={(sr.sprite ? sr.sprite.name : "-")} c={ColorUtility.ToHtmlStringRGBA(sr.color)} o={sr.sortingLayerName}/{sr.sortingOrder} size={sr.bounds.size} dm={sr.drawMode} {sr.size}" : "") + (ps ? $" ps={ps.main.startColor.color}" : "")); foreach (Transform c in t) Dump(c, pre + " "); }
    static void Imp(string name, float ppu, float px, float py, bool pow = false)
    {
        string path = $"Assets/Sprites/{name}.png"; var imp = (TextureImporter)AssetImporter.GetAtPath(path); imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single; imp.alphaIsTransparency = true; imp.mipmapEnabled = false; imp.spritePixelsPerUnit = ppu; imp.wrapMode = TextureWrapMode.Clamp;
        var ts = new TextureImporterSettings(); imp.ReadTextureSettings(ts); ts.spriteAlignment = (int)SpriteAlignment.Custom; ts.spritePivot = new Vector2(px, py); ts.spriteMeshType = SpriteMeshType.FullRect; imp.SetTextureSettings(ts); imp.SaveAndReimport();
    }
    static SpriteRenderer Sr(string n, Transform p, string sprite, Color c, int order, float x, float y, float sx, float sy) { var s = new GameObject(n).AddComponent<SpriteRenderer>(); s.transform.SetParent(p, false); s.transform.localPosition = new Vector3(x, y); s.transform.localScale = new Vector3(sx, sy, 1); s.sprite = Sp(sprite); s.color = c; s.sortingOrder = order; return s; }
    static void Enemy(string n, float sw, float hpY, float gap) => Edit(n, g =>
    {
        var v = g.transform.Find("Visual"); while (v.childCount > 0) Object.DestroyImmediate(v.GetChild(0).gameObject); Sr("Body", v, n, Color.white, 0, 0, 0, 1, 1);
        g.transform.Find("Shadow").localScale = new Vector3(sw, sw * .22f, 1); foreach (Transform h in g.transform.Find("HpGroup")) h.localPosition = new Vector3(h.localPosition.x, hpY); Set(g.GetComponent<Monster>(), "bossGap", gap);
    });
    static Text Say(Transform canvas, string path, string s) { var t = canvas.Find(path).GetComponent<Text>(); t.text = s; return t; }
    public static void Concept()
    {
        Imp("Warrior", 305, .42f, 0); Imp("Witch", 305, .343f, 0); Imp("Goblin", 418, .54f, 0); Imp("GoblinBoss", 209, .565f, 0); Imp("TowerWall", 61.74f, .5f, 0); Imp("TowerFloor", 61.74f, .5f, 1); Spr("IconHelmet", 0); Spr("IconCape", 0);
        Enemy("Goblin", 1.15f, 1.42f, 0); Enemy("GoblinBoss", 2.3f, 2.75f, 2.3f);
        Edit("MagicProjectile", g => { while (g.transform.childCount > 0) Object.DestroyImmediate(g.transform.GetChild(0).gameObject); Sr("Glow", g.transform, "Glow", new Color(.62f, .35f, 1, .9f), 500, 0, 0, .9f, .9f); Sr("Core", g.transform, "Circle", new Color(.93f, .85f, 1), 501, 0, 0, .2f, .2f); });
        Edit("GoblinDeath", g => { var m = g.GetComponent<ParticleSystem>().main; m.startColor = new Color(.7f, .9f, .5f); });

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var canvas = Object.FindObjectOfType<Canvas>().transform; var bg = GameObject.Find("Background").transform;
        foreach (var n in new[] { "Moon", "FarLayer", "Ground", "GroundEdge" }) Object.DestroyImmediate(bg.Find(n).gameObject);
        var near = bg.Find("NearLayer"); near.name = "TowerLayer"; while (near.childCount > 0) Object.DestroyImmediate(near.GetChild(0).gameObject);
        float w = Sp("TowerWall").bounds.size.x; for (int i = 0; i < 2; i++) { Sr("Wall", near, "TowerWall", Color.white, -1000, 7 + w * i, -.5f, 1, 1); Sr("Floor", near, "TowerFloor", Color.white, -990, 7 + w * i, -.5f, 1, 1); }
        Set(near.GetComponent<ScrollLayer>(), "ratio", 1f, "spacing", w);
        Color roof = new Color32(51, 48, 95, 255); Camera.main.backgroundColor = roof;

        var body = canvas.Find("BottomPanel/Body"); string[] olds = { "EquipKatana", null, "EquipHaori", "EquipSandal", "EquipTalisman", "EquipBell", null, "EquipMagatama" }, names = Enum.GetNames(typeof(EquipPart)); var tiles = new Transform[8]; var icons = new Sprite[8];
        for (int i = 0; i < 8; i++) if (olds[i] != null) tiles[i] = body.Find(olds[i]);
        tiles[1] = Object.Instantiate(tiles[0], body); tiles[6] = Object.Instantiate(tiles[0], body);
        for (int i = 0; i < 8; i++)
        {
            var t = tiles[i]; t.name = "Equip" + names[i]; t.SetSiblingIndex(i); Place(t, -458.5f + 131 * i, 409, 124, 140); Place(t.Find("Back"), 0, 0, 114, 130); Place(t.Find("Icon"), 0, 10, 80, 80); Place(t.Find("Level"), 0, 0, 106, 126);
            icons[i] = Sp("Icon" + names[i]); t.Find("Icon").GetComponent<Image>().sprite = icons[i];
        }
        var ui = Object.FindObjectOfType<UIInGame>(); SetA(ui, "equipFrames", tiles.Select(t => (Object)t.GetComponent<RarityFrame>()).ToArray()); SetA(ui, "equipIcons", tiles.Select(t => (Object)t.Find("Icon").GetComponent<Image>()).ToArray()); SetA(ui, "equipTexts", tiles.Select(t => (Object)t.Find("Level").GetComponent<Text>()).ToArray()); SetA(ui, "equipButtons", tiles.Select(t => (Object)t.GetComponent<Button>()).ToArray());
        SetA(Object.FindObjectOfType<UISlot>(), "equipTiles", tiles); SetA(Object.FindObjectOfType<GameManager>(), "partIcons", icons);

        var por = canvas.Find("Hud/ProfileButton/Portrait/Warrior"); Place(por, 15, -44, 250, 236); por.GetComponent<Image>().preserveAspect = true;
        var mask = canvas.Find("ProfilePopup/Box/Characters/Mask"); Place(mask.Find("Warrior"), 170, -8, 340, 320); Place(mask.Find("Witch"), -180, -8, 299, 320);
        Say(canvas, "Hud/BossButton/Text", "보스 도전"); Say(canvas, "Hud/BossBar/NameText", "고블린 대장"); canvas.Find("Hud/BossBar/Icon").GetComponent<RectTransform>().anchoredPosition = new Vector2(-150, -186);
        Say(canvas, "BottomPanel/Body/Slot/MessageText", "잔향을 바쳐 보물 슬롯을 돌리세요"); Say(canvas, "OddsPopup/Box/Title", "보물 슬롯 확률"); Say(canvas, "OddsPopup/Box/Note", "장비가 하나라도 나올 확률 41.29%\n꽝이면 골드를 얻습니다"); Say(canvas, "SpinPopup/Box/Note", "잔향이 모자라면 자동이 꺼집니다"); Say(canvas, "UpgradePopup/Box/Title", "보물 슬롯 강화");
        EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
    }
    public static void Concept2()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var mask = Object.FindObjectOfType<Canvas>().transform.Find("ProfilePopup/Box/Characters/Mask"); foreach (Transform c in mask) Debug.Log("[D] " + c.name + ((RectTransform)c).anchoredPosition + ((RectTransform)c).sizeDelta);
        while (mask.GetChild(0).name != "Warrior" && mask.GetChild(0).name != "Witch") Object.DestroyImmediate(mask.GetChild(0).gameObject);
        var f = Im("Floor", mask, "TowerFloor", Color.white, 0, -205, 1440, 190); f.transform.SetAsFirstSibling(); var wl = Im("Wall", mask, "TowerWall", Color.white, -90, 32, 1440, 284); wl.transform.SetAsFirstSibling();
        EditorSceneManager.SaveScene(scene);
    }
    public static void NewArt()
    {
        Imp("Warrior", 305, .445f, .005f); Imp("Witch", 305, .38f, .005f);
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); Place(Object.FindObjectOfType<Canvas>().transform.Find("Hud/ProfileButton/Portrait/Warrior"), 4, -44, 250, 236); EditorSceneManager.SaveScene(scene);
    }
    public static void Shadows() { foreach (var n in new[] { "Warrior", "Witch" }) Edit(n, g => g.transform.Find("Shadow").localScale = new Vector3(1.4f, .3f, 1)); }
    static void Move(Transform box, float dy, params string[] names) { foreach (var n in names) ((RectTransform)box.Find(n)).anchoredPosition += new Vector2(0, dy); }
    static Text Copy(Transform src, string name, string text, float x, float y, float w, float h) { var t = Object.Instantiate(src, src.parent).GetComponent<Text>(); t.name = name; t.text = text; Place(t.transform, x, y, w, h); return t; }
    public static void Pouch()
    {
        Spr("IconSoulPouch", 0); Spr("IconGoldPouch", 0); var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var canvas = Object.FindObjectOfType<Canvas>().transform;
        SetA(Object.FindObjectOfType<GameManager>(), "partIcons", Enum.GetNames(typeof(EquipPart)).Select(n => (Object)Sp("Icon" + n)).ToArray());

        var b = canvas.Find("UpgradePopup/Box"); Place(b, 0, 0, 900, 1060); Move(b, 30, "Header", "HeaderLine", "Title", "Gold", "Hourglass", "RankText"); Move(b, -30, "StepBar", "PayGroup", "TimeGroup", "LevelUpButton", "CloseButton");
        Place(b.Find("StatBack"), 0, 125, 800, 260); Place(b.Find("StatName"), 0, 125, 710, 240); Place(b.Find("StatText"), 0, 125, 710, 240); b.Find("StatName").GetComponent<Text>().text = "장비 능력치\n얻는 경험치\n금화 주머니 1줄\n강화 시간";

        b = canvas.Find("OddsPopup/Box"); Place(b, 0, 0, 900, 1500); Move(b, 300, "Header", "HeaderLine", "Title", "Guide", "Back", "NameText", "ConditionText", "OddsText"); Move(b, -300, "CloseButton");
        var note = b.Find("Note"); note.GetComponent<Text>().text = "장비가 하나라도 나올 확률 26.51%"; Place(note, 0, 66, 800, 44);
        var back = Object.Instantiate(b.Find("Back"), b); back.name = "PouchBack"; Place(back, 0, -285, 820, 470); var cond = b.Find("ConditionText"); back.SetSiblingIndex(cond.GetSiblingIndex());
        foreach (var (n, s, x, c) in new[] { ("IconSoulPouch", "잔향 주머니", -70f, 8), ("IconGoldPouch", "금화 주머니", 130f, 9) }) { var h = Copy(note, n.Substring(4) + "Head", s, x + 22, -12, 170, 44); h.color = Define.PartColors[c]; h.fontSize = 28; Im("Icon", h.transform, n, Define.PartColors[c], -98, 0, 44, 44); }
        Copy(note, "PouchOddsHead", "각각의 확률", 310, -12, 180, 44).fontSize = 28;
        Copy(cond, "PouchConditionText", "2개\n1줄\n2줄\n3줄\n4줄\n5줄 이상", -290, -285, 200, 450);
        var ui = canvas.Find("OddsPopup").GetComponent<UIOddsPopup>(); var soul = Copy(cond, "PouchSoulText", "", -70, -285, 190, 450); var gold = Copy(cond, "PouchGoldText", "", 130, -285, 190, 450); var odds = Copy(b.Find("OddsText"), "PouchOddsText", "", 200, -285, 340, 450);
        Set(ui, "pouchSoulText", soul, "pouchGoldText", gold, "pouchOddsText", odds);
        Copy(note, "PouchNote", "장비든 주머니든 하나라도 나올 확률 32.92%\n금화 주머니는 보물 슬롯 레벨이 오르면 더 많이 줍니다", 0, -590, 800, 90);
        EditorSceneManager.SaveScene(scene);
    }
    public static void Pouch2()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var b = Object.FindObjectOfType<Canvas>().transform.Find("OddsPopup/Box");
        Place(b.Find("PouchConditionText"), -300, -285, 200, 450); Place(b.Find("PouchSoulText"), -115, -285, 190, 450); Place(b.Find("PouchGoldText"), 65, -285, 190, 450);
        foreach (var (n, s, x) in new[] { ("SoulPouchHead", "잔향", -115f), ("GoldPouchHead", "금화", 65f) }) { var t = b.Find(n).GetComponent<Text>(); t.text = s; t.fontSize = 32; Place(t.transform, x + 24, -12, 100, 44); ((RectTransform)t.transform.GetChild(0)).anchoredPosition = new Vector2(-62, 2); }
        var o = b.Find("PouchOddsHead").GetComponent<Text>(); o.fontSize = 32; o.alignment = TextAnchor.MiddleRight; Place(o.transform, 200, -12, 340, 44); var h = Copy(o.transform, "PouchHead", "주머니", -300, -12, 200, 44); h.alignment = TextAnchor.MiddleCenter;
        EditorSceneManager.SaveScene(scene);
    }
    public static void Pouch3()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var t = Object.FindObjectOfType<Canvas>().transform.Find("BottomPanel/Body/Slot/MessageText").GetComponent<Text>(); Debug.Log("[D] " + t.fontSize + t.horizontalOverflow);
        t.resizeTextForBestFit = true; t.resizeTextMaxSize = t.fontSize; t.resizeTextMinSize = 20; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate; Place(t.transform, 0, 306, 690, 44); EditorSceneManager.SaveScene(scene);
    }
    public static void StatLabel() { var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var t = Object.FindObjectOfType<Canvas>().transform.Find("UpgradePopup/Box/StatName").GetComponent<Text>(); t.text = t.text.Replace("장비 능력치", "새 장비 능력치"); EditorSceneManager.SaveScene(scene); }
    static GameObject Pf(string n, Action<Transform> act) { var g = new GameObject(n); act(g.transform); var p = PrefabUtility.SaveAsPrefabAsset(g, $"Assets/Prefabs/{n}.prefab"); Object.DestroyImmediate(g); return p; }
    static void Fade(SpriteRenderer r, float duration, float growth, float turn) => Set(r.gameObject.AddComponent<FadeEffect>(), "spriteRenderer", r, "duration", duration, "growth", growth, "turn", turn);
    static void JobPrefabs()
    {
        Imp("Explosion", 250 / 2f / 1.3f, .5f, .5f); Imp("SpinSlash", 124 / 2.4f, .5f, .5f); Spr("IconSpin", 0); Spr("IconFireball", 0);
        var spin = Pf("SpinEffect", t => { t.localPosition = new Vector3(0, .55f); t.localScale = new Vector3(1, .42f, 1); Fade(Sr("Ring", t, "SpinSlash", new Color(1, .86f, .5f), 550, 0, 0, .9f, .9f), .3f, .4f, -1100); Fade(Sr("Inner", t, "SpinSlash", new Color(1, 1, 1, .9f), 551, 0, 0, .72f, .72f), .24f, .5f, -1300); });
        var boom = Pf("ExplosionEffect", t => { Fade(Sr("Glow", t, "Glow", new Color(1, .45f, .15f, .8f), 549, 0, 0, 4, 4), .5f, 1, 0); Fade(Sr("Fire", t, "Explosion", Color.white, 552, 0, 0, .88f, .88f), .4f, .3f, 60); });
        var ball = Pf("Fireball", t => { Sr("Glow", t, "Glow", new Color(1, .4f, .1f, .95f), 500, 0, 0, 1.7f, 1.7f); Sr("Fire", t, "Explosion", Color.white, 501, 0, 0, .3f, .3f); Set(t.gameObject.AddComponent<Fireball>(), "speed", 12f, "radius", 1.3f, "explosionPrefab", boom); });
        Edit("Warrior", g => Set(g.GetComponent<Warrior>(), "spinPrefab", spin)); Edit("Witch", g => Set(g.GetComponent<Witch>(), "fireballPrefab", ball.GetComponent<Fireball>()));
        AssetDatabase.DeleteAsset("Assets/Prefabs/TrialBoss.prefab"); AssetDatabase.CopyAsset("Assets/Prefabs/GoblinBoss.prefab", "Assets/Prefabs/TrialBoss.prefab");
        Edit("TrialBoss", g => { var b = g.transform.Find("Visual/Body"); b.localScale = new Vector3(1.22f, 1.22f, 1); b.GetComponent<SpriteRenderer>().color = new Color(.5f, .68f, 1); g.transform.Find("Shadow").localScale = new Vector3(2.9f, .62f, 1); Set(g.GetComponent<Monster>(), "bossGap", 2.35f, "deathShake", .5f, "hpScale", 360.0, "damageScale", .8); });
    }
    public static void JobUi()
    {
        JobPrefabs(); var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var canvas = Object.FindObjectOfType<Canvas>().transform;
        Set(Object.FindObjectOfType<BattleController>(), "trialPrefab", AssetDatabase.LoadAssetAtPath<Monster>("Assets/Prefabs/TrialBoss.prefab"), "witch", Object.FindObjectOfType<Witch>());
        Set(canvas.GetComponentInChildren<UIBossBar>(true), "nameText", canvas.Find("Hud/BossBar/NameText").GetComponent<Text>());

        var slots = canvas.Find("Hud/SkillSlots"); for (int i = 4; i < 6; i++) { var c = Object.Instantiate(slots.Find("Skill3"), slots); c.name = "Skill" + i; }
        for (int i = 0; i < 6; i++) ((RectTransform)slots.Find("Skill" + i)).anchoredPosition = new Vector2(-315 + 126 * i, 0);
        for (int i = 0; i < 2; i++)
        {
            var s = slots.Find("Skill" + i); Object.DestroyImmediate(s.Find("Lock").gameObject); s.GetComponent<Image>().color = Color.white; var fill = Im("Fill", s, "UiRound", i == 0 ? new Color(.95f, .68f, .2f, .75f) : new Color(.95f, .36f, .16f, .75f), 0, 0, 90, 90); fill.sprite = Sp("Circle"); fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Vertical; fill.fillOrigin = 0; fill.fillAmount = 0;
            Im("Icon", s, i == 0 ? "IconSpin" : "IconFireball", Color.white, 0, 0, 76, 76); Set(s.gameObject.AddComponent<UISkillSlot>(), "character", i == 0 ? Object.FindObjectOfType<Warrior>() : (Object)Object.FindObjectOfType<Witch>(), "fill", fill);
        }

        canvas.Find("BottomPanel/Nav/NavTraining/Text").GetComponent<Text>().text = "성장";
        var pop = canvas.Find("TrainingPopup"); var box = pop.Find("Box"); Place(box, 0, 0, 1000, 1200); Move(box, 60, "Header", "HeaderLine", "Title"); Move(box, -60, "CloseButton"); box.Find("Title").GetComponent<Text>().text = "성장";
        var train = Rc("TrainGroup", box, 0, -25, 0, 0); foreach (var t in box.Cast<Transform>().ToArray()) if (t != train && !new[] { "Header", "HeaderLine", "Title", "CloseButton" }.Contains(t.name)) t.SetParent(train, false);
        var job = Rc("JobGroup", box, 0, -40, 0, 0); box.Find("CloseButton").SetAsLastSibling();
        var tabs = new Object[2]; var dots = new Object[2]; var navDot = canvas.Find("BottomPanel/Nav/NavTraining/Dot");
        Transform Dot(Transform p, float x, float y) { var d = (RectTransform)Object.Instantiate(navDot, p); d.name = "Dot"; d.anchoredPosition = new Vector2(x, y); return d; }
        for (int i = 0; i < 2; i++) { var (b, t) = TBtn("Tab" + i, box, "UiButtonBlue", i == 0 ? "수련" : "전직", 40, i == 0 ? -225 : 225, 440, 430, 88); t.fontStyle = FontStyle.Bold; tabs[i] = b; dots[i] = Dot(b.transform, 198, 32).gameObject; }
        SetA(pop.GetComponent<UITraining>(), "tabButtons", tabs); SetA(pop.GetComponent<UITraining>(), "tabGroups", new Object[] { train.gameObject, job.gameObject }); SetA(pop.GetComponent<UITraining>(), "tabDots", dots);

        var ui = job.gameObject.AddComponent<UIJob>(); var rank = new Object[2]; var skill = new Object[2]; var next = new Object[2]; var trial = new Object[2]; var btn = new Object[2];
        for (int i = 0; i < 2; i++)
        {
            var p = Im(i == 0 ? "WarriorPanel" : "WitchPanel", job, "UiFrameBack", Color.white, i == 0 ? -228 : 228, -42, 444, 900).transform;
            Im("Glow", p, "Glow", i == 0 ? new Color(1, .7f, .3f, .35f) : new Color(.65f, .4f, 1, .4f), 0, 300, 400, 300); Portrait(p, i == 0 ? "Warrior" : "Witch", 0, 305, 260, 230);
            rank[i] = Tx("RankText", p, "", 38, 0, 158, 420, 52, TextAnchor.MiddleCenter, FontStyle.Bold);
            Im("Line", p, null, new Color(1, .85f, .5f, .25f), 0, 120, 390, 3);
            Im("SkillIcon", p, i == 0 ? "IconSpin" : "IconFireball", Gold, -165, 62, 72, 72); Tx("SkillName", p, i == 0 ? "회전 베기" : "파이어볼", 34, 45, 78, 310, 44, TextAnchor.MiddleLeft, FontStyle.Bold).color = Gold;
            var d = Tx("SkillGuide", p, "다섯 번째 공격마다", 26, 45, 40, 310, 36, TextAnchor.MiddleLeft); d.color = Dim;
            skill[i] = Tx("SkillText", p, "", 29, 0, -30, 410, 84);
            Im("NextLine", p, null, new Color(1, .85f, .5f, .25f), 0, -86, 390, 3);
            Tx("NextTitle", p, "전직하면", 30, 0, -116, 400, 40, TextAnchor.MiddleCenter, FontStyle.Bold).color = Gold;
            Tx("StatGuide", p, "공격력 · 체력 · 회복 3배", 30, 0, -158, 410, 40); next[i] = Tx("NextText", p, "", 30, 0, -222, 420, 84);
            trial[i] = Tx("TrialText", p, "", 28, 0, -304, 420, 40);
            var (b, bt) = TBtn("TrialButton", p, i == 0 ? "UiButtonRed" : "UiButtonPurple", "시련 도전", 40, 0, -378, 390, 104); bt.fontStyle = FontStyle.Bold; btn[i] = b;
        }
        Set(ui, "popup", pop.gameObject); SetA(ui, "rankTexts", rank); SetA(ui, "skillTexts", skill); SetA(ui, "nextTexts", next); SetA(ui, "trialTexts", trial); SetA(ui, "trialButtons", btn); SetA(ui, "closeButtons", new Object[0]);
        EditorSceneManager.SaveScene(scene);
    }
    static void Ln(Color c, params Vector3[] p) { var l = new GameObject("GZ").AddComponent<LineRenderer>(); l.material = new Material(Shader.Find("Sprites/Default")); l.startColor = l.endColor = c; l.startWidth = l.endWidth = .035f; l.sortingOrder = 3000; l.positionCount = p.Length; l.SetPositions(p); }
    static void Giz()
    {
        foreach (var (o, c) in new (Component, Color)[] { (BattleController.Instance.Warrior, Color.yellow), (Fi<Witch>(), new Color(.8f, .5f, 1)) }) { var e = o.transform.position + Vector3.right * Gf<float>(o, "attackRange"); Ln(c, e + Vector3.down, e + Vector3.up * 2); Debug.Log($"[TEMP] {o.name} x {o.transform.position} end {e} view {Camera.main.WorldToViewportPoint(e)}"); }
        foreach (var f in Object.FindObjectsOfType<Fireball>()) { var q = Gf<Vector3>(f, "goal"); float r = Gf<float>(f, "radius"); Ln(new Color(1, .5f, 0), Enumerable.Range(0, 49).Select(i => q + new Vector3(Mathf.Cos(i * Mathf.PI / 24), Mathf.Sin(i * Mathf.PI / 24)) * r).ToArray()); }
    }
    public static void SideMove()
    {
        Edit("Warrior", g => Set(g.GetComponent<Warrior>(), "sightRange", 5.4f, "sideTime", .2f, "minY", -1.95f, "maxY", -1.25f));
        Edit("Witch", g => Set(g.GetComponent<Witch>(), "attackRange", 7f, "followTime", .45f, "followGap", .4f));
        EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); foreach (var c in new Component[] { Object.FindObjectOfType<Warrior>(), Object.FindObjectOfType<Witch>() }) foreach (var m in PrefabUtility.GetPropertyModifications(c.gameObject)) Debug.Log("[D] " + c.name + " " + m.propertyPath + " " + m.value);
    }
    public static void Points()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var ui = Object.FindObjectsOfType<UITraining>(true)[0]; var g = ui.transform.Find("Box/TrainGroup"); var pips = new Object[30]; var cnt = new Object[3];
        foreach (var t in g.Cast<Transform>().Where(t => t.name.StartsWith("Pip")).ToArray()) Object.DestroyImmediate(t.gameObject);
        for (int i = 0; i < 3; i++)
        {
            float y = 141 - 126 * i;
            for (int j = 0; j < 10; j++) { var b = Im($"Pip{i}_{j}", g, "Square", new Color(.2f, .19f, .26f), -255 + 44 * j, y, 38, 34); var f = Im("Fill", b.transform, "Square", new Color(1, .8f, .35f), 0, 0, 38, 34); f.type = Image.Type.Filled; f.fillMethod = Image.FillMethod.Horizontal; f.fillAmount = 0; pips[i * 10 + j] = f; }
            var c = Tx("Count" + i, g, "", 30, 238, y, 150, 40); c.color = Dim; cnt[i] = c;
        }
        SetA(ui, "pips", pips); SetA(ui, "countTexts", cnt); EditorSceneManager.SaveScene(scene);
    }
    public static void DefenseUi()
    {
        Edit("TrialBoss", g => Set(g.GetComponent<Monster>(), "damageScale", .87));
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); var canvas = Object.FindObjectOfType<Canvas>().transform;
        var eq = canvas.Find("EquipPopup"); var ui = eq.GetComponent<UIEquipPopup>();
        foreach (var (n, f, y, h, sy) in new[] { ("currentBox", "currentStats", 357f, 534f, -115f), ("newBox", "newStats", -282f, 714f, -25f) })
        {
            var b = eq.Find(n); Place(b, 0, y, 900, h); Move(b, 27, "Label", "Frame", "NameText", "StatName0", "StatValue0", "StatName1", "StatValue1", "StatName2", "StatValue2"); Place(b.Find("StatBack"), 0, sy, 800, 234);
            float ry = ((RectTransform)b.Find("StatName2")).anchoredPosition.y - 54; var nm = Copy(b.Find("StatName2"), "StatName3", "방어력", 0, ry, 710, 46); var v = Copy(b.Find("StatValue2"), "StatValue3", "", 0, ry, 710, 46);
            nm.transform.SetSiblingIndex(b.Find("StatValue2").GetSiblingIndex() + 1); v.transform.SetSiblingIndex(nm.transform.GetSiblingIndex() + 1); SetA(ui, f, Enumerable.Range(0, 4).Select(i => (Object)b.Find("StatValue" + i).GetComponent<Text>()).ToArray());
        }
        Move(eq.Find("newBox"), -27, "DiffText", "SalvageButton", "EquipButton");
        var ib = canvas.Find("EquipInfoPopup/Box"); Place(ib, 0, 0, 800, 1060); Move(ib, 30, "Header", "HeaderLine", "Title", "Frame", "NameText"); Move(ib, -30, "CloseButton", "PowerText", "Line", "DescriptionText"); Place(ib.Find("StatBack"), 0, -75, 660, 260); Place(ib.Find("StatText"), 0, -75, 640, 240);
        var p = canvas.Find("ProfilePopup/Box"); Place(p.Find("StatBack"), 0, -45, 840, 270); Place(p.Find("StatText"), 0, -45, 800, 250); Move(p, -60, "WarriorCard", "WitchCard", "ProgressText");
        EditorSceneManager.SaveScene(scene);
    }
    public static void JobGuide() { var scene = EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); foreach (var t in Object.FindObjectsOfType<UIJob>(true)[0].GetComponentsInChildren<Text>(true)) if (t.name == "StatGuide") { t.text = "모든 능력치 3배"; Debug.Log("[D] guide"); } EditorSceneManager.SaveScene(scene); }
    public static void DumpAll()
    {
        foreach (var n in new[] { "Warrior", "Witch", "Goblin", "GoblinBoss", "MagicProjectile", "GoblinDeath", "GoblinBossDeath", "AfterImage", "SlashEffect", "HitEffect" }) { var p = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{n}.prefab"); Dump(p.transform, "PF "); foreach (var mb in p.GetComponents<MonoBehaviour>()) { var so = new SerializedObject(mb); var it = so.GetIterator(); string s = ""; it.NextVisible(true); while (it.NextVisible(false)) s += it.name + "=" + (it.propertyType == SerializedPropertyType.Float ? it.floatValue.ToString() : it.propertyType == SerializedPropertyType.Vector2 ? it.vector2Value.ToString() : it.propertyType == SerializedPropertyType.ObjectReference ? (it.objectReferenceValue ? it.objectReferenceValue.name : "null") : "?") + " "; Debug.Log("[D]   # " + mb.GetType().Name + " " + s); } }
        EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) if (r.name == "Background" || r.name == "BattleController" || r.name == "Main Camera") Dump(r.transform, "SC ");
        foreach (var sl in Object.FindObjectsOfType<ScrollLayer>()) { var so = new SerializedObject(sl); Debug.Log("[D] SL " + sl.name + " " + so.FindProperty("spacing")?.floatValue + " " + so.FindProperty("speedRatio")?.floatValue); }
        Debug.Log("[D] cam " + Camera.main.orthographicSize + Camera.main.backgroundColor);
        foreach (var x in Resources.FindObjectsOfTypeAll<Text>()) if (x.gameObject.scene.IsValid() && x.text.Any(c => c >= 0xAC00)) { string pt = x.name; for (var q = x.transform.parent; q; q = q.parent) pt = q.name + "/" + pt; Debug.Log("[T] " + pt + " | " + x.text.Replace((char)10, (char)124)); }
        foreach (var x in Resources.FindObjectsOfTypeAll<Image>()) if (x.gameObject.scene.IsValid() && x.sprite && (x.sprite.name.StartsWith("Icon") || x.sprite.name == "Warrior" || x.sprite.name == "Witch")) { string pt = x.name; for (var q = x.transform.parent; q; q = q.parent) pt = q.name + "/" + pt; Debug.Log("[I] " + pt + " | " + x.sprite.name + " " + x.rectTransform.anchoredPosition + x.rectTransform.sizeDelta); }
    }
    public static void Nop2() { }

    static int frame; static Camera uiCam; static readonly System.Collections.Generic.HashSet<string> done = new();
    public static void Play() { SessionState.SetBool("T", true); EditorSceneManager.OpenScene("Assets/Scenes/InGameScene.unity"); EditorApplication.EnterPlaymode(); }
    [InitializeOnLoadMethod] static void Init() { if (SessionState.GetBool("T", false)) { EditorApplication.update += Tick; Application.logMessageReceived += (m, s, t) => { if (t == LogType.Exception || t == LogType.Error) Debug.Log("[TEMP] ERR " + m + s); }; } }
    static void Shot(string name, int W = 1080, int H = 1920)
    {
        if (!done.Add(name)) return;
        var rt = new RenderTexture(W, H, 24); var canvas = Object.FindObjectOfType<Canvas>();
        if (uiCam == null) { uiCam = new GameObject("UICam").AddComponent<Camera>(); uiCam.clearFlags = CameraClearFlags.Depth; uiCam.cullingMask = 1 << 5; uiCam.orthographic = true; uiCam.enabled = false; uiCam.transform.position = new Vector3(0, 500, 0); }
        Camera.main.GetComponent<CameraFit>().Fit(W, H); typeof(CameraShake).GetField("origin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(CameraShake.Instance, Camera.main.transform.position);
        Camera.main.targetTexture = rt; Camera.main.Render(); Camera.main.targetTexture = null;
        uiCam.targetTexture = rt; canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = uiCam; canvas.planeDistance = 5; Canvas.ForceUpdateCanvases();
        typeof(CanvasScaler).GetMethod("Handle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(canvas.GetComponent<CanvasScaler>(), null); Canvas.ForceUpdateCanvases(); uiCam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); RenderTexture.active = null;
        File.WriteAllBytes(Environment.GetEnvironmentVariable("SHOT_DIR") + "/" + name + ".png", tex.EncodeToPNG()); canvas.renderMode = RenderMode.ScreenSpaceOverlay; uiCam.targetTexture = null;
    }
    static void Click(string n) { foreach (var b in Object.FindObjectsOfType<Button>()) if (b.name == n && b.interactable) b.onClick.Invoke(); }
    static T Fi<T>() where T : Component => Object.FindObjectOfType<T>();
    static F Gf<F>(object o, string n) => (F)o.GetType().GetField(n, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(o);
    static int step, at, gPrev, payN, lvPrev; static double xPrev; static string log = "";
    static void Chk(string n, bool ok, string v = "") { Debug.Log($"[TEMP] {(ok ? "OK " : "FAIL ")}{n} {v}"); }
    static void Tst(string n) { typeof(GameManager).GetMethod(n, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(GameManager.Instance, null); }
    static void Prop(string n, object v) { typeof(GameManager).GetProperty(n).SetValue(GameManager.Instance, v); }
    static int[] B(params int[] v) => v;
    static void Board(Component us, params int[] v) { ((UISlot)us).SetTestBoard(v.Select(i => (EquipPart)i).ToArray()); }
    static bool Open(string n) => Fi<Canvas>().transform.Find(n).gameObject.activeSelf;
    static DateTime t0; static Button Ub(string p) => Fi<Canvas>().transform.Find("UpgradePopup/Box/" + p).GetComponent<Button>(); static Button L() => Ub("LevelUpButton"); static Button P() => Ub("PayGroup/PayButton");
    static void Tick()
    {
        if (!EditorApplication.isPlaying || BattleController.Instance == null) return; Time.captureDeltaTime = .05f; frame++; var g = GameManager.Instance; var us = Fi<UISlot>(); bool sp = Gf<bool>(us, "isSpinning"); var spin = Gf<Button>(us, "spinButton"); var up = Gf<Button>(us, "upgradeButton"); var au = Gf<Button>(us, "autoButton"); var dot = Gf<GameObject>(us, "upgradeDot"); var msg = Gf<Text>(us, "messageText"); Action next = () => { Debug.Log($"[TEMP] f{frame} step{step}"); step++; at = frame; };
        if (frame > 900000) { Debug.Log("[TEMP] stuck step " + step); step = 99; }
        switch (step)
        {
            case 0: if (frame < 20) return; { int[] Ls = { 10, 25, 40 }; int REP = 5, tot = Ls.Length * 4 * REP; if (payN >= tot) { step = 99; return; } int mode = payN / (Ls.Length * REP), Lv = Ls[payN % (Ls.Length * REP) / REP]; g.JobRanks[0] = mode & 1; g.JobRanks[1] = mode >> 1; payN++; for (int i = 0; i < 8; i++) g.Equips[i] = new Equipment((EquipPart)i, Rarity.Common, Lv, .5); g.AddGold(1); int s0 = 1; while (Define.Power(s0) < g.WarriorAttack / 3.2) s0++; s0 -= 1; gPrev = mode; var bb = BattleController.Instance; bb.StopAllCoroutines(); foreach (var m in bb.Monsters.ToArray()) Object.Destroy(m.gameObject); bb.Monsters.Clear(); typeof(BattleController).GetProperty("Stage").SetValue(bb, s0); typeof(BattleController).GetProperty("MaxStage").SetValue(bb, s0); typeof(BattleController).GetProperty("IsBossFailed").SetValue(bb, false); typeof(BattleController).GetProperty("Wave").SetValue(bb, 0); bb.Warrior.Revive(); bb.StartCoroutine("CoBattle"); xPrev = Lv; at = frame; step++; } break;
            case 1: { var bb = BattleController.Instance; if (bb.Warrior.IsDead || bb.IsBossFailed) { Debug.Log($"[TEMP] R {gPrev} L{xPrev} {bb.Stage + bb.Wave / 5f:0.0} {(bb.Warrior.IsDead ? "dead" : "time")}"); step = 0; } } break;
            case 99: SessionState.SetBool("T", false); EditorApplication.Exit(0); break;
        }
    }
}
